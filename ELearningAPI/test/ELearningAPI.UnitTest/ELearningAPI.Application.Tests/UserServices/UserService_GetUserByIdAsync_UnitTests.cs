using System.Net;
using ELearningAPI.Application.DTOs.User;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Application.Common;  // Add this import for AuthorizationHelpers

using Moq;
using ELearningAPI.Application.DTOs.Auth;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.UserServices;

public class UserService_GetUserByIdAsync_UnitTests : UserService_Base_UnitTests
{
  [Fact]
public async Task GetUserByIdAsync_ValidId_ReturnsSuccessWithUserDto()
{
    // Arrange
    var userId = Guid.NewGuid();
    var currentUserId = userId; // Same user accessing their own profile

    // Create ApplicationUser DTO for Identity Service
    var applicationUserDto = new RegisterDto(
        Username: "test@example.com",
        Email: "test@example.com",
        Password: "hashedPassword"
    );

    var domainUser = new DomainUser
    {
        Id = userId,
        FullName = "Test User",
        DateOfBirth = DateTime.UtcNow.AddYears(-25),
        Address = "123 Test Street",
        CreatedDate = DateTime.UtcNow,
        CreatedBy = userId
    };

    var roles = new List<string> { "User" };

    // Mock current user service to allow access (user accessing their own profile)
    _currentUserServiceMock.Setup(c => c.UserId).Returns(currentUserId);
    _currentUserServiceMock.Setup(c => c.Roles).Returns(new List<string> { "Admin" }); // Admin role

    // Mock IdentityService to return the ApplicationUser DTO
    _identityServiceMock.Setup(i => i.GetUserByIdAsync(userId, It.IsAny<CancellationToken>()))
        .ReturnsAsync(applicationUserDto);

    // Mock DomainUser repository
    _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
        .ReturnsAsync(domainUser);

    _roleServiceMock.Setup(r => r.GetRoles(userId))
        .Returns(roles); 
        
    // Act
        var result = await _userService.GetUserByIdAsync(userId, CancellationToken.None);

    // Assert
    Assert.True(result.IsSuccess);
    Assert.Equal(HttpStatusCode.OK, result.StatusCode);
    Assert.Equal("User retrieved successfully", result.Message);
    Assert.NotNull(result.Data);
    Assert.Equal(userId, result.Data.Id);
    Assert.Equal(domainUser.FullName, result.Data.FullName);
    Assert.Equal(applicationUserDto.Username, result.Data.UserName);
    Assert.Equal(applicationUserDto.Email, result.Data.Email);
    Assert.Equal(roles, result.Data.Roles);

    // Verify method calls - remove mapper verification
    _identityServiceMock.Verify(i => i.GetUserByIdAsync(userId, It.IsAny<CancellationToken>()), Times.Once);
    _userRepositoryMock.Verify(r => r.GetByIdAsync(userId), Times.Once);
    _roleServiceMock.Verify(r => r.GetRoles(userId), Times.Once);
}

[Fact]
public async Task GetUserByIdAsync_ApplicationUserNotFound_ThrowsNotFoundException()
{
    // Arrange
    var userId = Guid.NewGuid();
    var currentUserId = userId; // Same user accessing their own profile

    var domainUser = new DomainUser
    {
        Id = userId,
        FullName = "Test User",
        DateOfBirth = DateTime.UtcNow.AddYears(-25),
        Address = "123 Test Street",
        CreatedDate = DateTime.UtcNow,
        CreatedBy = userId
    };

    // Mock current user service to allow access
    _currentUserServiceMock.Setup(c => c.UserId).Returns(currentUserId);
    _currentUserServiceMock.Setup(c => c.Roles).Returns(new List<string> { "Admin" });

    // Mock DomainUser repository to return user
    _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
        .ReturnsAsync(domainUser);

    // Mock IdentityService to return null (application user not found)
    _identityServiceMock.Setup(i => i.GetUserByIdAsync(userId, It.IsAny<CancellationToken>()))
        .ReturnsAsync((RegisterDto)null);

    // Act & Assert
    var exception = await Assert.ThrowsAsync<NotFoundException>(
        () => _userService.GetUserByIdAsync(userId, CancellationToken.None)
    );

    Assert.Equal("Application user not found.", exception.Message);

    // Verify that both services were called
    _userRepositoryMock.Verify(r => r.GetByIdAsync(userId), Times.Once);
    _identityServiceMock.Verify(i => i.GetUserByIdAsync(userId, It.IsAny<CancellationToken>()), Times.Once);
    _roleServiceMock.Verify(r => r.GetRoles(It.IsAny<Guid>()), Times.Never);
    _mapperMock.Verify(m => m.Map<UserDto>(It.IsAny<DomainUser>()), Times.Never);
}

