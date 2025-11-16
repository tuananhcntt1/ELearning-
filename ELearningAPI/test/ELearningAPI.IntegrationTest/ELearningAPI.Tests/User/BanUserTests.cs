using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using ELearningAPI.Application.DTOs.User;
using ELearningAPI.Application.Response;
using ELearningAPI.IntegrationTest.Fixtures;
using FluentAssertions;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.User;

[Collection("Seeded DB Collection")]
public class BanUserTests 
{
    private readonly HttpClient _client;
    private readonly TestDatabaseFixture _fixture;

    public BanUserTests(TestDatabaseFixture fixture)
    {
        _fixture = fixture;
        _client = fixture.Client;
    }

    [Fact]
    public async Task BanUser_AsAdmin_ReturnsSuccess()
    {
        // Arrange
        var adminToken = await _fixture.GetAdminAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        // Create a user first
        var createUserDto = new CreateUserDto(
            Username: $"banuser_{Guid.NewGuid():N}",
            Email: $"banuser_{Guid.NewGuid():N}@test.com",
            Password: "BanUser123!",
            FullName: "Ban Test User",
            DateOfBirth: DateTime.UtcNow.AddYears(-25),
            Address: "123 Ban Street",
            Roles: new List<string> { "User" }
        );

        var createResponse = await _client.PostAsJsonAsync("/api/admin/user", createUserDto);
        var createResult = await createResponse.Content.ReadFromJsonAsync<ApiResponse<UserDto>>();
        var userId = createResult!.Data.Id;

        var banUserDto = new BanUserDto(userId, true);

        // Act
        var response = await _client.PostAsJsonAsync("/api/admin/user/ban", banUserDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();
        result.Message.Should().Be("User banned.");

        await _fixture.ResetDatabaseAsync();
    }

    [Fact]
    public async Task UnbanUser_AsAdmin_ReturnsSuccess()
    {
        // Arrange
        var adminToken = await _fixture.GetAdminAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        // Create a user first
        var createUserDto = new CreateUserDto(
            Username: $"unbanuser_{Guid.NewGuid():N}",
            Email: $"unbanuser_{Guid.NewGuid():N}@test.com",
            Password: "UnbanUser123!",
            FullName: "Unban Test User",
            DateOfBirth: DateTime.UtcNow.AddYears(-25),
            Address: "123 Unban Street",
            Roles: new List<string> { "User" }
        );

        var createResponse = await _client.PostAsJsonAsync("/api/admin/user", createUserDto);
        var createResult = await createResponse.Content.ReadFromJsonAsync<ApiResponse<UserDto>>();
        var userId = createResult!.Data.Id;

        // First ban the user
        var banUserDto = new BanUserDto(userId, true);
        await _client.PostAsJsonAsync("/api/admin/user/ban", banUserDto);

        // Then unban the user
        var unbanUserDto = new BanUserDto(userId, false);

        // Act
        var response = await _client.PostAsJsonAsync("/api/admin/user/ban", unbanUserDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();
        result.Message.Should().Be("User unbanned.");

        await _fixture.ResetDatabaseAsync();
    }

    [Fact]
    public async Task BanUser_NonExistentUser_ReturnsError()
    {
        // Arrange
        var adminToken = await _fixture.GetAdminAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        var nonExistentUserId = Guid.NewGuid();
        var banUserDto = new BanUserDto(nonExistentUserId, true);

        // Act
        var response = await _client.PostAsJsonAsync("/api/admin/user/ban", banUserDto);

        // Assert
        // The response might be 500 (Internal Server Error) or 400 (Bad Request) depending on implementation
        response.StatusCode.Should().BeOneOf(HttpStatusCode.InternalServerError, HttpStatusCode.BadRequest, HttpStatusCode.NotFound);

        await _fixture.ResetDatabaseAsync();
    }

    [Fact]
    public async Task BanUser_WithoutAdminRole_ReturnsForbidden()
    {
        // Arrange
        var userToken = await _fixture.GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", userToken);

        var randomUserId = Guid.NewGuid();
        var banUserDto = new BanUserDto(randomUserId, true);

        // Act
        var response = await _client.PostAsJsonAsync("/api/admin/user/ban", banUserDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);

        await _fixture.ResetDatabaseAsync();
    }

    [Fact]
    public async Task BanUser_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        _client.DefaultRequestHeaders.Authorization = null;

        var randomUserId = Guid.NewGuid();
        var banUserDto = new BanUserDto(randomUserId, true);

        // Act
        var response = await _client.PostAsJsonAsync("/api/admin/user/ban", banUserDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        await _fixture.ResetDatabaseAsync();
    }

 
}