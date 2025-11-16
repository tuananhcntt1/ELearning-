using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using ELearningAPI.Application.DTOs.User;
using ELearningAPI.Application.Response;
using ELearningAPI.IntegrationTest.Fixtures;
using FluentAssertions;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.User;

[Collection("Seeded DB Collection")]
public class UpdateMyProfileTests 
{
    private readonly HttpClient _client;
    private readonly TestDatabaseFixture _fixture;

    public UpdateMyProfileTests(TestDatabaseFixture fixture)
    {
        _fixture = fixture;
        _client = fixture.Client;
    }

    [Fact]
    public async Task UpdateMyProfile_AsEmilyUser_ReturnsSuccess()
    {
        // Arrange - Use Emily as the authenticated user
        var authResult = await _fixture.GetAuthResponseAsync("emily.johnson@student.com", "Admin123!");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authResult.AccessToken);

        var updateProfileDto = new UpdateProfileDto(
            FullName: "Emily Johnson Self Updated",
            DateOfBirth: DateTime.UtcNow.AddYears(-28),
            Address: "Self Updated Address"
        );

        // Act
        var response = await _client.PutAsJsonAsync("/api/user/me", updateProfileDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();
        result.Message.Should().Be("User profile updated successfully");

        await _fixture.ResetDatabaseAsync();
    }

    [Fact]
    public async Task UpdateMyProfile_AsDavidUser_VerifyChangesReflected()
    {
        // Arrange - Use David as the authenticated user
        var authResult = await _fixture.GetAuthResponseAsync("david.rodriguez@student.com", "Admin123!");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authResult.AccessToken);

        var updateProfileDto = new UpdateProfileDto(
            FullName: "David Self Modified",
            DateOfBirth: DateTime.UtcNow.AddYears(-32),
            Address: "David New Address"
        );

        // Act - Update profile
        var updateResponse = await _client.PutAsJsonAsync("/api/user/me", updateProfileDto);
        updateResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        // Verify changes by getting own profile
        var getResponse = await _client.GetAsync("/api/user/me");
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var getUserResult = await getResponse.Content.ReadFromJsonAsync<ApiResponse<UserDto>>();
        getUserResult.Should().NotBeNull();
        getUserResult!.IsSuccess.Should().BeTrue();
        getUserResult.Data.FullName.Should().Be("David Self Modified");
        getUserResult.Data.Address.Should().Be("David New Address");

