using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using ELearningAPI.Application.DTOs.User;
using ELearningAPI.Application.Response;
using ELearningAPI.IntegrationTest.Fixtures;
using FluentAssertions;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.User;

[Collection("Seeded DB Collection")]
public class GetMyProfileTests 
{
    private readonly HttpClient _client;
    private readonly TestDatabaseFixture _fixture;

    public GetMyProfileTests(TestDatabaseFixture fixture)
    {
        _fixture = fixture;
        _client = fixture.Client;
    }

    [Fact]
    public async Task GetMyProfile_AsEmilyUser_ReturnsOwnProfile()
    {
        // Arrange - Use Emily (regular user)
        var authResult = await _fixture.GetAuthResponseAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authResult.AccessToken);

        // Act
        var response = await _client.GetAsync("/api/user/me");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<ApiResponse<UserDto>>();
        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data.FullName.Should().Be("Emily Johnson");
        result.Data.Address.Should().Be("Student house");
        result.Data.Roles.Should().Contain("User");
    }

    [Fact]
    public async Task GetMyProfile_AsAdmin_ReturnsAdminProfile()
    {
        // Arrange - Use Admin user
        var adminToken = await _fixture.GetAdminAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        // Act
        var response = await _client.GetAsync("/api/user/me");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<ApiResponse<UserDto>>();
        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data.FullName.Should().Be("Donald J Admin");
        result.Data.Address.Should().Be("Admin house");
        result.Data.Roles.Should().Contain("Admin");
    }

    [Fact]
    public async Task GetMyProfile_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        _client.DefaultRequestHeaders.Authorization = null;

        // Act
        var response = await _client.GetAsync("/api/user/me");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}