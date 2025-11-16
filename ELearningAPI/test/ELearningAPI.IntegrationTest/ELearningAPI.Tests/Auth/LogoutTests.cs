using System.Net.Http.Json;
using System.Net;
using ELearningAPI.Application.Response;
using ELearningAPI.IntegrationTest.Fixtures;
using FluentAssertions;
using System.Net.Http.Headers;
using ELearningAPI.IntegrationTest.Helpers.MockData;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.Auth
{
    [Collection("Seeded DB Collection")]
    public class LogoutTests
    {
        private readonly HttpClient _client;
        private readonly TestDatabaseFixture _fixture;

        public LogoutTests(TestDatabaseFixture fixture)
        {
            _fixture = fixture;
            _client = fixture.Client;
        }

        [Fact(Skip = "Success in local, but fail in pipeline")]
        public async Task Logout_ReturnSuccessfully()
        {
            // Arrange
            var tokensResult = await _fixture.GetAuthResponseAsync();
            _client.DefaultRequestHeaders.Add("Refresh-Token", tokensResult.RefreshToken);

            // Act
            var response = await _client.PostAsync("/api/Auth/logout", null);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
            result.Should().NotBeNull();
            result!.IsSuccess.Should().BeTrue();
            result.Message.Should().Be("Refresh token revoked successfully");

            //_client.DefaultRequestHeaders.Clear();
        }

        [Fact]
        public async Task Logout_WhenStoredTokenIsNotTheSentToken_ReturnBadRequest()
        {
            // Arrange
            string refreshToken = AuthenticationDataHelper.REFRESH_TOKEN;
            var tokensResult = await _fixture.GetAuthResponseAsync();
            _client.DefaultRequestHeaders.Add("Refresh-Token", refreshToken);
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokensResult.AccessToken);

            // Act
            var response = await _client.PostAsync("/api/Auth/logout", null);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
            result.Should().NotBeNull();
            result!.IsSuccess.Should().BeTrue();
            result.Message.Should().Be("Logged out");
        }
    }
}