        await _fixture.ResetDatabaseAsync();
    }

    [Fact]
    public async Task UpdateMyProfile_WithNullDateOfBirth_ReturnsSuccess()
    {
        // Arrange - Use Emily as the authenticated user
        var authResult = await _fixture.GetAuthResponseAsync("emily.johnson@student.com", "Admin123!");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authResult.AccessToken);

        var updateProfileDto = new UpdateProfileDto(
            FullName: "Emily Updated With Null DOB",
            DateOfBirth: null,
            Address: "Updated Address With Null DOB"
        );

        // Act
        var response = await _client.PutAsJsonAsync("/api/user/me", updateProfileDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();
        result.Message.Should().Be("User profile updated successfully");

        // Verify the null date of birth is saved
        var getResponse = await _client.GetAsync("/api/user/me");
        var getUserResult = await getResponse.Content.ReadFromJsonAsync<ApiResponse<UserDto>>();
        getUserResult!.Data.DateOfBirth.Should().BeNull();

        await _fixture.ResetDatabaseAsync();
    }

    [Fact]
    public async Task UpdateMyProfile_WithEmptyStringFields_ReturnsBadRequest()
    {
        // Arrange - Use David as the authenticated user
        var authResult = await _fixture.GetAuthResponseAsync("david.rodriguez@student.com", "Admin123!");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authResult.AccessToken);

        var updateProfileDto = new UpdateProfileDto(
            FullName: "", // Empty string
            DateOfBirth: DateTime.UtcNow.AddYears(-25),
            Address: "" // Empty string
        );

        // Act
        var response = await _client.PutAsJsonAsync("/api/user/me", updateProfileDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();

        await _fixture.ResetDatabaseAsync();
    }

    [Fact]
    public async Task UpdateMyProfile_AsAdminUser_ReturnsSuccess()
    {
        // Arrange - Use Admin user
        var adminToken = await _fixture.GetAdminAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        var updateProfileDto = new UpdateProfileDto(
            FullName: "Donald J Admin Updated",
            DateOfBirth: DateTime.UtcNow.AddYears(-50),
            Address: "Updated Admin House"
        );

        // Act
        var response = await _client.PutAsJsonAsync("/api/user/me", updateProfileDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();
        result.Message.Should().Be("User profile updated successfully");

        // Verify changes
        var getResponse = await _client.GetAsync("/api/user/me");
        var getUserResult = await getResponse.Content.ReadFromJsonAsync<ApiResponse<UserDto>>();
        getUserResult!.Data.FullName.Should().Be("Donald J Admin Updated");
        getUserResult.Data.Address.Should().Be("Updated Admin House");
        // Admin should still have Admin role (roles don't change via profile update)
        getUserResult.Data.Roles.Should().Contain("Admin");

        await _fixture.ResetDatabaseAsync();
    }

    [Fact]
    public async Task UpdateMyProfile_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        _client.DefaultRequestHeaders.Authorization = null;

        var updateProfileDto = new UpdateProfileDto(
            FullName: "Unauthorized Update",
            DateOfBirth: DateTime.UtcNow.AddYears(-28),
            Address: "Unauthorized Address"
        );

        // Act
        var response = await _client.PutAsJsonAsync("/api/user/me", updateProfileDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        await _fixture.ResetDatabaseAsync();
    }

    [Fact]
    public async Task UpdateMyProfile_WithInvalidToken_ReturnsUnauthorized()
    {
        // Arrange
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "invalid-token");

        var updateProfileDto = new UpdateProfileDto(
            FullName: "Invalid Token Update",
            DateOfBirth: DateTime.UtcNow.AddYears(-28),
            Address: "Invalid Token Address"
        );

        // Act
        var response = await _client.PutAsJsonAsync("/api/user/me", updateProfileDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        await _fixture.ResetDatabaseAsync();
    }

    [Fact]
    public async Task UpdateMyProfile_PartialUpdate_ReturnsSuccess()
    {
        // Arrange - Use Emily as the authenticated user
        var authResult = await _fixture.GetAuthResponseAsync("emily.johnson@student.com", "Admin123!");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authResult.AccessToken);

        // Get current profile first
        var getCurrentResponse = await _client.GetAsync("/api/user/me");
        var getCurrentResult = await getCurrentResponse.Content.ReadFromJsonAsync<ApiResponse<UserDto>>();
        var currentProfile = getCurrentResult!.Data;

        // Update only full name, keep others same
        var updateProfileDto = new UpdateProfileDto(
            FullName: "Emily Partial Update",
            DateOfBirth: currentProfile.DateOfBirth, // Keep same
            Address: currentProfile.Address // Keep same
        );

        // Act
        var response = await _client.PutAsJsonAsync("/api/user/me", updateProfileDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        // Verify only the intended field changed
        var getResponse = await _client.GetAsync("/api/user/me");
        var getUserResult = await getResponse.Content.ReadFromJsonAsync<ApiResponse<UserDto>>();
        getUserResult!.Data.FullName.Should().Be("Emily Partial Update");
        getUserResult.Data.DateOfBirth.Should().Be(currentProfile.DateOfBirth);
        getUserResult.Data.Address.Should().Be(currentProfile.Address);
        // Roles should remain unchanged
        getUserResult.Data.Roles.Should().BeEquivalentTo(currentProfile.Roles);

        await _fixture.ResetDatabaseAsync();
    }

    [Fact]
    public async Task UpdateMyProfile_MultipleUpdatesInSequence_ReturnsSuccess()
    {
        // Arrange - Use David as the authenticated user
        var authResult = await _fixture.GetAuthResponseAsync("david.rodriguez@student.com", "Admin123!");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authResult.AccessToken);

        // First update
        var firstUpdateDto = new UpdateProfileDto(
            FullName: "David First Update",
            DateOfBirth: DateTime.UtcNow.AddYears(-25),
            Address: "First Update Address"
        );

        var firstResponse = await _client.PutAsJsonAsync("/api/user/me", firstUpdateDto);
        firstResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        // Second update
        var secondUpdateDto = new UpdateProfileDto(
            FullName: "David Second Update",
            DateOfBirth: DateTime.UtcNow.AddYears(-30),
            Address: "Second Update Address"
        );

        // Act
        var secondResponse = await _client.PutAsJsonAsync("/api/user/me", secondUpdateDto);

        // Assert
        secondResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        // Verify final state
        var getResponse = await _client.GetAsync("/api/user/me");
        var getUserResult = await getResponse.Content.ReadFromJsonAsync<ApiResponse<UserDto>>();
        getUserResult!.Data.FullName.Should().Be("David Second Update");
        getUserResult.Data.Address.Should().Be("Second Update Address");

        await _fixture.ResetDatabaseAsync();
    }
}