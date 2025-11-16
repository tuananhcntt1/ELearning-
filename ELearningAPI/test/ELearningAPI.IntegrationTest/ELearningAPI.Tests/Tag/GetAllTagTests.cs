using System.Net;
using System.Net.Http.Json;
using ELearningAPI.Application.DTOs.Tag;
using ELearningAPI.Application.Response;
using ELearningAPI.IntegrationTest.Fixtures;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.Tag
{
    [Collection("ReadOnly DB Collection")]
    public class GetAllTagTests
    {
        private readonly HttpClient _client;
        private readonly TestSeededDatabaseFixture _fixture;

        public GetAllTagTests(TestSeededDatabaseFixture fixture)
        {
            _fixture = fixture;
            _client = fixture.Client;
        }
        [Fact]
        public async Task GetAll_ReturnsListOfTags()
        {
            var response = await _client.GetAsync("/api/tags");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<TagDto>>>();
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
        }
    }
}
