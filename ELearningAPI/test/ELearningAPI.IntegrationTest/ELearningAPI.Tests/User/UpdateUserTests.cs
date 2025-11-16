using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using ELearningAPI.Application.DTOs.User;
using ELearningAPI.Application.Response;
using ELearningAPI.IntegrationTest.Fixtures;
using FluentAssertions;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.User;

[Collection("Seeded DB Collection")]
public class UpdateUserTests
{
    private readonly HttpClient _client;
    private readonly TestDatabaseFixture _fixture;

    public UpdateUserTests(TestDatabaseFixture fixture)
    {
        _fixture = fixture;
        _client = fixture.Client;
    }

    [Fact]
    public async Task UpdateUser_AsAdmin_UpdateEmilyUser_ReturnsSuccess()
    {
        // Arrange
        var adminToken = await _fixture.GetAdminAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        // Get emily.johnson user to update (from seed data)
        var getResponse = await _client.GetAsync("/api/admin/user");
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var getUsersResult = await getResponse.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<UserDto>>>();
        getUsersResult.Should().NotBeNull();
        getUsersResult!.IsSuccess.Should().BeTrue();

        var emilyUser = getUsersResult.Data.FirstOrDefault(u => u.FullName == "Emily Johnson");
        emilyUser.Should().NotBeNull("Emily Johnson should exist in seed data");

        // Update Emily's information
        var updateUserDto = new UpdateUserForAdminDto(
            FullName: "Emily Johnson Updated",
            DateOfBirth: DateTime.UtcNow.AddYears(-30),
            Address: "Updated Student Address",
            Roles: new List<string> { "Admin", "User" }
        );

        // Act
        var response = await _client.PutAsJsonAsync($"/api/admin/user/{emilyUser.Id}", updateUserDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<ApiResponse<UserDto>>();
        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data.Id.Should().Be(emilyUser.Id);
        result.Data.FullName.Should().Be("Emily Johnson Updated");
        result.Data.Address.Should().Be("Updated Student Address");
        result.Data.Roles.Should().Contain("Admin");
        result.Data.Roles.Should().Contain("User");

        await _fixture.ResetDatabaseAsync();

    }

    [Fact]
    public async Task UpdateUser_AsAdmin_WithNullRoles_ReturnsSuccess()
    {
        // Arrange
        var adminToken = await _fixture.GetAdminAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        // Get John instructor user
        var getResponse = await _client.GetAsync("/api/admin/user");
        var getUsersResult = await getResponse.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<UserDto>>>();
        var johnUser = getUsersResult!.Data.FirstOrDefault(u => u.FullName == "John Weasley");
        johnUser.Should().NotBeNull("John Weasley should exist in seed data");

        // Update with null roles
        var updateUserDto = new UpdateUserForAdminDto(
            FullName: "John Weasley No Roles",
            DateOfBirth: DateTime.UtcNow.AddYears(-40),
            Address: "No Roles Address",
            Roles: null
        );

        // Act
        var response = await _client.PutAsJsonAsync($"/api/admin/user/{johnUser.Id}", updateUserDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<ApiResponse<UserDto>>();
        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();

        await _fixture.ResetDatabaseAsync();

    }

    [Fact]
    public async Task UpdateUser_NonExistentUser_ReturnsNotFound()
    {
        // Arrange
        var adminToken = await _fixture.GetAdminAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        var nonExistentUserId = Guid.NewGuid();
        var updateUserDto = new UpdateUserForAdminDto(
            FullName: "Non Existent User",
            DateOfBirth: DateTime.UtcNow.AddYears(-30),
            Address: "Non Existent Address",
            Roles: new List<string> { "User" }
        );

        // Act
        var response = await _client.PutAsJsonAsync($"/api/admin/user/{nonExistentUserId}", updateUserDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        await _fixture.ResetDatabaseAsync();

    }


    [Fact]
    public async Task UpdateUser_InvalidGuidFormat_ReturnsNotFound()
    {
        // Arrange
        var adminToken = await _fixture.GetAdminAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        var updateUserDto = new UpdateUserForAdminDto(
            FullName: "Updated Name",
            DateOfBirth: DateTime.UtcNow.AddYears(-25),
            Address: "123 Updated Street",
            Roles: new List<string> { "User" }
        );

        // Act
        var response = await _client.PutAsJsonAsync("/api/admin/user/invalid-guid", updateUserDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateUser_EmptyGuid_ReturnsNotFound()
    {
        // Arrange
        var adminToken = await _fixture.GetAdminAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        var updateUserDto = new UpdateUserForAdminDto(
            FullName: "Updated Name",
            DateOfBirth: DateTime.UtcNow.AddYears(-25),
            Address: "123 Updated Street",
            Roles: new List<string> { "User" }
        );

        // Act
        var response = await _client.PutAsJsonAsync($"/api/admin/user/{Guid.Empty}", updateUserDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateUser_WithoutAdminRole_ReturnsForbidden()
    {
        // Arrange - Use Emily (regular user) trying to update David
        var userToken = await _fixture.GetAuthTokenAsync("emily.johnson@student.com", "Admin123!");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", userToken);

        // Get David's user ID from seed data
        var adminToken = await _fixture.GetAdminAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        var getResponse = await _client.GetAsync("/api/admin/user");
        var getUsersResult = await getResponse.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<UserDto>>>();
        var davidUser = getUsersResult!.Data.FirstOrDefault(u => u.FullName.Contains("David"));

        // Switch back to regular user token
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", userToken);

        var updateUserDto = new UpdateUserForAdminDto(
            FullName: "Unauthorized Update",
            DateOfBirth: DateTime.UtcNow.AddYears(-25),
            Address: "Unauthorized Address",
            Roles: new List<string> { "User" }
        );

        // Act
        var response = await _client.PutAsJsonAsync($"/api/admin/user/{davidUser.Id}", updateUserDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);

        await _fixture.ResetDatabaseAsync();

    }

    [Fact]
    public async Task UpdateUser_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        _client.DefaultRequestHeaders.Authorization = null;

        var randomUserId = Guid.NewGuid();
        var updateUserDto = new UpdateUserForAdminDto(
            FullName: "Unauthorized Update",
            DateOfBirth: DateTime.UtcNow.AddYears(-25),
            Address: "Unauthorized Address",
            Roles: new List<string> { "User" }
        );

        // Act
        var response = await _client.PutAsJsonAsync($"/api/admin/user/{randomUserId}", updateUserDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        await _fixture.ResetDatabaseAsync();

    }

    [Fact]
    public async Task UpdateUser_AsAdmin_UpdateRolesOnly_ReturnsSuccess()
    {
        // Arrange
        var adminToken = await _fixture.GetAdminAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        // Get Emily user for role change test
        var getResponse = await _client.GetAsync("/api/admin/user");
        var getUsersResult = await getResponse.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<UserDto>>>();
        var emilyUser = getUsersResult!.Data.FirstOrDefault(u => u.FullName.Contains("Emily"));

        // Update only roles, keep other data same
        var updateUserDto = new UpdateUserForAdminDto(
            FullName: emilyUser.FullName, // Keep same
            DateOfBirth: emilyUser.DateOfBirth, // Keep same
            Address: emilyUser.Address, // Keep same
            Roles: new List<string> { "Admin", "User" } // Change roles
        );

        // Act
        var response = await _client.PutAsJsonAsync($"/api/admin/user/{emilyUser.Id}", updateUserDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<ApiResponse<UserDto>>();
        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();
        result.Data.Roles.Should().HaveCount(2);
        result.Data.Roles.Should().Contain("Admin");
        result.Data.Roles.Should().Contain("User");

        await _fixture.ResetDatabaseAsync();

    }

    [Fact]
    public async Task UpdateUser_InvalidRoles_ReturnsBadRequest()
    {
        // Arrange
        var adminToken = await _fixture.GetAdminAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        // Get a user to update
        var getResponse = await _client.GetAsync("/api/admin/user");
        var getUsersResult = await getResponse.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<UserDto>>>();
        var emilyUser = getUsersResult!.Data.FirstOrDefault(u => u.FullName == "Emily Johnson");

        var updateUserDto = new UpdateUserForAdminDto(
            FullName: "Updated Name",
            DateOfBirth: DateTime.UtcNow.AddYears(-25),
            Address: "123 Updated Street",
            Roles: new List<string> { "InvalidRole", "AnotherInvalidRole" } // Invalid roles
        );

        // Act
        var response = await _client.PutAsJsonAsync($"/api/admin/user/{emilyUser.Id}", updateUserDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

}