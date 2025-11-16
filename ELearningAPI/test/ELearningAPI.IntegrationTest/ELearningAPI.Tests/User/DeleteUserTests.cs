using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using ELearningAPI.Application.DTOs.User;
using ELearningAPI.Application.Response;
using ELearningAPI.IntegrationTest.Fixtures;
using FluentAssertions;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.User;

[Collection("Seeded DB Collection")]
public class DeleteUserTests
{
    private readonly HttpClient _client;
    private readonly TestDatabaseFixture _fixture;

    public DeleteUserTests(TestDatabaseFixture fixture)
    {
        _fixture = fixture;
        _client = fixture.Client;
    }

    [Fact]
    public async Task DeleteUser_AsAdmin_DeleteCreatedUser_ReturnsSuccess()
    {
        // Arrange
        var adminToken = await _fixture.GetAdminAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        // Create a user first (for deletion)
        var createUserDto = new CreateUserDto(
            Username: $"deleteuser_{Guid.NewGuid():N}",
            Email: $"deleteuser_{Guid.NewGuid():N}@test.com",
            Password: "DeleteUser123!",
            FullName: "Delete Test User",
            DateOfBirth: DateTime.UtcNow.AddYears(-25),
            Address: "123 Delete Street",
            Roles: new List<string> { "User" }
        );

        var createResponse = await _client.PostAsJsonAsync("/api/admin/user", createUserDto);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var createResult = await createResponse.Content.ReadFromJsonAsync<ApiResponse<UserDto>>();
        createResult.Should().NotBeNull();
        createResult!.IsSuccess.Should().BeTrue();

        var userId = createResult.Data.Id;

        // Act
        var response = await _client.DeleteAsync($"/api/admin/user/{userId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();
        result.Message.Should().Be("User deleted successfully");

        // Verify user is deleted by trying to get it
        var getResponse = await _client.GetAsync($"/api/admin/user/{userId}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);

        await _fixture.ResetDatabaseAsync();

    }

    [Fact]
    public async Task DeleteUser_NonExistentUser_ReturnsNotFound()
    {
        // Arrange
        var adminToken = await _fixture.GetAdminAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        var nonExistentUserId = Guid.NewGuid();

        // Act
        var response = await _client.DeleteAsync($"/api/admin/user/{nonExistentUserId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        await _fixture.ResetDatabaseAsync();
    }


    [Fact]
    public async Task DeleteUser_InvalidGuidFormat_ReturnsNotFound()
    {
        // Arrange
        var adminToken = await _fixture.GetAdminAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        // Act
        var response = await _client.DeleteAsync("/api/admin/user/invalid-guid-format");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DeleteUser_EmptyGuid_ReturnsNotFound()
    {
        // Arrange
        var adminToken = await _fixture.GetAdminAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        // Act
        var response = await _client.DeleteAsync($"/api/admin/user/{Guid.Empty}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
    [Fact]
    public async Task DeleteUser_WithoutAdminRole_ReturnsForbidden()
    {
        // Arrange - Use Emily (regular user)
        var userToken = await _fixture.GetAuthTokenAsync("emily.johnson@student.com", "Admin123!");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", userToken);

        // Get David's user ID (but Emily shouldn't be able to delete him)
        var adminToken = await _fixture.GetAdminAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        var getAllResponse = await _client.GetAsync("/api/admin/user");
        var getAllResult = await getAllResponse.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<UserDto>>>();
        var davidUser = getAllResult!.Data.FirstOrDefault(u => u.FullName.Contains("David"));

        // Switch back to Emily's token
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", userToken);

        // Act
        var response = await _client.DeleteAsync($"/api/admin/user/{davidUser.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);

        await _fixture.ResetDatabaseAsync();

    }

    [Fact]
    public async Task DeleteUser_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        _client.DefaultRequestHeaders.Authorization = null;

        var randomUserId = Guid.NewGuid();

        // Act
        var response = await _client.DeleteAsync($"/api/admin/user/{randomUserId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        await _fixture.ResetDatabaseAsync();

    }


}