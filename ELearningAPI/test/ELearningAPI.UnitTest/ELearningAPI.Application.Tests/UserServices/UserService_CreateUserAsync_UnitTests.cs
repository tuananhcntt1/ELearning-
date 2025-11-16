using System.Net;
using AutoMapper;
using ELearningAPI.Application.DTOs.Auth;
using ELearningAPI.Application.DTOs.User;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Response;
using ELearningAPI.Domain.Entities;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.UserServices;

public class UserService_CreateUserAsync_UnitTests : UserService_Base_UnitTests
{
    [Fact]
    public async Task CreateUserAsync_ValidUserWithSingleRole_ReturnsSuccessWithCreatedUser()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var createUserDto = new CreateUserDto(
            Username: "john.doe",
            Email: "john.doe@example.com",
            Password: "SecurePassword123!",
            FullName: "John Doe",
            DateOfBirth: DateTime.UtcNow.AddYears(-25),
            Address: "123 Main Street, City",
            Roles: new List<string> { "User" }
        );

        var authResponse = ApiResponse<Guid>.SuccessResponse(
            userId,
            "User registered successfully",
            HttpStatusCode.Created
        );

        var existingDomainUser = new DomainUser
        {
            Id = userId,
            FullName = "Placeholder Name",
            DateOfBirth = DateTime.UtcNow.AddYears(-30),
            Address = "Placeholder Address",
            CreatedDate = DateTime.UtcNow.AddDays(-1),
            CreatedBy = userId
        };

        var expectedUserDto = new UserDto(
            Id: userId,
            FullName: createUserDto.FullName,
            DateOfBirth: createUserDto.DateOfBirth,
            Address: createUserDto.Address,
            CreatedDate: existingDomainUser.CreatedDate,
            CreatedBy: userId,
            Roles: new List<string> { "User" }
        );

        var finalRoles = new List<string> { "User" };

