using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Infrastructure.Data;
using ELearningAPI.Infrastructure.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Infrastructure.Tests
{
    public class UnitOfWork_Transaction_UnitTests
    {
        private readonly Mock<ApplicationDbContext> _mockContext;
        private readonly Mock<IDbContextTransaction> _mockTransaction;
        private readonly UnitOfWork _unitOfWork;
        private readonly CancellationToken _token = CancellationToken.None;
        private readonly Mock<DatabaseFacade> _mockDatabase;

        public UnitOfWork_Transaction_UnitTests()
        {
            var mockUserService = new Mock<ICurrentUserService>();
            _mockContext = new Mock<ApplicationDbContext>(
                new DbContextOptions<ApplicationDbContext>(), mockUserService.Object
            );

            _mockTransaction = new Mock<IDbContextTransaction>();
            _mockTransaction.Setup(t => t.CommitAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            _mockTransaction.Setup(t => t.DisposeAsync()).Returns(ValueTask.CompletedTask);
            _mockTransaction.Setup(t => t.RollbackAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

            _mockDatabase = new Mock<DatabaseFacade>(_mockContext.Object);
            _unitOfWork = new UnitOfWork(_mockContext.Object);
            _mockContext.Setup(c => c.Database).Returns(_mockDatabase.Object);

            SetTransaction(_mockTransaction.Object);
        }

        [Fact]
        public async Task BeginTransactionAsync_Should_Not_Create_Transaction_If_Already_Exists()
        {
            // Arrange: manually inject an active transaction
            typeof(UnitOfWork)
                .GetField("_transaction", BindingFlags.NonPublic | BindingFlags.Instance)!
                .SetValue(_unitOfWork, _mockTransaction.Object);

            // Act
            await _unitOfWork.BeginTransactionAsync();

            // Assert: Database.BeginTransactionAsync should NOT be called
            _mockDatabase.Verify(d => d.BeginTransactionAsync(CancellationToken.None), Times.Never);
        }

        [Fact]
        public async Task BeginTransactionAsync_Should_Create_New_Transaction()
        {
            // Arrange
            typeof(UnitOfWork)
                .GetField("_transaction", BindingFlags.NonPublic | BindingFlags.Instance)!
                .SetValue(_unitOfWork, null);

            _mockDatabase.Setup(d => d.BeginTransactionAsync(CancellationToken.None))
                         .ReturnsAsync(_mockTransaction.Object);

            // Act
            await _unitOfWork.BeginTransactionAsync();

            // Assert
            _mockDatabase.Verify(d => d.BeginTransactionAsync(CancellationToken.None), Times.Once);

            var transaction = typeof(UnitOfWork)
                .GetField("_transaction", BindingFlags.NonPublic | BindingFlags.Instance)!
                .GetValue(_unitOfWork);

            Assert.NotNull(transaction);
            Assert.Same(_mockTransaction.Object, transaction);
        }

        [Fact]
        public async Task BeginTransactionAsync_WithToken_Should_Not_Create_Transaction_If_Already_Exists()
        {
            // Arrange
            typeof(UnitOfWork)
                .GetField("_transaction", BindingFlags.NonPublic | BindingFlags.Instance)!
                .SetValue(_unitOfWork, _mockTransaction.Object);

            // Act
            await _unitOfWork.BeginTransactionAsync(_token);

            // Assert
            _mockDatabase.Verify(d => d.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task BeginTransactionAsync_WithToken_Should_Create_New_Transaction()
        {
            // Arrange
            typeof(UnitOfWork)
                .GetField("_transaction", BindingFlags.NonPublic | BindingFlags.Instance)!
                .SetValue(_unitOfWork, null);

            _mockDatabase.Setup(d => d.BeginTransactionAsync(_token))
                         .ReturnsAsync(_mockTransaction.Object);

            // Act
            await _unitOfWork.BeginTransactionAsync(_token);

            // Assert
            _mockDatabase.Verify(d => d.BeginTransactionAsync(_token), Times.Once);

            var transaction = typeof(UnitOfWork)
                .GetField("_transaction", BindingFlags.NonPublic | BindingFlags.Instance)!
                .GetValue(_unitOfWork);

            Assert.NotNull(transaction);
            Assert.Same(_mockTransaction.Object, transaction);
        }

        [Fact]
        public async Task CommitTransactionAsync_Should_Save_Commit_Dispose()
        {
            // Act
            await _unitOfWork.CommitTransactionAsync();

            // Assert
            _mockContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
            _mockTransaction.Verify(t => t.CommitAsync(default), Times.Once);
            _mockTransaction.Verify(t => t.DisposeAsync(), Times.Once);
            Assert.Null(GetTransaction());
        }

        [Fact]
        public async Task CommitTransactionAsync_WithToken_Should_Save_Commit_Dispose()
        {
            // Act
            await _unitOfWork.CommitTransactionAsync(_token);

            // Assert
            _mockContext.Verify(c => c.SaveChangesAsync(_token), Times.Once);
            _mockTransaction.Verify(t => t.CommitAsync(_token), Times.Once);
            _mockTransaction.Verify(t => t.DisposeAsync(), Times.Once);
            Assert.Null(GetTransaction());
        }

        [Fact]
        public async Task CommitTransactionAsync_Should_Throw_If_No_Active_Transaction()
        {
            // Arrange
            SetTransaction(null);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _unitOfWork.CommitTransactionAsync());

            Assert.Equal("No active transaction to commit.", ex.Message);
        }

        [Fact]
        public async Task CommitTransactionAsync_WithToken_Should_Throw_If_No_Active_Transaction()
        {
            // Arrange
            SetTransaction(null);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _unitOfWork.CommitTransactionAsync(_token));

            Assert.Equal("No active transaction to commit.", ex.Message);
        }

        [Fact]
        public async Task RollbackTransactionAsync_Should_Rollback_Dispose()
        {
            // Act
            await _unitOfWork.RollbackTransactionAsync();

            // Assert
            _mockTransaction.Verify(t => t.RollbackAsync(default), Times.Once);
            _mockTransaction.Verify(t => t.DisposeAsync(), Times.Once);
            Assert.Null(GetTransaction());
        }

        [Fact]
        public async Task RollbackTransactionAsync_WithToken_Should_Rollback_Dispose()
        {
            // Arrange
            var token = new CancellationTokenSource().Token;

            // Act
            await _unitOfWork.RollbackTransactionAsync(token);

            // Assert
            _mockTransaction.Verify(t => t.RollbackAsync(token), Times.Once);
            _mockTransaction.Verify(t => t.DisposeAsync(), Times.Once);
            Assert.Null(GetTransaction());
        }

        [Fact]
        public async Task RollbackTransactionAsync_Should_DoNothing_If_No_Active_Transaction()
        {
            // Arrange
            SetTransaction(null);

            // Act
            await _unitOfWork.RollbackTransactionAsync();

            // Assert
            _mockTransaction.Verify(t => t.RollbackAsync(It.IsAny<CancellationToken>()), Times.Never);
            _mockTransaction.Verify(t => t.DisposeAsync(), Times.Never);
        }

        [Fact]
        public async Task RollbackTransactionAsync_WithToken_Should_DoNothing_If_No_Active_Transaction()
        {
            // Arrange
            SetTransaction(null);

            // Act
            await _unitOfWork.RollbackTransactionAsync(_token);

            // Assert
            _mockTransaction.Verify(t => t.RollbackAsync(It.IsAny<CancellationToken>()), Times.Never);
            _mockTransaction.Verify(t => t.DisposeAsync(), Times.Never);
        }

        [Fact]
        public void HasActiveTransaction_Should_Return_True_If_Transaction_Exists()
        {
            // Act
            var result = _unitOfWork.HasActiveTransaction;

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void HasActiveTransaction_Should_Return_False_If_Transaction_Is_Null()
        {
            // Arrange
            SetTransaction(null);

            // Act
            var result = _unitOfWork.HasActiveTransaction;

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void Dispose_Should_Dispose_Transaction_And_Context()
        {
            // Arrange
            var mockContext = new Mock<ApplicationDbContext>(
                new DbContextOptions<ApplicationDbContext>(), new Mock<ICurrentUserService>().Object
            );

            var mockTxn = new Mock<IDbContextTransaction>();
            mockTxn.Setup(t => t.Dispose()).Verifiable();
            mockContext.Setup(c => c.Dispose()).Verifiable();

            var uow = new UnitOfWork(mockContext.Object);
            typeof(UnitOfWork).GetField("_transaction", BindingFlags.NonPublic | BindingFlags.Instance)!
                              .SetValue(uow, mockTxn.Object);

            // Act
            uow.Dispose();

            // Assert
            mockTxn.Verify(t => t.Dispose(), Times.Once);
            mockContext.Verify(c => c.Dispose(), Times.Once);
        }



        private void SetTransaction(IDbContextTransaction? txn)
        {
            typeof(UnitOfWork)
                .GetField("_transaction", BindingFlags.NonPublic | BindingFlags.Instance)!
                .SetValue(_unitOfWork, txn);
        }

        private IDbContextTransaction? GetTransaction()
        {
            return (IDbContextTransaction?)typeof(UnitOfWork)
                .GetField("_transaction", BindingFlags.NonPublic | BindingFlags.Instance)!
                .GetValue(_unitOfWork);
        }
    }
}
