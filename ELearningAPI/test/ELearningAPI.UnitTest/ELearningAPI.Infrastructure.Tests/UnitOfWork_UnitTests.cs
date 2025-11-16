using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Common;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using ELearningAPI.Domain.Interfaces.Repositories;
using ELearningAPI.Infrastructure.Data;
using ELearningAPI.Infrastructure.Repositories;
using ELearningAPI.Infrastructure.UnitOfWork;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Infrastructure.Tests
{
    public class UnitOfWork_UnitTests : IAsyncLifetime
    {
        private ApplicationDbContext? _context;
        private UnitOfWork? _unitOfWork;
        private Guid _userTestId;
        public Task InitializeAsync()
        {
            // Create mock ICurrentUserService
            var mockCurrentUserService = new Mock<ICurrentUserService>();
            // Optionally setup UserId, etc. here
            _userTestId = Guid.NewGuid(); 
            mockCurrentUserService.Setup(s => s.UserId).Returns(_userTestId);

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase("UnitOfWorkTestsDb") // use unique DB per test class
            .Options;

            _context = new ApplicationDbContext(options, mockCurrentUserService.Object);
            _unitOfWork = new UnitOfWork(_context);

            return Task.CompletedTask;
        }

        public Task DisposeAsync()
        {
            _context!.Database.EnsureDeleted();
            _context.Dispose();
            return Task.CompletedTask;
        }

        [Fact]
        public void GetRepository_FirstTime_ShouldCreateAndReturnGenericRepository()
        {
            // Act
            var repo = _unitOfWork!.GetRepository<Category, Guid>();

            // Assert
            Assert.NotNull(repo);
            Assert.IsAssignableFrom<IRepository<Category, Guid>>(repo);
        }

        [Fact]
        public void GetRepository_SecondTime_ShouldReturnCachedRepository()
        {
            // Act
            var repo1 = _unitOfWork!.GetRepository<Category, Guid>();
            var repo2 = _unitOfWork!.GetRepository<Category, Guid>();

            // Assert
            Assert.Same(repo1, repo2); // Ensures the same instance is returned
        }

        [Fact]
        public void GetAdminRepository_FirstCall_CreatesAndReturnsRepository()
        {
            // Act
            var repo = _unitOfWork!.GetAdminRepository<Category, Guid>();

            // Assert
            Assert.NotNull(repo);
            Assert.IsAssignableFrom<IAdminRepository<Category, Guid>>(repo);
        }

        [Fact]
        public void GetAdminRepository_SecondCall_ReturnsCachedRepository()
        {
            // Act
            var repo1 = _unitOfWork!.GetAdminRepository<Category, Guid>();
            var repo2 = _unitOfWork!.GetAdminRepository<Category, Guid>();

            // Assert
            Assert.Same(repo1, repo2); // Ensures the same cached instance is returned
        }
    }
}