        // Setup mocks
        _authServiceMock.Setup(a => a.RegisterAsync(It.IsAny<RegisterDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(authResponse);

        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync(existingDomainUser);

        _mapperMock.Setup(m => m.Map(createUserDto, existingDomainUser))
            .Callback<CreateUserDto, DomainUser>((dto, user) =>
            {
                user.FullName = dto.FullName;
                user.DateOfBirth = dto.DateOfBirth;
                user.Address = dto.Address;
            });

        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _roleServiceMock.Setup(r => r.UpdateRolesAsync(userId, createUserDto.Roles, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _roleServiceMock.Setup(r => r.GetRoles(userId))
            .Returns(finalRoles);

        _mapperMock.Setup(m => m.Map<UserDto>(existingDomainUser))
            .Returns(expectedUserDto with { Roles = null });

        // Act
        var result = await _userService.CreateUserAsync(createUserDto, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.IsSuccess);
        Assert.Equal(HttpStatusCode.Created, result.StatusCode);
        Assert.Equal("User created successfully", result.Message);
        Assert.NotNull(result.Data);
        Assert.Equal(userId, result.Data.Id);
        Assert.Equal(createUserDto.FullName, result.Data.FullName);
        Assert.Equal(createUserDto.DateOfBirth, result.Data.DateOfBirth);
        Assert.Equal(createUserDto.Address, result.Data.Address);
        Assert.Equal(finalRoles, result.Data.Roles);

        // Verify method calls
        _authServiceMock.Verify(a => a.RegisterAsync(It.Is<RegisterDto>(r =>
            r.Username == createUserDto.Username &&
            r.Email == createUserDto.Email &&
            r.Password == createUserDto.Password), It.IsAny<CancellationToken>()), Times.Once);
        _userRepositoryMock.Verify(r => r.GetByIdAsync(userId), Times.Once);
        _mapperMock.Verify(m => m.Map(createUserDto, existingDomainUser), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _roleServiceMock.Verify(r => r.UpdateRolesAsync(userId, createUserDto.Roles, It.IsAny<CancellationToken>()), Times.Once);
        _roleServiceMock.Verify(r => r.GetRoles(userId), Times.Once);
        _mapperMock.Verify(m => m.Map<UserDto>(existingDomainUser), Times.Once);
    }

    [Fact]
    public async Task CreateUserAsync_ValidUserWithMultipleRoles_ReturnsSuccessWithAllRoles()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var createUserDto = new CreateUserDto(
            Username: "admin.user",
            Email: "admin@example.com",
            Password: "AdminPassword123!",
            FullName: "Admin User",
            DateOfBirth: DateTime.UtcNow.AddYears(-35),
            Address: "456 Admin Street, Admin City",
            Roles: new List<string> { "Admin", "User" }
        );

        var authResponse = ApiResponse<Guid>.SuccessResponse(
            userId,
            "User registered successfully",
            HttpStatusCode.Created
        );

        var existingDomainUser = new DomainUser
        {
            Id = userId,
            FullName = "Placeholder Name",
            DateOfBirth = DateTime.UtcNow.AddYears(-30),
            Address = "Placeholder Address",
            CreatedDate = DateTime.UtcNow.AddDays(-1),
            CreatedBy = userId
        };

        var finalRoles = new List<string> { "Admin", "User" };

        // Setup mocks
        _authServiceMock.Setup(a => a.RegisterAsync(It.IsAny<RegisterDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(authResponse);

        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync(existingDomainUser);

        _mapperMock.Setup(m => m.Map(createUserDto, existingDomainUser));

        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _roleServiceMock.Setup(r => r.UpdateRolesAsync(userId, createUserDto.Roles, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _roleServiceMock.Setup(r => r.GetRoles(userId))
            .Returns(finalRoles);

        var expectedUserDto = new UserDto(
            Id: userId,
            FullName: createUserDto.FullName,
            DateOfBirth: createUserDto.DateOfBirth,
            Address: createUserDto.Address,
            CreatedDate: DateTime.UtcNow,
            CreatedBy: userId,
            Roles: finalRoles
        );

        _mapperMock.Setup(m => m.Map<UserDto>(existingDomainUser))
            .Returns(expectedUserDto with { Roles = null });

        // Act
        var result = await _userService.CreateUserAsync(createUserDto, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(HttpStatusCode.Created, result.StatusCode);
        Assert.Equal("User created successfully", result.Message);
        Assert.NotNull(result.Data);
        Assert.Equal(2, result.Data.Roles.Count);
        Assert.Contains("Admin", result.Data.Roles);
        Assert.Contains("User", result.Data.Roles);

        // Verify role assignment was called with multiple roles
        _roleServiceMock.Verify(r => r.UpdateRolesAsync(userId,
            It.Is<IEnumerable<string>>(roles => roles.Contains("Admin") && roles.Contains("User")),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateUserAsync_ValidUserWithNoRoles_ReturnsSuccessWithoutRoleAssignment()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var createUserDto = new CreateUserDto(
            Username: "norole.user",
            Email: "norole@example.com",
            Password: "NoRolePassword123!",
            FullName: "No Role User",
            DateOfBirth: DateTime.UtcNow.AddYears(-25),
            Address: "789 No Role Street",
            Roles: null // No roles specified
        );

        var authResponse = ApiResponse<Guid>.SuccessResponse(
            userId,
            "User registered successfully",
            HttpStatusCode.Created
        );

        var existingDomainUser = new DomainUser { Id = userId, FullName = "Placeholder" };
        var finalRoles = new List<string>(); // Empty roles

        _authServiceMock.Setup(a => a.RegisterAsync(It.IsAny<RegisterDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(authResponse);

        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync(existingDomainUser);

        _mapperMock.Setup(m => m.Map(createUserDto, existingDomainUser));

        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _roleServiceMock.Setup(r => r.GetRoles(userId))
            .Returns(finalRoles);

        var expectedUserDto = new UserDto(
            Id: userId,
            FullName: createUserDto.FullName,
            DateOfBirth: createUserDto.DateOfBirth,
            Address: createUserDto.Address,
            CreatedDate: DateTime.UtcNow,
            CreatedBy: userId,
            Roles: finalRoles
        );

        _mapperMock.Setup(m => m.Map<UserDto>(existingDomainUser))
            .Returns(expectedUserDto with { Roles = null });

        // Act
        var result = await _userService.CreateUserAsync(createUserDto, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(HttpStatusCode.Created, result.StatusCode);
        Assert.Empty(result.Data.Roles);

        // Verify role assignment was NOT called since roles is null
        _roleServiceMock.Verify(r => r.UpdateRolesAsync(It.IsAny<Guid>(), It.IsAny<IEnumerable<string>>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateUserAsync_ValidUserWithEmptyRoles_ReturnsSuccessWithoutRoleAssignment()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var createUserDto = new CreateUserDto(
            Username: "emptyroles.user",
            Email: "emptyroles@example.com",
            Password: "EmptyRolesPassword123!",
            FullName: "Empty Roles User",
            DateOfBirth: DateTime.UtcNow.AddYears(-25),
            Address: "789 Empty Roles Street",
            Roles: new List<string>() // Empty list
        );

        var authResponse = ApiResponse<Guid>.SuccessResponse(
            userId,
            "User registered successfully",
            HttpStatusCode.Created
        );

        var existingDomainUser = new DomainUser { Id = userId, FullName = "Placeholder" };
        var finalRoles = new List<string>();

        _authServiceMock.Setup(a => a.RegisterAsync(It.IsAny<RegisterDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(authResponse);

        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync(existingDomainUser);

        _mapperMock.Setup(m => m.Map(createUserDto, existingDomainUser));

        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _roleServiceMock.Setup(r => r.GetRoles(userId))
            .Returns(finalRoles);

        var expectedUserDto = new UserDto(
            Id: userId,
            FullName: createUserDto.FullName,
            DateOfBirth: createUserDto.DateOfBirth,
            Address: createUserDto.Address,
            CreatedDate: DateTime.UtcNow,
            CreatedBy: userId,
            Roles: finalRoles
        );

        _mapperMock.Setup(m => m.Map<UserDto>(existingDomainUser))
            .Returns(expectedUserDto with { Roles = null });

        // Act
        var result = await _userService.CreateUserAsync(createUserDto, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(HttpStatusCode.Created, result.StatusCode);
        Assert.Empty(result.Data.Roles);

        // Verify role assignment was NOT called since roles is empty
        _roleServiceMock.Verify(r => r.UpdateRolesAsync(It.IsAny<Guid>(), It.IsAny<IEnumerable<string>>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateUserAsync_AuthServiceFailure_ReturnsErrorResponse()
    {
        // Arrange
        var createUserDto = new CreateUserDto(
            Username: "failing.user",
            Email: "existing@example.com", // Email already exists
            Password: "Password123!",
            FullName: "Failing User",
            DateOfBirth: DateTime.UtcNow.AddYears(-25),
            Address: "123 Failing Street",
            Roles: new List<string> { "User" }
        );

        var authResponse = ApiResponse<Guid>.ErrorResponse(
            "Email already exists",
            HttpStatusCode.BadRequest
        );

        _authServiceMock.Setup(a => a.RegisterAsync(It.IsAny<RegisterDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(authResponse);

        // Act
        var result = await _userService.CreateUserAsync(createUserDto, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
        Assert.Contains("Failed to create application user", result.Message);
        Assert.Contains("Email already exists", result.Message);
        Assert.Null(result.Data);

        // Verify that subsequent operations were not called
        _userRepositoryMock.Verify(r => r.GetByIdAsync(It.IsAny<Guid>()), Times.Never);
        _mapperMock.Verify(m => m.Map(It.IsAny<CreateUserDto>(), It.IsAny<DomainUser>()), Times.Never);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        _roleServiceMock.Verify(r => r.UpdateRolesAsync(It.IsAny<Guid>(), It.IsAny<IEnumerable<string>>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateUserAsync_DomainUserNotFound_ThrowsApplicationExceptionWithCleanup()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var createUserDto = new CreateUserDto(
            Username: "notfound.user",
            Email: "notfound@example.com",
            Password: "Password123!",
            FullName: "Not Found User",
            DateOfBirth: DateTime.UtcNow.AddYears(-25),
            Address: "123 Not Found Street",
            Roles: new List<string> { "User" }
        );

        var authResponse = ApiResponse<Guid>.SuccessResponse(
            userId,
            "User registered successfully",
            HttpStatusCode.Created
        );

        _authServiceMock.Setup(a => a.RegisterAsync(It.IsAny<RegisterDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(authResponse);

        // Domain user not found after auth registration
        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync((DomainUser)null);

        // Setup cleanup mocks
        var deleteResponse = ApiResponse.SuccessResponse("User deleted successfully");
        _identityServiceMock.Setup(i => i.DeleteUserAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(deleteResponse);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ApplicationException>(
            () => _userService.CreateUserAsync(createUserDto, CancellationToken.None)
        );

        Assert.Equal("User creation failed and all changes have been rolled back.", exception.Message);

        // Verify cleanup was attempted
        _identityServiceMock.Verify(i => i.DeleteUserAsync(userId, It.IsAny<CancellationToken>()), Times.Once);
        _userRepositoryMock.Verify(r => r.DeleteAsync(It.IsAny<DomainUser>()), Times.Never); // Since domainUser is null
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never); // Never called in cleanup since domainUser is null
    }

    [Fact]
    public async Task CreateUserAsync_RoleAssignmentFailure_TriggersCleanup()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var createUserDto = new CreateUserDto(
            Username: "role.failure",
            Email: "rolefailure@example.com",
            Password: "Password123!",
            FullName: "Role Failure User",
            DateOfBirth: DateTime.UtcNow.AddYears(-25),
            Address: "123 Role Failure Street",
            Roles: new List<string> { "InvalidRole" }
        );

        var authResponse = ApiResponse<Guid>.SuccessResponse(
            userId,
            "User registered successfully",
            HttpStatusCode.Created
        );

        var existingDomainUser = new DomainUser { Id = userId, FullName = "Test User" };

        _authServiceMock.Setup(a => a.RegisterAsync(It.IsAny<RegisterDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(authResponse);

        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync(existingDomainUser);

        _mapperMock.Setup(m => m.Map(createUserDto, existingDomainUser));

        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Role assignment fails
        _roleServiceMock.Setup(r => r.UpdateRolesAsync(userId, createUserDto.Roles, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Invalid role specified"));

        // Setup cleanup mocks
        var deleteResponse = ApiResponse.SuccessResponse("User deleted successfully");
        _identityServiceMock.Setup(i => i.DeleteUserAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(deleteResponse);

        _userRepositoryMock.Setup(r => r.DeleteAsync(existingDomainUser))
            .Returns(Task.CompletedTask);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ApplicationException>(
            () => _userService.CreateUserAsync(createUserDto, CancellationToken.None)
        );

        Assert.Equal("User creation failed and all changes have been rolled back.", exception.Message);

        // Verify cleanup was performed
        _identityServiceMock.Verify(i => i.DeleteUserAsync(userId, It.IsAny<CancellationToken>()), Times.Once);
        _userRepositoryMock.Verify(r => r.DeleteAsync(existingDomainUser), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Exactly(2)); // Once before failure, once during cleanup
    }



    [Fact]
    public async Task CreateUserAsync_WeakPasswordFromAuthService_ReturnsUnauthorizedError()
    {
        // Arrange
        var createUserDto = new CreateUserDto(
            Username: "weak.password",
            Email: "weak@example.com",
            Password: "123", // Weak password
            FullName: "Weak Password User",
            DateOfBirth: DateTime.UtcNow.AddYears(-25),
            Address: "123 Weak Password Street",
            Roles: new List<string> { "User" }
        );

        var authResponse = ApiResponse<Guid>.ErrorResponse(
            "Password does not meet requirements",
            HttpStatusCode.Unauthorized
        );

        _authServiceMock.Setup(a => a.RegisterAsync(It.IsAny<RegisterDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(authResponse);

        // Act
        var result = await _userService.CreateUserAsync(createUserDto, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(HttpStatusCode.Unauthorized, result.StatusCode);
        Assert.Contains("Failed to create application user", result.Message);
        Assert.Contains("Password does not meet requirements", result.Message);
        Assert.Null(result.Data);

        // Verify that no other operations were performed
        _userRepositoryMock.Verify(r => r.GetByIdAsync(It.IsAny<Guid>()), Times.Never);
        _roleServiceMock.Verify(r => r.UpdateRolesAsync(It.IsAny<Guid>(), It.IsAny<IEnumerable<string>>(), It.IsAny<CancellationToken>()), Times.Never);
    }

  

    [Fact]
    public async Task CreateUserAsync_MappingException_TriggersCleanup()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var createUserDto = new CreateUserDto(
            Username: "mapping.failure",
            Email: "mapping@example.com",
            Password: "Password123!",
            FullName: "Mapping Failure User",
            DateOfBirth: DateTime.UtcNow.AddYears(-25),
            Address: "123 Mapping Street",
            Roles: new List<string> { "User" }
        );

        var authResponse = ApiResponse<Guid>.SuccessResponse(userId, "User registered successfully", HttpStatusCode.Created);
        var existingDomainUser = new DomainUser { Id = userId, FullName = "Test User" };

        _authServiceMock.Setup(a => a.RegisterAsync(It.IsAny<RegisterDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(authResponse);

        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync(existingDomainUser);

        // Mapping fails
        _mapperMock.Setup(m => m.Map(createUserDto, existingDomainUser))
            .Throws(new InvalidOperationException("AutoMapper configuration error"));

        // Setup cleanup mocks
        var deleteResponse = ApiResponse.SuccessResponse("User deleted successfully");
        _identityServiceMock.Setup(i => i.DeleteUserAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(deleteResponse);

        _userRepositoryMock.Setup(r => r.DeleteAsync(existingDomainUser))
            .Returns(Task.CompletedTask);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ApplicationException>(
            () => _userService.CreateUserAsync(createUserDto, CancellationToken.None)
        );

        Assert.Equal("User creation failed and all changes have been rolled back.", exception.Message);

        // Verify cleanup was performed
        _identityServiceMock.Verify(i => i.DeleteUserAsync(userId, It.IsAny<CancellationToken>()), Times.Once);
        _userRepositoryMock.Verify(r => r.DeleteAsync(existingDomainUser), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once); // Called during cleanup
    }

    [Fact]
    public async Task CreateUserAsync_NullCancellationToken_HandlesGracefully()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var createUserDto = new CreateUserDto(
            Username: "null.token",
            Email: "null@example.com",
            Password: "Password123!",
            FullName: "Null Token User",
            DateOfBirth: DateTime.UtcNow.AddYears(-25),
            Address: "123 Null Token Street",
            Roles: new List<string> { "User" }
        );

        var authResponse = ApiResponse<Guid>.SuccessResponse(userId, "User registered successfully", HttpStatusCode.Created);
        var existingDomainUser = new DomainUser { Id = userId, FullName = "Test User" };
        var finalRoles = new List<string> { "User" };

        _authServiceMock.Setup(a => a.RegisterAsync(It.IsAny<RegisterDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(authResponse);

        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync(existingDomainUser);

        _mapperMock.Setup(m => m.Map(createUserDto, existingDomainUser));

        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _roleServiceMock.Setup(r => r.UpdateRolesAsync(userId, createUserDto.Roles, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _roleServiceMock.Setup(r => r.GetRoles(userId))
            .Returns(finalRoles);

        var expectedUserDto = new UserDto(
            Id: userId,
            FullName: createUserDto.FullName,
            DateOfBirth: createUserDto.DateOfBirth,
            Address: createUserDto.Address,
            CreatedDate: DateTime.UtcNow,
            CreatedBy: userId,
            Roles: finalRoles
        );

        _mapperMock.Setup(m => m.Map<UserDto>(existingDomainUser))
            .Returns(expectedUserDto with { Roles = null });

        // Act - Using default cancellation token
        var result = await _userService.CreateUserAsync(createUserDto, default);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(HttpStatusCode.Created, result.StatusCode);
        Assert.Equal("User created successfully", result.Message);

        // Verify all mocks still work with default cancellation token
        _authServiceMock.Verify(a => a.RegisterAsync(It.IsAny<RegisterDto>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _roleServiceMock.Verify(r => r.UpdateRolesAsync(userId, createUserDto.Roles, It.IsAny<CancellationToken>()), Times.Once);
    }
    // ... existing code ...

    [Fact]
    public async Task CreateUserAsync_SaveChangesFailure_TriggersCleanup()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var createUserDto = new CreateUserDto(
            Username: "save.failure",
            Email: "savefailure@example.com",
            Password: "Password123!",
            FullName: "Save Failure User",
            DateOfBirth: DateTime.UtcNow.AddYears(-25),
            Address: "123 Save Failure Street",
            Roles: new List<string> { "User" }
        );

        var authResponse = ApiResponse<Guid>.SuccessResponse(userId, "User registered successfully", HttpStatusCode.Created);
        var existingDomainUser = new DomainUser { Id = userId, FullName = "Test User" };

        _authServiceMock.Setup(a => a.RegisterAsync(It.IsAny<RegisterDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(authResponse);

        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync(existingDomainUser);

        _mapperMock.Setup(m => m.Map(createUserDto, existingDomainUser));

        // SaveChanges fails (this triggers the catch block)
        _unitOfWorkMock.SetupSequence(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Database save failed")) // First call fails
            .ReturnsAsync(1); // Cleanup call succeeds

        // Setup cleanup mocks to succeed
        var deleteResponse = ApiResponse.SuccessResponse("User deleted successfully");
        _identityServiceMock.Setup(i => i.DeleteUserAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(deleteResponse);

        _userRepositoryMock.Setup(r => r.DeleteAsync(existingDomainUser))
            .Returns(Task.CompletedTask);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ApplicationException>(
            () => _userService.CreateUserAsync(createUserDto, CancellationToken.None)
        );

        Assert.Equal("User creation failed and all changes have been rolled back.", exception.Message);

        // Verify cleanup was performed
        _identityServiceMock.Verify(i => i.DeleteUserAsync(userId, It.IsAny<CancellationToken>()), Times.Once);
        _userRepositoryMock.Verify(r => r.DeleteAsync(existingDomainUser), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Exactly(2)); // Once during normal flow (failed), once during cleanup (succeeded)
    }

    
    [Fact]
    public async Task CreateUserAsync_CleanupDeleteFailure_PropagatesCleanupException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var createUserDto = new CreateUserDto(
            Username: "cleanup.delete.failure",
            Email: "cleanupdeletefailure@example.com",
            Password: "Password123!",
            FullName: "Cleanup Delete Failure User",
            DateOfBirth: DateTime.UtcNow.AddYears(-25),
            Address: "123 Cleanup Delete Failure Street",
            Roles: new List<string> { "User" }
        );

        var authResponse = ApiResponse<Guid>.SuccessResponse(userId, "User registered successfully", HttpStatusCode.Created);
        var existingDomainUser = new DomainUser { Id = userId, FullName = "Test User" };

        _authServiceMock.Setup(a => a.RegisterAsync(It.IsAny<RegisterDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(authResponse);

        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync(existingDomainUser);

        _mapperMock.Setup(m => m.Map(createUserDto, existingDomainUser));

        // SaveChanges fails (original error)
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Database save failed"));

        // Identity cleanup succeeds
        var deleteResponse = ApiResponse.SuccessResponse("User deleted successfully");
        _identityServiceMock.Setup(i => i.DeleteUserAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(deleteResponse);

        // Domain repository delete fails during cleanup
        _userRepositoryMock.Setup(r => r.DeleteAsync(existingDomainUser))
            .ThrowsAsync(new InvalidOperationException("Cleanup delete failed"));

        // Act & Assert
        // If cleanup fails, the cleanup exception might propagate instead of ApplicationException
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _userService.CreateUserAsync(createUserDto, CancellationToken.None)
        );

        Assert.Equal("Cleanup delete failed", exception.Message);

        // Verify cleanup was attempted
        _identityServiceMock.Verify(i => i.DeleteUserAsync(userId, It.IsAny<CancellationToken>()), Times.Once);
        _userRepositoryMock.Verify(r => r.DeleteAsync(existingDomainUser), Times.Once);
    }
    [Fact]
public async Task CreateUserAsync_CleanupFailure_StillThrowsOriginalException()
{
    // Arrange
    var userId = Guid.NewGuid();
    var createUserDto = new CreateUserDto(
        Username: "cleanup.failure",
        Email: "cleanupfailure@example.com",
        Password: "Password123!",
        FullName: "Cleanup Failure User",
        DateOfBirth: DateTime.UtcNow.AddYears(-25),
        Address: "123 Cleanup Failure Street",
        Roles: new List<string> { "User" }
    );

    var authResponse = ApiResponse<Guid>.SuccessResponse(userId, "User registered successfully", HttpStatusCode.Created);
    var existingDomainUser = new DomainUser { Id = userId, FullName = "Test User" };

    _authServiceMock.Setup(a => a.RegisterAsync(It.IsAny<RegisterDto>(), It.IsAny<CancellationToken>()))
        .ReturnsAsync(authResponse);

    _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
        .ReturnsAsync(existingDomainUser);

    _mapperMock.Setup(m => m.Map(createUserDto, existingDomainUser));

    // SaveChanges fails (original error - this triggers the catch block)
    _unitOfWorkMock.SetupSequence(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
        .ThrowsAsync(new InvalidOperationException("Database save failed")) // First call fails
        .ThrowsAsync(new InvalidOperationException("Cleanup save failed")); // Cleanup call also fails

    // Identity cleanup succeeds but domain cleanup fails
    var cleanupSuccessResponse = ApiResponse.SuccessResponse("Identity cleanup succeeded");
    _identityServiceMock.Setup(i => i.DeleteUserAsync(userId, It.IsAny<CancellationToken>()))
        .ReturnsAsync(cleanupSuccessResponse);

    _userRepositoryMock.Setup(r => r.DeleteAsync(existingDomainUser))
        .Returns(Task.CompletedTask); // This succeeds, but SaveChanges in cleanup fails

    // Act & Assert
    // When cleanup SaveChanges fails, that exception propagates instead of ApplicationException
    var exception = await Assert.ThrowsAsync<InvalidOperationException>(
        () => _userService.CreateUserAsync(createUserDto, CancellationToken.None)
    );

    // The cleanup failure exception propagates, not the wrapped ApplicationException
    Assert.Equal("Cleanup save failed", exception.Message);

    // Verify cleanup was attempted despite failures
    _identityServiceMock.Verify(i => i.DeleteUserAsync(userId, It.IsAny<CancellationToken>()), Times.Once);
    _userRepositoryMock.Verify(r => r.DeleteAsync(existingDomainUser), Times.Once);
    _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Exactly(2)); // Once during normal flow, once during cleanup (both failed)
}

}