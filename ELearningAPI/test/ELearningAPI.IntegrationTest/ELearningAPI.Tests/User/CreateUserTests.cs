using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using ELearningAPI.Application.DTOs.User;
using ELearningAPI.Application.Response;
using ELearningAPI.IntegrationTest.Fixtures;
using FluentAssertions;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.User;

[Collection("Seeded DB Collection")]
public class CreateUserTests
{
    private readonly HttpClient _client;
    private readonly TestDatabaseFixture _fixture;

    public CreateUserTests(TestDatabaseFixture fixture)
    {
        _fixture = fixture;
        _client = fixture.Client;
    }

    [Fact]
    public async Task CreateUser_AsAdmin_ReturnsCreatedUser()
    {
        // Arrange
        var adminToken = await _fixture.GetAdminAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        var createUserDto = new CreateUserDto(
            Username: $"newuser_{Guid.NewGuid():N}",
            Email: $"newuser_{Guid.NewGuid():N}@test.com",
            Password: "NewUser123!",
            FullName: "New Test User",
            DateOfBirth: DateTime.UtcNow.AddYears(-25),
            Address: "123 New User Street",
            Roles: new List<string> { "User" }
        );

        // Act
        var response = await _client.PostAsJsonAsync("/api/admin/user", createUserDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var result = await response.Content.ReadFromJsonAsync<ApiResponse<UserDto>>();
        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data.FullName.Should().Be(createUserDto.FullName);
        result.Data.Id.Should().NotBe(Guid.Empty);
        result.Data.Roles.Should().Contain("User");

        await _fixture.ResetDatabaseAsync();

    }

    [Fact]
    public async Task CreateUser_WithoutAdminRole_ReturnsForbidden()
    {
        // Arrange - Use Emily (regular user) who doesn't have admin rights
        var userToken = await _fixture.GetAuthTokenAsync("emily.johnson@student.com", "Admin123!");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", userToken);

        var createUserDto = new CreateUserDto(
            Username: $"newuser_{Guid.NewGuid():N}",
            Email: $"newuser_{Guid.NewGuid():N}@test.com",
            Password: "NewUser123!",
            FullName: "New Test User",
            DateOfBirth: DateTime.UtcNow.AddYears(-25),
            Address: "123 New User Street",
            Roles: new List<string> { "User" }
        );

        // Act
        var response = await _client.PostAsJsonAsync("/api/admin/user", createUserDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);

        await _fixture.ResetDatabaseAsync();
    }

    [Fact]
    public async Task CreateUser_WithDuplicateEmail_ReturnsBadRequest()
    {
        // Arrange
        var adminToken = await _fixture.GetAdminAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        // Use Emily's existing email from seed data
        var duplicateEmail = "emily.johnson@student.com";

        var duplicateUserDto = new CreateUserDto(
            Username: $"duplicate_{Guid.NewGuid():N}",
            Email: duplicateEmail,
            Password: "DuplicateUser123!",
            FullName: "Duplicate User",
            DateOfBirth: DateTime.UtcNow.AddYears(-30),
            Address: "456 Duplicate Street",
            Roles: new List<string> { "User" }
        );

        // Act
        var response = await _client.PostAsJsonAsync("/api/admin/user", duplicateUserDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeFalse();
        result.Message.Should().Contain("Failed to create user");

        await _fixture.ResetDatabaseAsync();
    }

    [Fact]
    public async Task CreateUser_WithMultipleRoles_ReturnsUserWithAllRoles()
    {
        // Arrange
        var adminToken = await _fixture.GetAdminAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        var createUserDto = new CreateUserDto(
            Username: $"multiuser_{Guid.NewGuid():N}",
            Email: $"multiuser_{Guid.NewGuid():N}@test.com",
            Password: "MultiUser123!",
            FullName: "Multi Role User",
            DateOfBirth: DateTime.UtcNow.AddYears(-28),
            Address: "789 Multi Role Street",
            Roles: new List<string> { "Admin", "User" }
        );

        // Act
        var response = await _client.PostAsJsonAsync("/api/admin/user", createUserDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var result = await response.Content.ReadFromJsonAsync<ApiResponse<UserDto>>();
        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();
        result.Data.Roles.Should().HaveCount(2);
        result.Data.Roles.Should().Contain("Admin");
        result.Data.Roles.Should().Contain("User");

        await _fixture.ResetDatabaseAsync();
    }

    [Fact]
    public async Task CreateUser_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        _client.DefaultRequestHeaders.Authorization = null;

        var createUserDto = new CreateUserDto(
            Username: $"unauthuser_{Guid.NewGuid():N}",
            Email: $"unauthuser_{Guid.NewGuid():N}@test.com",
            Password: "UnauthUser123!",
            FullName: "Unauth User",
            DateOfBirth: DateTime.UtcNow.AddYears(-25),
            Address: "123 Unauth Street",
            Roles: new List<string> { "User" }
        );

        // Act
        var response = await _client.PostAsJsonAsync("/api/admin/user", createUserDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        await _fixture.ResetDatabaseAsync();
    }

    [Fact]
    public async Task CreateUser_WithNullRoles_ReturnsBadRequest()
    {
        // Arrange
        var adminToken = await _fixture.GetAdminAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        var createUserDto = new CreateUserDto(
            Username: $"nullroles_{Guid.NewGuid():N}",
            Email: $"nullroles_{Guid.NewGuid():N}@test.com",
            Password: "NullRoles123!",
            FullName: "Null Roles User",
            DateOfBirth: DateTime.UtcNow.AddYears(-27),
            Address: "999 Null Roles Street",
            Roles: null
        );

        // Act
        var response = await _client.PostAsJsonAsync("/api/admin/user", createUserDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeFalse();

        await _fixture.ResetDatabaseAsync();
    }

    [Fact]
    public async Task CreateUser_MissingUsername_ReturnsBadRequest()
    {
        // Arrange
        await _fixture.ResetDatabaseAsync();

        var adminToken = await _fixture.GetAdminAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        var createUserDto = new CreateUserDto(
            Username: null, // Missing username
            Email: "test@example.com",
            Password: "Test123!",
            FullName: "Test User",
            DateOfBirth: DateTime.UtcNow.AddYears(-25),
            Address: "123 Test Street",
            Roles: new List<string> { "User" }
        );

        // Act
        var response = await _client.PostAsJsonAsync("/api/admin/user", createUserDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeFalse();

        result.Message.Should().Contain("One or more validation errors occurred.");

        await _fixture.ResetDatabaseAsync();

    }

    [Fact]
    public async Task CreateUser_EmptyUsername_ReturnsBadRequest()
    {
        // Arrange
        await _fixture.ResetDatabaseAsync();

        var adminToken = await _fixture.GetAdminAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        var createUserDto = new CreateUserDto(
            Username: "", // Empty username
            Email: "test@example.com",
            Password: "Test123!",
            FullName: "Test User",
            DateOfBirth: DateTime.UtcNow.AddYears(-25),
            Address: "123 Test Street",
            Roles: new List<string> { "User" }
        );

        // Act
        var response = await _client.PostAsJsonAsync("/api/admin/user", createUserDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        await _fixture.ResetDatabaseAsync();

    }


    [Fact]
    public async Task CreateUser_WeakPassword_ReturnsBadRequest()
    {
        // Arrange
        await _fixture.ResetDatabaseAsync();

        var adminToken = await _fixture.GetAdminAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        var createUserDto = new CreateUserDto(
            Username: "testuser",
            Email: "test@example.com",
            Password: "123", // Weak password
            FullName: "Test User",
            DateOfBirth: DateTime.UtcNow.AddYears(-25),
            Address: "123 Test Street",
            Roles: new List<string> { "User" }
        );

        // Act
        var response = await _client.PostAsJsonAsync("/api/admin/user", createUserDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        await _fixture.ResetDatabaseAsync();

    }


    [Fact]
public async Task CreateUser_InvalidRoles_ReturnsBadRequest()
{
    // Arrange
    await _fixture.ResetDatabaseAsync();
    
    var adminToken = await _fixture.GetAdminAuthTokenAsync();
    _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

    var createUserDto = new CreateUserDto(
        Username: "testuser",
        Email: "test@example.com",
        Password: "Test123!",
        FullName: "Test User",
        DateOfBirth: DateTime.UtcNow.AddYears(-25),
        Address: "123 Test Street",
        Roles: new List<string> { "InvalidRole" } // Invalid role
    );

    // Act
    var response = await _client.PostAsJsonAsync("/api/admin/user", createUserDto);

    // Assert
    response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        await _fixture.ResetDatabaseAsync();

    }
}