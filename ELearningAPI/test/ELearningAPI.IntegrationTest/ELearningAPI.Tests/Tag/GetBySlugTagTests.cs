using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Application.DTOs.Tag;
using ELearningAPI.Application.Response;
using ELearningAPI.IntegrationTest.Fixtures;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.Tag
{
    [Collection("ReadOnly DB Collection")]
    public class GetBySlugTagTests
    {
        private readonly HttpClient _client;
        private readonly TestSeededDatabaseFixture _fixture;
        private readonly string _validTagSlug = "javascript-442313";
        public GetBySlugTagTests(TestSeededDatabaseFixture fixture)
        {
            _fixture = fixture;
            _client = fixture.Client;
            var token = _fixture.GetAdminAuthTokenAsync().GetAwaiter().GetResult();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        [Fact]
        public async Task GetBySlug_ExistingSlug_ReturnsTag()
        {
            var response = await _client.GetAsync($"/api/tags/slug/{_validTagSlug}");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<TagDto>>();
            Assert.NotNull(result);
            Assert.True(result!.IsSuccess);
            Assert.Equal(_validTagSlug, result.Data.Slug);
        }

        [Fact]
        public async Task GetBySlug_NonExistingSlug_ReturnsNotFound()
        {
            var nonExistentSlug = "non-existing-tag";
            var response = await _client.GetAsync($"/api/tags/slug/{nonExistentSlug}");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
            Assert.NotNull(result);
            Assert.False(result!.IsSuccess);
            Assert.Equal("Tag not found.", result.Message);
        }

        [Fact]
        public async Task GetBySlug_EmptySlug_ReturnsNotFound()
        {
            var response = await _client.GetAsync($"/api/tags/slug/");

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task GetBySlug_SpecialCharacters_ReturnsNotFound()
        {
            var invalidSlug = "invalid/slug?weird=chars";
            var encodedSlug = Uri.EscapeDataString(invalidSlug);

            var response = await _client.GetAsync($"/api/tags/slug/{encodedSlug}");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }
}
