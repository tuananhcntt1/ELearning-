using ELearningAPI.Application.DTOs.Auth;
using ELearningAPI.Application.Response;
using ELearningAPI.IntegrationTest.Fixtures;
using ELearningAPI.WebAPI;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.Auth
{
    [Collection("Seeded DB Collection")]
    public class LoginTests
    {
        private readonly HttpClient _client;
        private readonly TestDatabaseFixture _fixture;

        public LoginTests(TestDatabaseFixture fixture)
        {
            _fixture = fixture;
            _client = fixture.Client;
        }

        [Fact]
        public async Task Login_WithValidCredentials_ReturnsToken()
        {
            //Arrange (may need to seed this user in DB first)
            //var loginDto = new LoginDto("testuser", "Test@123");

            //Currently: Register a new user, then use that credentials to login

            string username = "emily.johnson@student.com";
            string password = "Admin123!";
            var loginDto = new LoginDto(username,password);

            var response = await _client.PostAsJsonAsync("/api/auth/login", loginDto);

            //Assert 
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
            var result = await response.Content.ReadFromJsonAsync<ApiResponse<AuthResultDto>>();
            result.Should().NotBeNull();
            result!.IsSuccess.Should().BeTrue();
            result.Data.Should().NotBeNull();
            result.Data!.AccessToken.Should().NotBeNullOrWhiteSpace();
            result.Data.RefreshToken.Should().NotBeNullOrWhiteSpace();
        }

        [Fact]
        public async Task Login_WithInvalidPassword_ReturnsUnauthorized()
        {
            var dto = new LoginDto("testuser", "WrongPassword");
            var response = await _client.PostAsJsonAsync("/api/auth/login", dto);
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task Login_WithNonExistentUser_ReturnsUnauthorized()
        {
            var dto = new LoginDto("nosuchuser", "SomePassword123");
            var response = await _client.PostAsJsonAsync("/api/auth/login", dto);
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task Login_WithEmptyFields_ReturnsBadRequest()
        {
            var dto = new LoginDto("", "");
            var response = await _client.PostAsJsonAsync("/api/auth/login", dto);
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

    }
}
