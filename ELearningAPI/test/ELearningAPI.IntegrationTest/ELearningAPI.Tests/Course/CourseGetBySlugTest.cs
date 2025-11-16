using ELearningAPI.Application.DTOs.Course;
using ELearningAPI.Application.Response;
using ELearningAPI.IntegrationTest.Fixtures;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.Course
{
    [Collection("ReadOnly DB Collection")]
    public class CourseGetBySlugTest 
    {
        private readonly TestSeededDatabaseFixture _fixture;
        private readonly HttpClient _client;

        public CourseGetBySlugTest(TestSeededDatabaseFixture fixture)
        {
            _fixture = fixture;
            _client = fixture.Client;
            // Arrange: create category + course as Admin
            var adminToken = _fixture.GetAdminAuthTokenAsync().GetAwaiter().GetResult();
            _fixture.Client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", adminToken);

        }

        [Fact]
        public async Task GetCourseBySlug_ExistingSlug_ReturnsCourse()
        {
            var slug = "complete-react-developer-course"; // must match seeded data
            var response = await _client.GetAsync($"/api/course/slug/{slug}");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<CourseDetailDto>>();
            Assert.NotNull(result);
            Assert.True(result!.IsSuccess);
            Assert.Equal(slug, result.Data.Slug);
        }


        [Fact]
        public async Task GetCourseBySlug_NonExistingSlug_ReturnsNotFound()
        {
            var response = await _client.GetAsync($"/api/course/slug/non-existent-slug-999");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
            Assert.NotNull(result);
            Assert.False(result!.IsSuccess);
            Assert.Equal("Course with slug non-existent-slug-999 not found.", result.Message); 
        }

        [Fact]
        public async Task GetCourseBySlug_EmptySlug_ReturnsNotFound()
        {
            var response = await _client.GetAsync($"/api/course/slug/");

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task GetCourseBySlug_SpecialCharacterSlug_ReturnsNotFound()
        {
            var invalidSlug = "invalid/slug?bad=input";
            var encodedSlug = Uri.EscapeDataString(invalidSlug);

            var response = await _client.GetAsync($"/api/course/slug/{encodedSlug}");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

    }
}
