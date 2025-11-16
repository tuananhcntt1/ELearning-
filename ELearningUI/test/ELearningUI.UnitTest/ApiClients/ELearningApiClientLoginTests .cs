using ELearningUI.UnitTest.TestUtils;
using Microsoft.Extensions.Configuration;
using WebApp.ApiClients;
using WebApp.DTOs.Auth;
using WireMock.Server;
using WebApp.Exceptions.ApiClient;

namespace ELearningUI.UnitTest.ApiClients
{
    [Collection("WireMock Collection")]
    public class ELearningApiClientLoginTests
    {
        private readonly HttpClient _httpClient;
        private readonly WireMockServer _server;
        private readonly AuthApiClient _client;

        public ELearningApiClientLoginTests(WireMockFixture fixture)
        {
            _server = fixture.Server;
            _httpClient = new HttpClient { BaseAddress = new Uri(_server.Url!) };

            // Set up fake config with Mock API enabled
            var inMemoryConfig = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string>
                {
                    { "Api:Mock:Enable", "true" },
                    { "Api:Mock:Port", "1025" }
                })
                .Build();

            _client = new AuthApiClient(_httpClient, inMemoryConfig);

            Console.WriteLine("WireMock is listening at: " + _server.Urls[0]);
        }

        [Fact]
        public async Task Login_WhenCredentialsAreValid_ReturnAccessToken()
        {
            var loginDto = new LoginDto("testuser", "password");

            var result = await _client.Login(loginDto);

            Assert.NotNull(result);
            Assert.Equal("fake-jwt-access-token", result.AccessToken);
        }

        [Fact]
        public async Task Login_WhenUsernameIsInvalid_ReturnBadRequest()
        {
            var loginDto = new LoginDto("wronguser", "password");

            var ex = await Assert.ThrowsAsync<ApiBadRequestException>(() => _client.Login(loginDto));
            Assert.Contains("Invalid", ex.Message, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task Login_WhenPasswordIsMissing_ReturnBadRequest()
        {
            var loginDto = new LoginDto("missingpassworduser", "");

            var ex = await Assert.ThrowsAsync<ApiBadRequestException>(() => _client.Login(loginDto));
            Assert.Contains("password", ex.Message, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task Login_WhenServerErrorOccurs_ReturnInternalServerError()
        {
            var loginDto = new LoginDto("servererror", "irrelevant");

            var ex = await Assert.ThrowsAsync<ApiHttpException>(() => _client.Login(loginDto));
            Assert.Contains("Internal server error occurred.", ex.Message);
        }
    }
}
