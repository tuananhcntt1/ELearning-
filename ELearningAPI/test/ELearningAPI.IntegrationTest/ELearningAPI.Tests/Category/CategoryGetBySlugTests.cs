using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Application.DTOs.Lesson;
using ELearningAPI.Application.Response;
using ELearningAPI.IntegrationTest.Fixtures;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.Category
{
    [Collection("ReadOnly DB Collection")]
    public class CategoryGetBySlugTests
    {
        private readonly HttpClient _client;
        private readonly TestSeededDatabaseFixture _fixture;
        private const string apiURL = "/api/categories/slug";
        public CategoryGetBySlugTests(TestSeededDatabaseFixture fixture)
        {
            _fixture = fixture;
            _client = fixture.Client;
            var token = _fixture.GetAdminAuthTokenAsync().GetAwaiter().GetResult();
            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

        }
        [Fact]
        public async Task GetBySlug_ExistingSlug_ReturnsCategory()
        {
            // Arrange
            var slug = "web-development-283783"; // Make sure this exists in test DB
            var requestUrl = apiURL + $"/{slug}";

            // Act
            var response = await _client.GetAsync(requestUrl);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var content = await response.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();
            Assert.NotNull(content);
            Assert.True(content!.IsSuccess);
            Assert.NotNull(content.Data);
            Assert.Equal(slug, content.Data!.Slug);
        }

        [Fact]
        public async Task GetBySlug_NonExistentSlug_ReturnsNotFound()
        {
            // Arrange
            var slug = "non-existent-slug";
            var requestUrl = apiURL + $"/{slug}";

            // Act
            var response = await _client.GetAsync(requestUrl);

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

            var content = await response.Content.ReadFromJsonAsync<ApiResponse>();
            Assert.NotNull(content);
            Assert.False(content!.IsSuccess);
        }
    }
}
