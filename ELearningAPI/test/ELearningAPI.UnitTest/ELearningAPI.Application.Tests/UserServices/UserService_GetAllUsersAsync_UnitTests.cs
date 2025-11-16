using System.Net;
using AutoMapper;
using ELearningAPI.Application.DTOs.Auth;
using ELearningAPI.Application.DTOs.User;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Domain.Entities;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.UserServices;

public class UserService_GetAllUsersAsync_UnitTests : UserService_Base_UnitTests
{
    [Fact]
    public async Task GetAllUsersAsync_WithMultipleUsers_ReturnsSuccessWithUserList()
    {
        // Arrange
        var user1Id = Guid.NewGuid();
        var user2Id = Guid.NewGuid();
        var user3Id = Guid.NewGuid();

        var domainUsers = new List<DomainUser>
        {
            new DomainUser
            {
                Id = user1Id,
                FullName = "John Doe",
                DateOfBirth = DateTime.UtcNow.AddYears(-25),
                Address = "123 Main Street",
                CreatedDate = DateTime.UtcNow.AddDays(-30),
                CreatedBy = user1Id
            },
            new DomainUser
            {
                Id = user2Id,
                FullName = "Jane Smith",
                DateOfBirth = DateTime.UtcNow.AddYears(-30),
                Address = "456 Oak Avenue",
                CreatedDate = DateTime.UtcNow.AddDays(-60),
                CreatedBy = user2Id
            },
            new DomainUser
            {
                Id = user3Id,
                FullName = "Bob Johnson",
                DateOfBirth = DateTime.UtcNow.AddYears(-35),
                Address = "789 Pine Road",
                CreatedDate = DateTime.UtcNow.AddDays(-90),
                CreatedBy = user3Id
            }
        };

        // Mock application user data for identity service
        var applicationUsers = new Dictionary<Guid, RegisterDto>
        {
            { user1Id, new RegisterDto("john.doe", "john@example.com", "hashedPassword1") },
            { user2Id, new RegisterDto("jane.smith", "jane@example.com", "hashedPassword2") },
            { user3Id, new RegisterDto("bob.johnson", "bob@example.com", "hashedPassword3") }
        };

        // Mock user roles
        var userRoles = new Dictionary<Guid, List<string>>
        {
            { user1Id, new List<string> { "User" } },
            { user2Id, new List<string> { "Admin", "User" } },
            { user3Id, new List<string> { "User" } }
        };

        // Setup repository mock
        _userRepositoryMock.Setup(r => r.GetQueryAsync())
            .ReturnsAsync(domainUsers.AsQueryable());

        // Setup identity service mocks for each user
        foreach (var kvp in applicationUsers)
        {
            _identityServiceMock.Setup(i => i.GetUserByIdAsync(kvp.Key, It.IsAny<CancellationToken>()))
                .ReturnsAsync(kvp.Value);
        }

        // Setup role service mocks for each user
        foreach (var kvp in userRoles)
        {
            _roleServiceMock.Setup(r => r.GetRoles(kvp.Key))
                .Returns(kvp.Value);
        }

        // Act
        var result = await _userService.GetAllUsersAsync(CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.IsSuccess);
        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
        Assert.Equal("Users retrieved successfully", result.Message);
        Assert.NotNull(result.Data);
        Assert.Equal(3, result.Data.Count());

        var resultList = result.Data.ToList();
        
        // Verify first user
        var user1Result = resultList[0];
        Assert.Equal(user1Id, user1Result.Id);
        Assert.Equal("John Doe", user1Result.FullName);
        Assert.Equal("john.doe", user1Result.UserName);
        Assert.Equal("john@example.com", user1Result.Email);
        Assert.Single(user1Result.Roles);
        Assert.Contains("User", user1Result.Roles);

        // Verify second user
        var user2Result = resultList[1];
        Assert.Equal(user2Id, user2Result.Id);
        Assert.Equal("Jane Smith", user2Result.FullName);
        Assert.Equal("jane.smith", user2Result.UserName);
        Assert.Equal("jane@example.com", user2Result.Email);
        Assert.Equal(2, user2Result.Roles.Count);
        Assert.Contains("Admin", user2Result.Roles);
        Assert.Contains("User", user2Result.Roles);

        // Verify third user
        var user3Result = resultList[2];
        Assert.Equal(user3Id, user3Result.Id);
        Assert.Equal("Bob Johnson", user3Result.FullName);
        Assert.Equal("bob.johnson", user3Result.UserName);
        Assert.Equal("bob@example.com", user3Result.Email);
        Assert.Single(user3Result.Roles);
        Assert.Contains("User", user3Result.Roles);

        // Verify method calls
        _userRepositoryMock.Verify(r => r.GetQueryAsync(), Times.Once);
        _identityServiceMock.Verify(i => i.GetUserByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Exactly(3));
        _roleServiceMock.Verify(r => r.GetRoles(It.IsAny<Guid>()), Times.Exactly(3));
    }

