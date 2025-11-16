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
    public class UpdateTagTests : IAsyncLifetime
    {
        private readonly HttpClient _client;
        private readonly TestDatabaseFixture _fixture;
        private readonly string _validTagId = "a6232167-8795-4426-8f28-2aa091bf8481";
        public UpdateTagTests(TestDatabaseFixture fixture)
        {
            _fixture = fixture;
            _client = fixture.Client;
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
        public async Task Update_ExistingTag_UpdatesSuccessfully()
        {
            // Act: Update the tag
            var updateDto = new UpdateTagDto { Id = Guid.Parse(_validTagId), Name = "UpdatedTagName" };
            var updateResponse = await _client.PutAsJsonAsync($"/api/admin/tags/{_validTagId}", updateDto);

            // Assert update result
            Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);

            var updateResult = await updateResponse.Content.ReadFromJsonAsync<ApiResponse>();
            Assert.True(updateResult!.IsSuccess);
            Assert.Equal("Tag updated successfully.", updateResult.Message);

            // Verify update with GetById
            var getResponse = await _client.GetAsync($"/api/tags/{_validTagId}");
            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

            var getResult = await getResponse.Content.ReadFromJsonAsync<ApiResponse<TagDto>>();
            Assert.Equal("UpdatedTagName", getResult!.Data.Name);
        }
        [Fact]
        public async Task Update_NameTooLong_ReturnsBadRequest()
        {
            // Try updating with an invalid name
            var updateDto = new UpdateTagDto { Name = new string('X', 51) };
            var updateResponse = await _client.PutAsJsonAsync($"/api/admin/tags/{_validTagId}", updateDto);

            Assert.Equal(HttpStatusCode.BadRequest, updateResponse.StatusCode);

            var result = await updateResponse.Content.ReadFromJsonAsync<ApiResponse>();
            Assert.False(result!.IsSuccess);
            Assert.Contains("One or more validation errors occurred", result.Message);
        }

        [Fact]
        public async Task Update_IdMismatch_ReturnsBadRequest()
        {
            var routeId = Guid.Parse(_validTagId);
            var differentId = Guid.NewGuid();
            var dto = new UpdateTagDto { Id = differentId, Name = "SomeName" };

            var response = await _client.PutAsJsonAsync($"/api/admin/tags/{routeId}", dto);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
            Assert.False(result!.IsSuccess);
            Assert.Equal("Tag ID in the URL does not match the ID in the DTO.", result.Message); // Ensure your service returns this
        }

        [Fact]
        public async Task Update_NonExistingTag_ReturnsNotFound()
        {
            var nonExistentId = Guid.NewGuid();
            var dto = new UpdateTagDto { Id = nonExistentId, Name = "NonExistingTag" };

            var response = await _client.PutAsJsonAsync($"/api/admin/tags/{nonExistentId}", dto);

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
            Assert.False(result!.IsSuccess);
            Assert.Equal("Tag not found.", result.Message);
        }


        [Fact]
        public async Task Update_UnauthenticatedUser_ReturnsUnauthorized()
        {
            var unauthClient = _fixture.Factory.CreateClient();
            var dto = new UpdateTagDto { Id = Guid.Parse(_validTagId), Name = "NewName" };

            var response = await unauthClient.PutAsJsonAsync($"/api/admin/tags/{_validTagId}", dto);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Update_UnauthorizedUser_ReturnsForbidden()
        {
            var userClient = _fixture.Factory.CreateClient();
            var token = await _fixture.GetAuthTokenAsync();
            userClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var dto = new UpdateTagDto { Id = Guid.Parse(_validTagId), Name = "NewName" };

            var response = await userClient.PutAsJsonAsync($"/api/admin/tags/{_validTagId}", dto);

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }
    }
}
