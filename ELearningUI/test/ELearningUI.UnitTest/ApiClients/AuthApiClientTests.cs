using ELearningUI.UnitTest.TestUtils;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using WebApp.ApiClients;
using WebApp.DTOs.Auth;
using WireMock.Server;

namespace ELearningUI.UnitTest.ApiClients
{
    [Collection("WireMock Collection")]
    public class AuthApiClientTests
    {
        private readonly HttpClient _httpClient;
        private readonly WireMockServer _server;
        private readonly AuthApiClient _client;

        public AuthApiClientTests(WireMockFixture fixture)
        {
            _server = fixture.Server;
            _httpClient = new HttpClient { BaseAddress = new Uri(_server.Url!) };

            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string>
                {
                    { "Api:Mock:Enable", "true" },
                    { "Api:Mock:Port", "1025" }
                })
                .Build();

            _client = new AuthApiClient(_httpClient, config);
        }

        [Fact]
        public async Task RefreshAccessToken_Returns_AuthResultDto()
        {
            // Arrange
            var refreshToken = "mock-refresh-token";

            // Act
            var result = await _client.RefreshAccessToken(refreshToken);

            // Assert
            result.Should().BeEquivalentTo(new AuthResultDto("access-token", refreshToken, 3600));
        }

        [Fact]
        public async Task Logout_Succeeds()
        {
            var refreshToken = "mock-refresh-token";
            var act = async () => await _client.Logout(refreshToken);
            await act.Should().NotThrowAsync();
        }

        [Fact]
        public async Task RequestResetPassword_Succeeds()
        {
            var email = "user@example.com";
            var act = async () => await _client.RequestResetPassword(email);
            await act.Should().NotThrowAsync();
        }

        [Fact]
        public async Task ResetPassword_Succeeds()
        {
            var dto = new ResetPasswordDto("user-id", "reset-token", "new-password");
            var act = async () => await _client.ResetPassword(dto);
            await act.Should().NotThrowAsync();
        }

        [Fact]
        public async Task VerifyRegister_Succeeds()
        {
            var dto = new ConfirmEmailDto(Guid.Parse("8df40fe4-1c82-49d9-b2e8-91b5bc0f636d"), "verify-token");
            var act = async () => await _client.VerifyRegister(dto);
            await act.Should().NotThrowAsync();
        }
    }
}
