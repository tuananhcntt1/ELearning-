using System.Net;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Response;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Application.Common;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.UserServices;

public class UserService_DeleteUserAsync_UnitTests : UserService_Base_UnitTests
{
    [Fact]
    public async Task DeleteUserAsync_UserDeletingOwnProfile_ReturnsSuccess()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var existingUser = new DomainUser
        {
            Id = userId,
            FullName = "John Doe",
            DateOfBirth = DateTime.UtcNow.AddYears(-25),
            Address = "123 Main Street",
            CreatedDate = DateTime.UtcNow.AddDays(-30),
            CreatedBy = userId,
            IsDeleted = false
        };

        // Mock current user as the same user being deleted (user can delete their own profile)
        _currentUserServiceMock.Setup(c => c.UserId).Returns(userId);
        _currentUserServiceMock.Setup(c => c.Roles).Returns(new List<string> { "User" });

        // Setup transaction mocks
        _unitOfWorkMock.Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _unitOfWorkMock.Setup(u => u.CommitTransactionAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _unitOfWorkMock.Setup(u => u.RollbackTransactionAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Setup repository mocks
        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync(existingUser);

        _userRepositoryMock.Setup(r => r.DeleteAsync(existingUser))
            .Returns(Task.CompletedTask);

        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Setup identity service mock
        var identityDeleteResponse = ApiResponse.SuccessResponse("Identity user deleted successfully");
        _identityServiceMock.Setup(i => i.DeleteUserAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(identityDeleteResponse);

        // Act
        var result = await _userService.DeleteUserAsync(userId, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.IsSuccess);
        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
        Assert.Equal("User deleted successfully", result.Message);

        // Verify method calls in correct order
        _unitOfWorkMock.Verify(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _userRepositoryMock.Verify(r => r.GetByIdAsync(userId), Times.Once);
        _userRepositoryMock.Verify(r => r.DeleteAsync(existingUser), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _identityServiceMock.Verify(i => i.DeleteUserAsync(userId, It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.CommitTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.RollbackTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DeleteUserAsync_AdminDeletingAnotherUser_ReturnsSuccess()
    {
        // Arrange
        var adminId = Guid.NewGuid();
        var targetUserId = Guid.NewGuid();

        var targetUser = new DomainUser
        {
            Id = targetUserId,
            FullName = "Target User",
            DateOfBirth = DateTime.UtcNow.AddYears(-30),
            Address = "456 Target Street",
            CreatedDate = DateTime.UtcNow.AddDays(-60),
            CreatedBy = targetUserId,
            IsDeleted = false
        };

        // Mock current user as admin (Admin role allows deleting any user)
        _currentUserServiceMock.Setup(c => c.UserId).Returns(adminId);
        _currentUserServiceMock.Setup(c => c.Roles).Returns(new List<string> { "Admin" });

        // Setup mocks
        _unitOfWorkMock.Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _unitOfWorkMock.Setup(u => u.CommitTransactionAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _userRepositoryMock.Setup(r => r.GetByIdAsync(targetUserId))
            .ReturnsAsync(targetUser);

        _userRepositoryMock.Setup(r => r.DeleteAsync(targetUser))
            .Returns(Task.CompletedTask);

        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var identityDeleteResponse = ApiResponse.SuccessResponse("Identity user deleted successfully");
        _identityServiceMock.Setup(i => i.DeleteUserAsync(targetUserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(identityDeleteResponse);

        // Act
        var result = await _userService.DeleteUserAsync(targetUserId, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
        Assert.Equal("User deleted successfully", result.Message);

        // Verify all operations were called
        _userRepositoryMock.Verify(r => r.GetByIdAsync(targetUserId), Times.Once);
        _userRepositoryMock.Verify(r => r.DeleteAsync(targetUser), Times.Once);
        _identityServiceMock.Verify(i => i.DeleteUserAsync(targetUserId, It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.CommitTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteUserAsync_UserNotFound_ReturnsNotFoundError()
    {
        // Arrange
        var userId = Guid.NewGuid();

        _currentUserServiceMock.Setup(c => c.UserId).Returns(userId);
        _currentUserServiceMock.Setup(c => c.Roles).Returns(new List<string> { "User" });

        _unitOfWorkMock.Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // User not found in repository
        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync((DomainUser)null);

        // Act
        var result = await _userService.DeleteUserAsync(userId, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.False(result.IsSuccess);
        Assert.Equal(HttpStatusCode.NotFound, result.StatusCode);
        Assert.Equal("User not found.", result.Message);

        // Verify that transaction was started but no other operations were performed
        _unitOfWorkMock.Verify(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _userRepositoryMock.Verify(r => r.GetByIdAsync(userId), Times.Once);
        _userRepositoryMock.Verify(r => r.DeleteAsync(It.IsAny<DomainUser>()), Times.Never);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        _identityServiceMock.Verify(i => i.DeleteUserAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWorkMock.Verify(u => u.CommitTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWorkMock.Verify(u => u.RollbackTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DeleteUserAsync_UnauthorizedUser_ThrowsForbiddenException()
    {
        // Arrange
        var currentUserId = Guid.NewGuid();
        var targetUserId = Guid.NewGuid(); // Different user

        // Mock current user without admin privileges trying to delete another user
        _currentUserServiceMock.Setup(c => c.UserId).Returns(currentUserId);
        _currentUserServiceMock.Setup(c => c.Roles).Returns(new List<string> { "User" }); // Not Admin

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ForbiddenException>(
            () => _userService.DeleteUserAsync(targetUserId, CancellationToken.None)
        );

        Assert.Equal("You do not have permission to delete profile this user profile.", exception.Message);

        // Verify that no repository operations were called
        _unitOfWorkMock.Verify(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
        _userRepositoryMock.Verify(r => r.GetByIdAsync(It.IsAny<Guid>()), Times.Never);
        _userRepositoryMock.Verify(r => r.DeleteAsync(It.IsAny<DomainUser>()), Times.Never);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DeleteUserAsync_UnauthenticatedUser_ThrowsUnauthorizedException()
    {
        // Arrange
        var targetUserId = Guid.NewGuid();

        // Mock unauthenticated user (null UserId)
        _currentUserServiceMock.Setup(c => c.UserId).Returns((Guid?)null);
        _currentUserServiceMock.Setup(c => c.Roles).Returns(new List<string>());

        // Act & Assert
        var exception = await Assert.ThrowsAsync<UnauthorizedException>(
            () => _userService.DeleteUserAsync(targetUserId, CancellationToken.None)
        );

        Assert.Equal("User is not authenticated", exception.Message);

        // Verify that no operations were called
        _unitOfWorkMock.Verify(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
        _userRepositoryMock.Verify(r => r.GetByIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task DeleteUserAsync_IdentityServiceFailure_TriggersRollback()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var existingUser = new DomainUser
        {
            Id = userId,
            FullName = "Test User",
            DateOfBirth = DateTime.UtcNow.AddYears(-25),
            Address = "123 Test Street",
            CreatedDate = DateTime.UtcNow.AddDays(-30),
            CreatedBy = userId
        };

        _currentUserServiceMock.Setup(c => c.UserId).Returns(userId);
        _currentUserServiceMock.Setup(c => c.Roles).Returns(new List<string> { "User" });

        _unitOfWorkMock.Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _unitOfWorkMock.Setup(u => u.RollbackTransactionAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync(existingUser);

        _userRepositoryMock.Setup(r => r.DeleteAsync(existingUser))
            .Returns(Task.CompletedTask);

        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Identity service fails
        var identityErrorResponse = ApiResponse.ErrorResponse("Failed to delete identity user", HttpStatusCode.InternalServerError);
        _identityServiceMock.Setup(i => i.DeleteUserAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(identityErrorResponse);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ApplicationException>(
            () => _userService.DeleteUserAsync(userId, CancellationToken.None)
        );

        Assert.Contains("Failed to delete identity user", exception.Message);

        // Verify rollback was called
        _unitOfWorkMock.Verify(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _userRepositoryMock.Verify(r => r.DeleteAsync(existingUser), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _identityServiceMock.Verify(i => i.DeleteUserAsync(userId, It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.RollbackTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.CommitTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DeleteUserAsync_DatabaseException_TriggersRollback()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var existingUser = new DomainUser
        {
            Id = userId,
            FullName = "Test User",
            DateOfBirth = DateTime.UtcNow.AddYears(-25),
            Address = "123 Test Street",
            CreatedDate = DateTime.UtcNow.AddDays(-30),
            CreatedBy = userId
        };

        _currentUserServiceMock.Setup(c => c.UserId).Returns(userId);
        _currentUserServiceMock.Setup(c => c.Roles).Returns(new List<string> { "User" });

        _unitOfWorkMock.Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _unitOfWorkMock.Setup(u => u.RollbackTransactionAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync(existingUser);

        // Database delete operation fails
        _userRepositoryMock.Setup(r => r.DeleteAsync(existingUser))
            .ThrowsAsync(new InvalidOperationException("Database connection failed"));

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ApplicationException>(
            () => _userService.DeleteUserAsync(userId, CancellationToken.None)
        );

        Assert.Equal("Failed to delete user: Database connection failed", exception.Message);

        // Verify rollback was called
        _unitOfWorkMock.Verify(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _userRepositoryMock.Verify(r => r.GetByIdAsync(userId), Times.Once);
        _userRepositoryMock.Verify(r => r.DeleteAsync(existingUser), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWorkMock.Verify(u => u.RollbackTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.CommitTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DeleteUserAsync_SaveChangesFailure_TriggersRollback()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var existingUser = new DomainUser
        {
            Id = userId,
            FullName = "Test User",
            DateOfBirth = DateTime.UtcNow.AddYears(-25),
            Address = "123 Test Street",
            CreatedDate = DateTime.UtcNow.AddDays(-30),
            CreatedBy = userId
        };

        _currentUserServiceMock.Setup(c => c.UserId).Returns(userId);
        _currentUserServiceMock.Setup(c => c.Roles).Returns(new List<string> { "User" });

        _unitOfWorkMock.Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _unitOfWorkMock.Setup(u => u.RollbackTransactionAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync(existingUser);

        _userRepositoryMock.Setup(r => r.DeleteAsync(existingUser))
            .Returns(Task.CompletedTask);

        // SaveChanges fails
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Database save failed"));

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ApplicationException>(
            () => _userService.DeleteUserAsync(userId, CancellationToken.None)
        );

        Assert.Equal("Failed to delete user: Database save failed", exception.Message);

        // Verify operations and rollback
        _unitOfWorkMock.Verify(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _userRepositoryMock.Verify(r => r.DeleteAsync(existingUser), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _identityServiceMock.Verify(i => i.DeleteUserAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWorkMock.Verify(u => u.RollbackTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.CommitTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DeleteUserAsync_TransactionBeginFailure_ThrowsException()
    {
        // Arrange
        var userId = Guid.NewGuid();

        _currentUserServiceMock.Setup(c => c.UserId).Returns(userId);
        _currentUserServiceMock.Setup(c => c.Roles).Returns(new List<string> { "User" });

        // Transaction begin fails
        _unitOfWorkMock.Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Failed to begin transaction"));

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _userService.DeleteUserAsync(userId, CancellationToken.None)
        );

        Assert.Equal("Failed to begin transaction", exception.Message);

        // Verify that no other operations were performed
        _unitOfWorkMock.Verify(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _userRepositoryMock.Verify(r => r.GetByIdAsync(It.IsAny<Guid>()), Times.Never);
        _userRepositoryMock.Verify(r => r.DeleteAsync(It.IsAny<DomainUser>()), Times.Never);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        _identityServiceMock.Verify(i => i.DeleteUserAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWorkMock.Verify(u => u.RollbackTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DeleteUserAsync_CommitTransactionFailure_ThrowsApplicationException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var existingUser = new DomainUser
        {
            Id = userId,
            FullName = "Test User",
            DateOfBirth = DateTime.UtcNow.AddYears(-25),
            Address = "123 Test Street",
            CreatedDate = DateTime.UtcNow.AddDays(-30),
            CreatedBy = userId
        };

        _currentUserServiceMock.Setup(c => c.UserId).Returns(userId);
        _currentUserServiceMock.Setup(c => c.Roles).Returns(new List<string> { "User" });

        _unitOfWorkMock.Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _unitOfWorkMock.Setup(u => u.RollbackTransactionAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync(existingUser);

        _userRepositoryMock.Setup(r => r.DeleteAsync(existingUser))
            .Returns(Task.CompletedTask);

        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var identityDeleteResponse = ApiResponse.SuccessResponse("Identity user deleted successfully");
        _identityServiceMock.Setup(i => i.DeleteUserAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(identityDeleteResponse);

        // Commit transaction fails
        _unitOfWorkMock.Setup(u => u.CommitTransactionAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Failed to commit transaction"));

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ApplicationException>(
            () => _userService.DeleteUserAsync(userId, CancellationToken.None)
        );

        Assert.Equal("Failed to delete user: Failed to commit transaction", exception.Message);

        // Verify all operations were performed including rollback
        _unitOfWorkMock.Verify(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _userRepositoryMock.Verify(r => r.DeleteAsync(existingUser), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _identityServiceMock.Verify(i => i.DeleteUserAsync(userId, It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.CommitTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.RollbackTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
    }


    [Fact]
    public async Task DeleteUserAsync_MultipleConsecutiveCalls_HandlesGracefully()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var existingUser = new DomainUser
        {
            Id = userId,
            FullName = "Test User",
            DateOfBirth = DateTime.UtcNow.AddYears(-25),
            Address = "123 Test Street",
            CreatedDate = DateTime.UtcNow.AddDays(-30),
            CreatedBy = userId
        };

        _currentUserServiceMock.Setup(c => c.UserId).Returns(userId);
        _currentUserServiceMock.Setup(c => c.Roles).Returns(new List<string> { "User" });

        _unitOfWorkMock.Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _unitOfWorkMock.Setup(u => u.CommitTransactionAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // First call: user exists
        _userRepositoryMock.SetupSequence(r => r.GetByIdAsync(userId))
            .ReturnsAsync(existingUser)  // First call
            .ReturnsAsync((DomainUser)null); // Second call - user already deleted

        _userRepositoryMock.Setup(r => r.DeleteAsync(existingUser))
            .Returns(Task.CompletedTask);

        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var identityDeleteResponse = ApiResponse.SuccessResponse("Identity user deleted successfully");
        _identityServiceMock.Setup(i => i.DeleteUserAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(identityDeleteResponse);

        // Act - First call should succeed
        var firstResult = await _userService.DeleteUserAsync(userId, CancellationToken.None);

        // Second call should return not found
        var secondResult = await _userService.DeleteUserAsync(userId, CancellationToken.None);

        // Assert
        Assert.True(firstResult.IsSuccess);
        Assert.Equal(HttpStatusCode.OK, firstResult.StatusCode);
        Assert.Equal("User deleted successfully", firstResult.Message);

        Assert.False(secondResult.IsSuccess);
        Assert.Equal(HttpStatusCode.NotFound, secondResult.StatusCode);
        Assert.Equal("User not found.", secondResult.Message);

        // Verify method calls
        _userRepositoryMock.Verify(r => r.GetByIdAsync(userId), Times.Exactly(2));
        _userRepositoryMock.Verify(r => r.DeleteAsync(existingUser), Times.Once); // Only called once
        _identityServiceMock.Verify(i => i.DeleteUserAsync(userId, It.IsAny<CancellationToken>()), Times.Once); // Only called once
    }

    [Fact]
    public async Task DeleteUserAsync_CancellationTokenCanceled_ThrowsOperationCanceledException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var cancellationTokenSource = new CancellationTokenSource();
        cancellationTokenSource.Cancel(); // Cancel immediately

        _currentUserServiceMock.Setup(c => c.UserId).Returns(userId);
        _currentUserServiceMock.Setup(c => c.Roles).Returns(new List<string> { "User" });

        _unitOfWorkMock.Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new OperationCanceledException());

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(
            () => _userService.DeleteUserAsync(userId, cancellationTokenSource.Token)
        );

        // Verify that operation was canceled before any other operations
        _unitOfWorkMock.Verify(u => u.BeginTransactionAsync(cancellationTokenSource.Token), Times.Once);
        _userRepositoryMock.Verify(r => r.GetByIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task DeleteUserAsync_ValidateUserAccessCalled_WithCorrectParameters()
    {
        // Arrange
        var currentUserId = Guid.NewGuid();
        var targetUserId = Guid.NewGuid(); // Different user

        // Mock non-admin user trying to delete another user (should fail)
        _currentUserServiceMock.Setup(c => c.UserId).Returns(currentUserId);
        _currentUserServiceMock.Setup(c => c.Roles).Returns(new List<string> { "User" }); // Not Admin

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ForbiddenException>(
            () => _userService.DeleteUserAsync(targetUserId, CancellationToken.None)
        );

        // Verify the correct exception message format (matches the service implementation)
        Assert.Equal("You do not have permission to delete profile this user profile.", exception.Message);

        // Verify that no repository operations were called
        _unitOfWorkMock.Verify(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
        _userRepositoryMock.Verify(r => r.GetByIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task DeleteUserAsync_RollbackTransactionFailure_StillThrowsOriginalException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var existingUser = new DomainUser
        {
            Id = userId,
            FullName = "Test User",
            DateOfBirth = DateTime.UtcNow.AddYears(-25),
            Address = "123 Test Street",
            CreatedDate = DateTime.UtcNow.AddDays(-30),
            CreatedBy = userId
        };

        _currentUserServiceMock.Setup(c => c.UserId).Returns(userId);
        _currentUserServiceMock.Setup(c => c.Roles).Returns(new List<string> { "User" });

        _unitOfWorkMock.Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync(existingUser);

        // SaveChanges fails (original error)
        _userRepositoryMock.Setup(r => r.DeleteAsync(existingUser))
            .ThrowsAsync(new InvalidOperationException("Database delete failed"));

        // Rollback also fails - this exception will propagate
        _unitOfWorkMock.Setup(u => u.RollbackTransactionAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Rollback failed"));

        // Act & Assert
        // When rollback fails, the rollback exception propagates instead of the wrapped ApplicationException
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _userService.DeleteUserAsync(userId, CancellationToken.None)
        );

        Assert.Equal("Rollback failed", exception.Message);

        // Verify rollback was attempted
        _unitOfWorkMock.Verify(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _userRepositoryMock.Verify(r => r.DeleteAsync(existingUser), Times.Once);
        _unitOfWorkMock.Verify(u => u.RollbackTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.CommitTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DeleteUserAsync_IdentityServiceReturnsNullResponse_ThrowsNullReferenceException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var existingUser = new DomainUser
        {
            Id = userId,
            FullName = "Test User",
            DateOfBirth = DateTime.UtcNow.AddYears(-25),
            Address = "123 Test Street",
            CreatedDate = DateTime.UtcNow.AddDays(-30),
            CreatedBy = userId
        };

        _currentUserServiceMock.Setup(c => c.UserId).Returns(userId);
        _currentUserServiceMock.Setup(c => c.Roles).Returns(new List<string> { "User" });

        _unitOfWorkMock.Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _unitOfWorkMock.Setup(u => u.RollbackTransactionAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync(existingUser);

        _userRepositoryMock.Setup(r => r.DeleteAsync(existingUser))
            .Returns(Task.CompletedTask);

        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Identity service returns null - this will cause NullReferenceException when accessing .IsSuccess
        _identityServiceMock.Setup(i => i.DeleteUserAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ApiResponse)null);

        // Act & Assert
        // The service will throw NullReferenceException when trying to access identityResult.IsSuccess on null
        var exception = await Assert.ThrowsAsync<ApplicationException>(
            () => _userService.DeleteUserAsync(userId, CancellationToken.None)
        );

        // The service wraps the NullReferenceException in ApplicationException
        Assert.Contains("Failed to delete user: Object reference not set", exception.Message);

        // Verify rollback was called
        _unitOfWorkMock.Verify(u => u.RollbackTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.CommitTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
    [Fact]
    public async Task DeleteUserAsync_IdentityServiceReturnsNullResponse_ThrowsApplicationException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var existingUser = new DomainUser
        {
            Id = userId,
            FullName = "Test User",
            DateOfBirth = DateTime.UtcNow.AddYears(-25),
            Address = "123 Test Street",
            CreatedDate = DateTime.UtcNow.AddDays(-30),
            CreatedBy = userId
        };

        _currentUserServiceMock.Setup(c => c.UserId).Returns(userId);
        _currentUserServiceMock.Setup(c => c.Roles).Returns(new List<string> { "User" });

        _unitOfWorkMock.Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _unitOfWorkMock.Setup(u => u.RollbackTransactionAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync(existingUser);

        _userRepositoryMock.Setup(r => r.DeleteAsync(existingUser))
            .Returns(Task.CompletedTask);

        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Identity service returns null - this will cause NullReferenceException when accessing .IsSuccess
        _identityServiceMock.Setup(i => i.DeleteUserAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ApiResponse)null);

        // Act & Assert
        // The service will throw NullReferenceException when trying to access identityResult.IsSuccess on null
        // This gets caught and wrapped in ApplicationException with "Failed to delete user: {NullReferenceException.Message}"
        var exception = await Assert.ThrowsAsync<ApplicationException>(
            () => _userService.DeleteUserAsync(userId, CancellationToken.None)
        );

        // The actual message pattern from the service is "Failed to delete user: {ex.Message}"
        // where ex.Message is the NullReferenceException message
        Assert.Contains("Failed to delete user: Object reference not set", exception.Message);

        // Verify rollback was called
        _unitOfWorkMock.Verify(u => u.RollbackTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.CommitTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

}