   [Fact]
   public async Task GetUserByIdAsync_UserNotFound_ThrowsNotFoundException()
   {
       // Arrange
       var userId = Guid.NewGuid();
       var currentUserId = userId; // Same user accessing their own profile

       // Mock current user service to allow access
       _currentUserServiceMock.Setup(c => c.UserId).Returns(currentUserId);
        _currentUserServiceMock.Setup(c => c.Roles).Returns(new List<string> { "Admin" }); // Admin role  
        
       _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
           .ReturnsAsync((DomainUser)null);

       // Act & Assert
       var exception = await Assert.ThrowsAsync<NotFoundException>(
           () => _userService.GetUserByIdAsync(userId, CancellationToken.None)
       );

       Assert.Equal("User not found.", exception.Message);

       // Verify that repository was called but other services were not
       _userRepositoryMock.Verify(r => r.GetByIdAsync(userId), Times.Once);
       _roleServiceMock.Verify(r => r.GetRoles(It.IsAny<Guid>()), Times.Never);
       _mapperMock.Verify(m => m.Map<UserDto>(It.IsAny<DomainUser>()), Times.Never);
   }

   [Fact]
   public async Task GetUserByIdAsync_UnauthorizedAccess_ThrowsForbiddenException()
   {
       // Arrange
       var userId = Guid.NewGuid();
       var currentUserId = Guid.NewGuid(); // Different user

       // Mock current user service to deny access
       _currentUserServiceMock.Setup(c => c.UserId).Returns(currentUserId);
                _currentUserServiceMock.Setup(c => c.Roles).Returns(new List<string> { "User" });

       // Act & Assert
       var exception = await Assert.ThrowsAsync<ForbiddenException>(
           () => _userService.GetUserByIdAsync(userId, CancellationToken.None)
       );

       Assert.Equal("You do not have permission to view this user profile.", exception.Message);

       // Verify that repository and other services were not called
       _userRepositoryMock.Verify(r => r.GetByIdAsync(It.IsAny<Guid>()), Times.Never);
       _roleServiceMock.Verify(r => r.GetRoles(It.IsAny<Guid>()), Times.Never);
       _mapperMock.Verify(m => m.Map<UserDto>(It.IsAny<DomainUser>()), Times.Never);
   }

   [Fact]
   public async Task GetUserByIdAsync_UnauthenticatedUser_ThrowsUnauthorizedException()
   {
       // Arrange
       var userId = Guid.NewGuid();

       // Mock current user service with no authenticated user
       _currentUserServiceMock.Setup(c => c.UserId).Returns((Guid?)null);
        _currentUserServiceMock.Setup(c => c.Roles).Returns(new List<string>()); // No roles
        
       // Act & Assert
    var exception = await Assert.ThrowsAsync<UnauthorizedException>(
           () => _userService.GetUserByIdAsync(userId, CancellationToken.None)
       );

       Assert.Equal("User is not authenticated", exception.Message);

       // Verify that repository and other services were not called
       _userRepositoryMock.Verify(r => r.GetByIdAsync(It.IsAny<Guid>()), Times.Never);
       _roleServiceMock.Verify(r => r.GetRoles(It.IsAny<Guid>()), Times.Never);
       _mapperMock.Verify(m => m.Map<UserDto>(It.IsAny<DomainUser>()), Times.Never);
   }
}
