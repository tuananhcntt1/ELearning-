using System.Net;
using System.Net.Http.Json;
using ELearningAPI.Application.DTOs.Auth;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Response;
using ELearningAPI.IntegrationTest.Fixtures;
using ELearningAPI.WebAPI;
using FluentAssertions;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.Auth
{
    [Collection("Seeded DB Collection")]
    public class RegisterTests
    {
        private readonly HttpClient _client;

        public RegisterTests(TestDatabaseFixture fixture)
        {
            _client = fixture.Client;
        }

        [Fact]
        public async Task Register_ValidUser_Returns201AndUserId()
        {
            // Arrange
            var dto = new RegisterDto(
                Username: $"testuser_{Guid.NewGuid():N}", // unique username
                Email: $"test_{Guid.NewGuid():N}@example.com", // unique email
                Password: "StrongPass123!"
            );

            // Act
            var response = await _client.PostAsJsonAsync("/api/auth/register", dto);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Created);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<Guid>>();
            result.Should().NotBeNull();
            result!.IsSuccess.Should().BeTrue();
            result.Data.Should().NotBe(Guid.Empty);
        }
        //Duplicate User Name
        [Fact]
        public async Task Register_DuplicateUsername_Returns400WithMessage()
        {
            var username = $"dup_user_{Guid.NewGuid():N}";
            var dto1 = new RegisterDto(username, $"email1_{Guid.NewGuid():N}@example.com", "StrongPass123!");
            var dto2 = new RegisterDto(username, $"email2_{Guid.NewGuid():N}@example.com", "StrongPass123!");

            await _client.PostAsJsonAsync("/api/auth/register", dto1);
            var response = await _client.PostAsJsonAsync("/api/auth/register", dto2);
            var result = await response.Content.ReadFromJsonAsync<ApiResponse>();

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.False(result!.IsSuccess);
            Assert.Contains("Failed to create user", result.Message);
        }

        //
        [Fact]
        public async Task Register_DuplicateEmail_Returns400WithMessage()
        {
            var email = $"duplicate_{Guid.NewGuid():N}@example.com";
            var dto1 = new RegisterDto($"user1_{Guid.NewGuid():N}", email, "StrongPass123!");
            var dto2 = new RegisterDto($"user2_{Guid.NewGuid():N}", email, "StrongPass123!");

            await _client.PostAsJsonAsync("/api/auth/register", dto1);
            var response = await _client.PostAsJsonAsync("/api/auth/register", dto2);
            var result = await response.Content.ReadFromJsonAsync<ApiResponse>();

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.False(result!.IsSuccess);
            Assert.Contains("Failed to create user", result.Message);
        }

        [Fact]
        public async Task Register_WeakPassword_Returns400WithMessage()
        {
            var dto = new RegisterDto(
                Username: $"weakpass_{Guid.NewGuid():N}",
                Email: $"weak_{Guid.NewGuid():N}@example.com",
                Password: "123"
            );

            var response = await _client.PostAsJsonAsync("/api/auth/register", dto);
            var result = await response.Content.ReadFromJsonAsync<ApiResponse>();

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.False(result!.IsSuccess);
            Assert.Contains("Failed to create user: Passwords must be ", result.Message);
        }
        //Email case-insensitive
        [Fact]
        public async Task Register_SameEmailDifferentCase_Returns400WithMessage()
        {
            // Arrange
            var emailLower = $"casecheck_{Guid.NewGuid():N}@example.com";
            var emailUpper = emailLower.ToUpperInvariant(); 

            var dto1 = new RegisterDto($"user1_{Guid.NewGuid():N}", emailLower, "StrongPass123!");
            var dto2 = new RegisterDto($"user2_{Guid.NewGuid():N}", emailUpper, "StrongPass123!");

            // Act
            await _client.PostAsJsonAsync("/api/auth/register", dto1); 
            var response = await _client.PostAsJsonAsync("/api/auth/register", dto2); 
            var result = await response.Content.ReadFromJsonAsync<ApiResponse>();

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.NotNull(result);
            Assert.False(result!.IsSuccess);
            Assert.Contains("Failed to create user", result.Message);
        }

        //Missing Fields
        [Fact]
        public async Task Register_MissingFields_Returns400WithValidationMessage()
        {
            var dto = new RegisterDto("", "", "");

            var response = await _client.PostAsJsonAsync("/api/auth/register", dto);
            var result = await response.Content.ReadFromJsonAsync<ApiResponse>();

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.False(result!.IsSuccess);
            Assert.Contains("Failed to create user: Passwords must be", result.Message, StringComparison.OrdinalIgnoreCase);
        }

        //Invalid Email Format
        [Fact]
        public async Task Register_InvalidEmailFormat_Returns400WithMessage()
        {
            var dto = new RegisterDto(
                Username: $"invalidemail_{Guid.NewGuid():N}",
                Email: "not-an-email",
                Password: "StrongPass123!"
            );

            var response = await _client.PostAsJsonAsync("/api/auth/register", dto);
            var result = await response.Content.ReadFromJsonAsync<ApiResponse>();

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.False(result!.IsSuccess);
            Assert.Contains("Failed to create user: Email", result.Message, StringComparison.OrdinalIgnoreCase);
        }


    }
}