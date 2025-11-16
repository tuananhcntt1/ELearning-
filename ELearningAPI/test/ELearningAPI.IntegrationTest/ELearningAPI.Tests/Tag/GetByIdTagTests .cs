using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using ELearningAPI.Application.DTOs.Tag;
using ELearningAPI.Application.Response;
using ELearningAPI.IntegrationTest.Fixtures;
using ELearningAPI.IntegrationTest.TestInfrastructure.Auth;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.Tag
{
    [Collection("ReadOnly DB Collection")]
    public class GetByIdTagTests
    {
        private readonly HttpClient _client;
        private readonly TestSeededDatabaseFixture _fixture;
        private readonly string _validTagId = "a6232167-8795-4426-8f28-2aa091bf8481";

        public GetByIdTagTests(TestSeededDatabaseFixture fixture)
        {
            _fixture = fixture;
            _client = fixture.Client;
        }
        [Fact]
        public async Task GetById_InvalidId_ReturnsNotFound()
        {
            var fakeId = Guid.NewGuid();

            var response = await _client.GetAsync($"/api/tags/{fakeId}");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
            Assert.False(result.IsSuccess);
            Assert.Equal("Tag not found.", result.Message);
        }
        [Fact]
        public async Task GetById_ExistingTag_ReturnsTag()
        {

            // Act: Now retrieve it by ID
            var getResponse = await _client.GetAsync($"/api/tags/{_validTagId}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

            var getResult = await getResponse.Content.ReadFromJsonAsync<ApiResponse<TagDto>>();
            Assert.True(getResult!.IsSuccess);
            Assert.Equal(_validTagId, getResult.Data.Id.ToString());
        }

    }
}
