using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using ELearningAPI.Application.DTOs.Tag;
using ELearningAPI.Application.Response;
using ELearningAPI.IntegrationTest.Fixtures;
using ELearningAPI.IntegrationTest.TestInfrastructure.Auth;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.Tag
{
    [Collection("Seeded DB Collection")]
    public class DeleteTagTests : IAsyncLifetime
    {
        private readonly HttpClient _client;
        private readonly TestDatabaseFixture _fixture;

        public DeleteTagTests(TestDatabaseFixture fixture)
        {
            _fixture = fixture;
            _client = fixture.Client;
            _client.DefaultRequestHeaders.Clear();
            var token = _fixture.GetAdminAuthTokenAsync().GetAwaiter().GetResult();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
        public async Task InitializeAsync()
        {
            
            await _fixture.ResetDatabaseAsync();
        }
        public Task DisposeAsync()
        {
            return Task.CompletedTask;
        }


        [Fact]
        public async Task Delete_ExistingTag_ReturnDeletesSuccessfully()
        {
            // Arrange: Create a tag
            var createDto = new CreateTagDto { Name = "TagToDelete" };
            var createResponse = await _client.PostAsJsonAsync("/api/admin/tags", createDto);
            Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

            var createdResult = await createResponse.Content.ReadFromJsonAsync<ApiResponse<Guid>>();
            var tagId = createdResult!.Data;

            // Act: Delete the tag
            var deleteResponse = await _client.DeleteAsync($"/api/admin/tags/{tagId}");

            // Assert delete success
            Assert.Equal(HttpStatusCode.OK, deleteResponse.StatusCode);

            var deleteResult = await deleteResponse.Content.ReadFromJsonAsync<ApiResponse>();
            Assert.True(deleteResult!.IsSuccess);
            Assert.Equal("Tag deleted successfully.", deleteResult.Message);

            // Verify tag no longer exists
            var getResponse = await _client.GetAsync($"/api/tags/{tagId}");
            Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);

            var getResult = await getResponse.Content.ReadFromJsonAsync<ApiResponse>();
            Assert.False(getResult!.IsSuccess);
            Assert.Equal("Tag not found.", getResult.Message);
        }

        [Fact]
        public async Task Delete_NonExistentTag_ReturnsNotFound()
        {
            // Arrange
            var nonExistentId = Guid.NewGuid();
            // Action & Assert
            var response = await _client.DeleteAsync($"/api/admin/tags/{nonExistentId}");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
            Assert.False(result!.IsSuccess);
            Assert.Equal("Tag not found.", result.Message);
        }

        [Fact]
        public async Task Delete_Unauthenticated_ReturnsUnauthorized()
        {
            // Arrange
            var client = _fixture.Factory.CreateClient();
            // Action
            var response = await client.DeleteAsync($"/api/admin/tags/{Guid.NewGuid()}");
            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Delete_AuthenticatedButNotAdmin_ReturnsForbidden()
        {
            var nonAdminClient = _fixture.Factory.CreateClient();
            var token = await _fixture.GetAuthTokenAsync(); 
            nonAdminClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await nonAdminClient.DeleteAsync($"/api/admin/tags/{Guid.NewGuid()}");

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }
        [Fact]
        public async Task Delete_InvalidGuidFormat_ReturnsBadRequest()
        {
            var response = await _client.DeleteAsync($"/api/admin/tags/invalid-guid");

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task Delete_AlreadyDeletedTag_ReturnsNotFound()
        {
            // Create
            var dto = new CreateTagDto { Name = "TagToDeleteTwice" };
            var createResponse = await _client.PostAsJsonAsync("/api/admin/tags", dto);
            var createdResult = await createResponse.Content.ReadFromJsonAsync<ApiResponse<Guid>>();
            var tagId = createdResult!.Data;

            // First delete
            var firstDelete = await _client.DeleteAsync($"/api/admin/tags/{tagId}");
            Assert.Equal(HttpStatusCode.OK, firstDelete.StatusCode);

            // Second delete
            var secondDelete = await _client.DeleteAsync($"/api/admin/tags/{tagId}");
            Assert.Equal(HttpStatusCode.NotFound, secondDelete.StatusCode);

            var result = await secondDelete.Content.ReadFromJsonAsync<ApiResponse>();
            Assert.False(result!.IsSuccess);
            Assert.Equal("Tag not found.", result.Message);
        }
    }
}