    [Fact]
    public async Task GetAllUsersAsync_WithSingleUser_ReturnsSuccessWithSingleUser()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var domainUser = new DomainUser
        {
            Id = userId,
            FullName = "Single User",
            DateOfBirth = DateTime.UtcNow.AddYears(-28),
            Address = "789 Single User Street",
            CreatedDate = DateTime.UtcNow.AddDays(-15),
            CreatedBy = userId
        };

        var applicationUser = new RegisterDto("single.user", "single@example.com", "hashedPassword");
        var roles = new List<string> { "User" };

        _userRepositoryMock.Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new List<DomainUser> { domainUser }.AsQueryable());

        _identityServiceMock.Setup(i => i.GetUserByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(applicationUser);

        _roleServiceMock.Setup(r => r.GetRoles(userId))
            .Returns(roles);

        // Act
        var result = await _userService.GetAllUsersAsync(CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.IsSuccess);
        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
        Assert.Equal("Users retrieved successfully", result.Message);
        Assert.NotNull(result.Data);
        Assert.Single(result.Data);

        var singleUser = result.Data.First();
        Assert.Equal(userId, singleUser.Id);
        Assert.Equal("Single User", singleUser.FullName);
        Assert.Equal("single.user", singleUser.UserName);
        Assert.Equal("single@example.com", singleUser.Email);
        Assert.Equal(roles, singleUser.Roles);

        // Verify method calls
        _userRepositoryMock.Verify(r => r.GetQueryAsync(), Times.Once);
        _identityServiceMock.Verify(i => i.GetUserByIdAsync(userId, It.IsAny<CancellationToken>()), Times.Once);
        _roleServiceMock.Verify(r => r.GetRoles(userId), Times.Once);
    }

    [Fact]
    public async Task GetAllUsersAsync_EmptyUserList_ReturnsSuccessWithEmptyList()
    {
        // Arrange
        var emptyUserList = new List<DomainUser>();

        _userRepositoryMock.Setup(r => r.GetQueryAsync())
            .ReturnsAsync(emptyUserList.AsQueryable());

        // Act
        var result = await _userService.GetAllUsersAsync(CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.IsSuccess);
        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
        Assert.Equal("Users retrieved successfully", result.Message);
        Assert.NotNull(result.Data);
        Assert.Empty(result.Data);

        // Verify method calls
        _userRepositoryMock.Verify(r => r.GetQueryAsync(), Times.Once);
        _identityServiceMock.Verify(i => i.GetUserByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
        _roleServiceMock.Verify(r => r.GetRoles(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task GetAllUsersAsync_IdentityServiceReturnsNull_ThrowsNotFoundException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var domainUser = new DomainUser
        {
            Id = userId,
            FullName = "User with Missing Identity",
            DateOfBirth = DateTime.UtcNow.AddYears(-25),
            Address = "123 Missing Identity Street",
            CreatedDate = DateTime.UtcNow.AddDays(-30),
            CreatedBy = userId
        };

        _userRepositoryMock.Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new List<DomainUser> { domainUser }.AsQueryable());

        // Identity service returns null for this user
        _identityServiceMock.Setup(i => i.GetUserByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((RegisterDto)null);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<NotFoundException>(
            () => _userService.GetAllUsersAsync(CancellationToken.None)
        );

        Assert.Equal("Application user not found.", exception.Message);

        // Verify method calls
        _userRepositoryMock.Verify(r => r.GetQueryAsync(), Times.Once);
        _identityServiceMock.Verify(i => i.GetUserByIdAsync(userId, It.IsAny<CancellationToken>()), Times.Once);
        _roleServiceMock.Verify(r => r.GetRoles(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task GetAllUsersAsync_UsersWithDifferentRoles_ReturnsCorrectRoleAssignments()
    {
        // Arrange
        var adminId = Guid.NewGuid();
        var instructorId = Guid.NewGuid();
        var studentId = Guid.NewGuid();

        var domainUsers = new List<DomainUser>
        {
            new DomainUser { Id = adminId, FullName = "Admin User", DateOfBirth = DateTime.UtcNow.AddYears(-40), Address = "Admin Street" },
            new DomainUser { Id = instructorId, FullName = "Instructor User", DateOfBirth = DateTime.UtcNow.AddYears(-35), Address = "Instructor Street" },
            new DomainUser { Id = studentId, FullName = "Student User", DateOfBirth = DateTime.UtcNow.AddYears(-20), Address = "Student Street" }
        };

        var applicationUsers = new Dictionary<Guid, RegisterDto>
        {
            { adminId, new RegisterDto("admin", "admin@example.com", "hashedPassword") },
            { instructorId, new RegisterDto("instructor", "instructor@example.com", "hashedPassword") },
            { studentId, new RegisterDto("student", "student@example.com", "hashedPassword") }
        };

        var userRoles = new Dictionary<Guid, List<string>>
        {
            { adminId, new List<string> { "Admin", "User" } },
            { instructorId, new List<string> { "Instructor", "User" } },
            { studentId, new List<string> { "User" } }
        };

        _userRepositoryMock.Setup(r => r.GetQueryAsync())
            .ReturnsAsync(domainUsers.AsQueryable());

        foreach (var kvp in applicationUsers)
        {
            _identityServiceMock.Setup(i => i.GetUserByIdAsync(kvp.Key, It.IsAny<CancellationToken>()))
                .ReturnsAsync(kvp.Value);
        }

        foreach (var kvp in userRoles)
        {
            _roleServiceMock.Setup(r => r.GetRoles(kvp.Key))
                .Returns(kvp.Value);
        }

        // Act
        var result = await _userService.GetAllUsersAsync(CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(3, result.Data.Count());

        var resultList = result.Data.ToList();
        
        // Verify admin user roles
        var admin = resultList.First(u => u.FullName == "Admin User");
        Assert.Contains("Admin", admin.Roles);
        Assert.Contains("User", admin.Roles);
        Assert.Equal(2, admin.Roles.Count);

        // Verify instructor user roles
        var instructor = resultList.First(u => u.FullName == "Instructor User");
        Assert.Contains("Instructor", instructor.Roles);
        Assert.Contains("User", instructor.Roles);
        Assert.Equal(2, instructor.Roles.Count);

        // Verify student user roles
        var student = resultList.First(u => u.FullName == "Student User");
        Assert.Contains("User", student.Roles);
        Assert.Single(student.Roles);
    }

    [Fact]
    public async Task GetAllUsersAsync_RepositoryThrowsException_PropagatesException()
    {
        // Arrange
        _userRepositoryMock.Setup(r => r.GetQueryAsync())
            .ThrowsAsync(new InvalidOperationException("Database connection failed"));

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _userService.GetAllUsersAsync(CancellationToken.None)
        );

        Assert.Equal("Database connection failed", exception.Message);

        // Verify method calls
        _userRepositoryMock.Verify(r => r.GetQueryAsync(), Times.Once);
        _identityServiceMock.Verify(i => i.GetUserByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
        _roleServiceMock.Verify(r => r.GetRoles(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task GetAllUsersAsync_IdentityServiceThrowsException_PropagatesException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var domainUser = new DomainUser
        {
            Id = userId,
            FullName = "Test User",
            DateOfBirth = DateTime.UtcNow.AddYears(-25),
            Address = "123 Test Street"
        };

        _userRepositoryMock.Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new List<DomainUser> { domainUser }.AsQueryable());

        _identityServiceMock.Setup(i => i.GetUserByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Identity service error"));

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _userService.GetAllUsersAsync(CancellationToken.None)
        );

        Assert.Equal("Identity service error", exception.Message);

        // Verify method calls
        _userRepositoryMock.Verify(r => r.GetQueryAsync(), Times.Once);
        _identityServiceMock.Verify(i => i.GetUserByIdAsync(userId, It.IsAny<CancellationToken>()), Times.Once);
        _roleServiceMock.Verify(r => r.GetRoles(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task GetAllUsersAsync_RoleServiceThrowsException_PropagatesException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var domainUser = new DomainUser
        {
            Id = userId,
            FullName = "Test User",
            DateOfBirth = DateTime.UtcNow.AddYears(-25),
            Address = "123 Test Street"
        };

        var applicationUser = new RegisterDto("test.user", "test@example.com", "hashedPassword");

        _userRepositoryMock.Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new List<DomainUser> { domainUser }.AsQueryable());

        _identityServiceMock.Setup(i => i.GetUserByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(applicationUser);

        _roleServiceMock.Setup(r => r.GetRoles(userId))
            .Throws(new InvalidOperationException("Role service error"));

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _userService.GetAllUsersAsync(CancellationToken.None)
        );

        Assert.Equal("Role service error", exception.Message);

        // Verify method calls
        _userRepositoryMock.Verify(r => r.GetQueryAsync(), Times.Once);
        _identityServiceMock.Verify(i => i.GetUserByIdAsync(userId, It.IsAny<CancellationToken>()), Times.Once);
        _roleServiceMock.Verify(r => r.GetRoles(userId), Times.Once);
    }
}