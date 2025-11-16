using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using ELearningAPI.Application.DTOs.User;
using ELearningAPI.Application.Response;
using ELearningAPI.IntegrationTest.Fixtures;
using FluentAssertions;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.User;

[Collection("Seeded DB Collection")]
public class GetUserByIdTests
{
    private readonly HttpClient _client;
    private readonly TestDatabaseFixture _fixture;

    public GetUserByIdTests(TestDatabaseFixture fixture)
    {
        _fixture = fixture;
        _client = fixture.Client;
    }

    [Fact]
    public async Task GetUserById_AsAdmin_ReturnsSeededUser()
    {
        // Arrange
        var adminToken = await _fixture.GetAdminAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        // Get Emily's user ID from seeded users
        var getAllResponse = await _client.GetAsync("/api/admin/user");
        var getAllResult = await getAllResponse.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<UserDto>>>();
        var emilyUser = getAllResult!.Data.FirstOrDefault(u => u.FullName == "Emily Johnson");
        emilyUser.Should().NotBeNull("Emily Johnson should exist in seed data");

        // Act
        var response = await _client.GetAsync($"/api/admin/user/{emilyUser.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<ApiResponse<UserDto>>();
        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data.Id.Should().Be(emilyUser.Id);
        result.Data.FullName.Should().Be("Emily Johnson");
        result.Data.Address.Should().Be("Student house");
        result.Data.Roles.Should().Contain("User");

    }

    [Fact]
    public async Task GetUserById_AsAdmin_GetAdminUser_ReturnsAdminUser()
    {
        // Arrange
        var adminToken = await _fixture.GetAdminAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        // Get Admin user ID from seeded users
        var getAllResponse = await _client.GetAsync("/api/admin/user");
        var getAllResult = await getAllResponse.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<UserDto>>>();
        var adminUser = getAllResult!.Data.FirstOrDefault(u => u.FullName == "Donald J Admin");
        adminUser.Should().NotBeNull("Donald J Admin should exist in seed data");

        // Act
        var response = await _client.GetAsync($"/api/admin/user/{adminUser.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<ApiResponse<UserDto>>();
        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data.Id.Should().Be(adminUser.Id);
        result.Data.FullName.Should().Be("Donald J Admin");
        result.Data.Roles.Should().Contain("Admin");
    }

    [Fact]
    public async Task GetUserById_NonExistentUser_ReturnsNotFound()
    {
        // Arrange
        var adminToken = await _fixture.GetAdminAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        var nonExistentUserId = Guid.NewGuid();

        // Act
        var response = await _client.GetAsync($"/api/admin/user/{nonExistentUserId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetUserById_WithoutAdminRole_ReturnsForbidden()
    {
        // Arrange - Use Emily (regular user)
        var userToken = await _fixture.GetAuthTokenAsync("emily.johnson@student.com", "Admin123!");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", userToken);

        var randomUserId = Guid.NewGuid();

        // Act
        var response = await _client.GetAsync($"/api/admin/user/{randomUserId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task GetUserById_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        _client.DefaultRequestHeaders.Authorization = null;

        var randomUserId = Guid.NewGuid();

        // Act
        var response = await _client.GetAsync($"/api/admin/user/{randomUserId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
public async Task GetUserById_InvalidGuidFormat_ReturnsNotFound()
{
    // Arrange
    var adminToken = await _fixture.GetAdminAuthTokenAsync();
    _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

    // Act
    var response = await _client.GetAsync("/api/admin/user/invalid-guid-format");

    // Assert
    response.StatusCode.Should().Be(HttpStatusCode.NotFound);
}

[Fact]
public async Task GetUserById_EmptyGuid_ReturnsNotFound()
{
    // Arrange
    var adminToken = await _fixture.GetAdminAuthTokenAsync();
    _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

    // Act
    var response = await _client.GetAsync($"/api/admin/user/{Guid.Empty}");

    // Assert
    response.StatusCode.Should().Be(HttpStatusCode.NotFound);
}
}