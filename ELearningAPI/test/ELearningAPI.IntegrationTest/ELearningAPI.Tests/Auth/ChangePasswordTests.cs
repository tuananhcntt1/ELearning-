using ELearningAPI.Application.DTOs.Auth;
using ELearningAPI.Application.Response;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using ELearningAPI.IntegrationTest.Fixtures;
using System.Threading.Tasks;
using Xunit;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.Auth
{
    [Collection("Seeded DB Collection")]
    public class ChangePasswordTests
    {
        private readonly HttpClient _client;
        private readonly TestDatabaseFixture _fixture;

        public ChangePasswordTests(TestDatabaseFixture fixture)
        {
            _fixture = fixture;
            _client = fixture.Client;
        }

        [Fact]
        public async Task ChangePassword_WithValidCredentials_ShouldSucceed()
        {
            // Arrange
            var authResult = await _fixture.GetAuthResponseAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authResult.AccessToken);

            var changePasswordDto = new ChangePasswordDto(
                CurrentPassword: "Admin123!",
                NewPassword: "NewPassword456!"
            );

            // Act
            var response = await _client.PostAsJsonAsync("/api/auth/password/change", changePasswordDto);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            
            var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
            result.Should().NotBeNull();
            result!.IsSuccess.Should().BeTrue();
            result.Message.Should().NotBeNullOrEmpty();

            // Reset password back to original
            var resetPasswordDto = new ChangePasswordDto(
                CurrentPassword: "NewPassword456!",
                NewPassword: "Admin123!"
            );

            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authResult.AccessToken);
            await _client.PostAsJsonAsync("/api/auth/password/change", resetPasswordDto);
        }

        [Fact]
        public async Task ChangePassword_WithWrongCurrentPassword_ShouldFail()
        {
            // Arrange
            var authResult = await _fixture.GetAuthResponseAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authResult.AccessToken);

            var changePasswordDto = new ChangePasswordDto(
                CurrentPassword: "WrongPassword!",
                NewPassword: "NewPassword456!"
            );

            // Act
            var response = await _client.PostAsJsonAsync("/api/auth/password/change", changePasswordDto);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
            result.Should().NotBeNull();
            result!.IsSuccess.Should().BeFalse();
        }

        [Fact]
        public async Task ChangePassword_WithInvalidNewPassword_ShouldFail()
        {
            // Arrange
            var authResult = await _fixture.GetAuthResponseAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authResult.AccessToken);

            var changePasswordDto = new ChangePasswordDto(
                CurrentPassword: "Test@123",
                NewPassword: "weak" // Too short or doesn't meet password requirements
            );

            // Act
            var response = await _client.PostAsJsonAsync("/api/auth/password/change", changePasswordDto);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
            result.Should().NotBeNull();
            result!.IsSuccess.Should().BeFalse();
        }

        [Fact]
        public async Task ChangePassword_WithoutAuthentication_ShouldFail()
        {
            // Arrange
            _client.DefaultRequestHeaders.Authorization = null;

            var changePasswordDto = new ChangePasswordDto(
                CurrentPassword: "Test@123",
                NewPassword: "NewPassword456!"
            );

            // Act
            var response = await _client.PostAsJsonAsync("/api/auth/password/change", changePasswordDto);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }
    }
}