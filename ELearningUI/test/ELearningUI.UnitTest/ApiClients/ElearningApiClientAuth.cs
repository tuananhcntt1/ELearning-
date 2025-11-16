using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningUI.UnitTest.TestUtils;
using Microsoft.Extensions.Configuration;
using WebApp.ApiClients;
using WebApp.DTOs.Auth;
using WebApp.Exceptions.ApiClient;
using WireMock.Server;

namespace ELearningUI.UnitTest.ApiClients
{
    [Collection("WireMock Collection")]
    public class ELearningApiClientAuth
    {
        private readonly HttpClient _httpClient;
        private readonly WireMockServer _server;
        private readonly ELearningApiClient _client;

        public ELearningApiClientAuth(WireMockFixture fixture)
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

            _client = new ELearningApiClient(_httpClient, config);
        }

        #region Register
        [Fact]
        public async Task RegisterUser_WithValidInput_ReturnsUserId()
        {
            var dto = new RegisterDto("newuser", "user@example.com", "StrongPass1");

            var result = await _client.RegisterUser(dto);

            Assert.NotEqual(Guid.Empty, result);
        }

        [Fact]
        public async Task RegisterUser_WithExistingEmail_ReturnsBadRequest()
        {
            var dto = new RegisterDto("existinguser", "existing@example.com", "StrongPass1");

            var ex = await Assert.ThrowsAsync<ApiBadRequestException>(() => _client.RegisterUser(dto));

            Assert.Contains("Email already exists", ex.Message);
        }

        [Fact]
        public async Task RegisterUser_WithInvalidEmailFormat_ReturnsBadRequest()
        {
            var dto = new RegisterDto("user", "invalid-email", "StrongPass1");

            var ex = await Assert.ThrowsAsync<ApiBadRequestException>(() => _client.RegisterUser(dto));

            Assert.Contains("Invalid email format", ex.Message);
        }

        [Fact]
        public async Task RegisterUser_WithWeakPassword_ReturnsBadRequest()
        {
            var dto = new RegisterDto("user", "user@example.com", "123");

            var ex = await Assert.ThrowsAsync<ApiBadRequestException>(() => _client.RegisterUser(dto));

            Assert.Contains("Password must be at least 8 characters", ex.Message);
        }

        [Fact]
        public async Task RegisterUser_WhenServerReturnsPlain500WithoutJson_ReturnsApiHttpException()
        {
            // Arrange
            var dto = new RegisterDto("user500", "plainerror@example.com", "Valid123!");

            // Act & Assert
            var ex = await Assert.ThrowsAsync<ApiHttpException>(() => _client.RegisterUser(dto));
            Assert.Equal(HttpStatusCode.InternalServerError, ex.StatusCode);
            Assert.Contains("Internal Server Error", ex.Message);
        }
        #endregion
    }
}
