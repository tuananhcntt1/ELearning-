using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using ELearningAPI.Application.DTOs.Tag;
using ELearningAPI.Application.Response;
using ELearningAPI.IntegrationTest.Fixtures;
using ELearningAPI.IntegrationTest.TestInfrastructure.Auth;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.Tag
{
    [Collection("Seeded DB Collection")]
    public class CreateTagTests : IAsyncLifetime
    {
        private readonly HttpClient _client;
        private readonly TestDatabaseFixture _fixture;
        private readonly string _tagAdminUrl = "/api/admin/tags";
        public CreateTagTests(TestDatabaseFixture fixture)
        {
            _fixture = fixture;
            _client = fixture.Client;
        }

        public async Task InitializeAsync()
        {
            await _fixture.ResetDatabaseAsync();

            // Authentication setup
            var (authResult, userId) = await _fixture.GetAuthResponseAndUserIdAsync(username: "admin@elearning.com");
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authResult.AccessToken);
            _client.DefaultRequestHeaders.Add("Refresh-Token", authResult.RefreshToken);
        }

        public Task DisposeAsync()
        {
            _client.DefaultRequestHeaders.Clear();
            return Task.CompletedTask;
        }

        [Fact]
        public async Task Create_ValidRequest_ReturnsCreatedTag()
        {
            var dto = new CreateTagDto { Name = "IntegrationTestTag" };

            var response = await _client.PostAsJsonAsync(_tagAdminUrl, dto);

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<Guid>>();
            Assert.True(result.IsSuccess);
            Assert.NotEqual(Guid.Empty, result.Data);
        }
        [Fact]
        public async Task Create_MissingName_ReturnsBadRequest()
        {
            var dto = new CreateTagDto { Name = "" }; // Empty name triggers validation

            var response = await _client.PostAsJsonAsync(_tagAdminUrl, dto);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
            Assert.False(result.IsSuccess);
            Assert.Contains("One or more validation errors occurred", result.Message, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task Create_NameTooLong_ReturnsBadRequest()
        {
            var dto = new CreateTagDto
            {
                Name = new string('A', 51) // 51 characters exceeds the max length
            };

            var response = await _client.PostAsJsonAsync(_tagAdminUrl, dto);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
            Assert.False(result.IsSuccess);
            Assert.Contains("One or more validation errors occurred", result.Message, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task Create_UnauthenticatedUser_ReturnsUnauthorized()
        {
            _client.DefaultRequestHeaders.Clear();
            var dto = new CreateTagDto { Name = "NoAuthTag" };

            var response = await _client.PostAsJsonAsync(_tagAdminUrl, dto);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Create_AuthenticatedButNotAdmin_ReturnsForbidden()
        {
            var userClient = _fixture.Factory.CreateClient();

            var token = await _fixture.GetAuthTokenAsync(); // Assume studentuser has no Admin role
            userClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var dto = new CreateTagDto { Name = "StudentUserTag" };

            var response = await userClient.PostAsJsonAsync(_tagAdminUrl, dto);

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task Create_InvalidJsonPayload_ReturnsBadRequest()
        {
            var content = new StringContent("{ invalidJson }", Encoding.UTF8, "application/json");

            var response = await _client.PostAsync(_tagAdminUrl, content);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
    }
}
