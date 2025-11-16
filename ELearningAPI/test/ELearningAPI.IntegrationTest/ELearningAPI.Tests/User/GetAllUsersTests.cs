using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using ELearningAPI.Application.DTOs.User;
using ELearningAPI.Application.Response;
using ELearningAPI.IntegrationTest.Fixtures;
using FluentAssertions;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.User;

[Collection("Seeded DB Collection")]
public class GetAllUsersTests
{
    private readonly HttpClient _client;
    private readonly TestDatabaseFixture _fixture;

    public GetAllUsersTests(TestDatabaseFixture fixture)
    {
        _fixture = fixture;
        _client = fixture.Client;
    }

    [Fact]
    public async Task GetAllUsers_AsAdmin_ReturnsSeededUsers()
    {
        // Arrange
        var adminToken = await _fixture.GetAdminAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        // Act
        var response = await _client.GetAsync("/api/admin/user");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<UserDto>>>();
        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data.Should().NotBeEmpty();

        // Verify seeded users exist
        var users = result.Data.ToList();
        users.Should().Contain(u => u.FullName == "Donald J Admin");
        users.Should().Contain(u => u.FullName == "Emily Johnson");
        users.Should().Contain(u => u.FullName == "David Rodriguez");
        users.Should().Contain(u => u.FullName == "John Weasley");
        users.Should().Contain(u => u.FullName == "Harry Jane");

        // Verify roles are populated
        users.All(u => u.Roles != null).Should().BeTrue();

    }

    [Fact]
    public async Task GetAllUsers_WithoutAdminRole_ReturnsForbidden()
    {
        // Arrange - Use Emily (regular user)
        var userToken = await _fixture.GetAuthTokenAsync("emily.johnson@student.com", "Admin123!");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", userToken);

        // Act
        var response = await _client.GetAsync("/api/admin/user");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);

    }

    [Fact]
    public async Task GetAllUsers_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        _client.DefaultRequestHeaders.Authorization = null;

        // Act
        var response = await _client.GetAsync("/api/admin/user");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetAllUsers_AfterDeletingUser_ExcludesDeletedUser()
    {
        // Arrange
        var adminToken = await _fixture.GetAdminAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        // Create a user to delete
        var createUserDto = new CreateUserDto(
            Username: "usertodelete",
            Email: "usertodelete@example.com",
            Password: "Test123!",
            FullName: "User To Delete",
            DateOfBirth: DateTime.UtcNow.AddYears(-25),
            Address: "123 Delete Street",
            Roles: new List<string> { "User" }
        );

        var createResponse = await _client.PostAsJsonAsync("/api/admin/user", createUserDto);
        var createResult = await createResponse.Content.ReadFromJsonAsync<ApiResponse<UserDto>>();
        var userId = createResult!.Data.Id;

        // Delete the user
        await _client.DeleteAsync($"/api/admin/user/{userId}");

        // Act
        var response = await _client.GetAsync("/api/admin/user");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<UserDto>>>();
        result!.Data.Should().NotContain(u => u.Id == userId);

        await _fixture.ResetDatabaseAsync(); // Clean up after test
    }
}