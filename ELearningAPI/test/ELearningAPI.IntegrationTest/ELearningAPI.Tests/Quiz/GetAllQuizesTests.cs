using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Application.DTOs.Quiz;
using ELearningAPI.Application.Response;
using ELearningAPI.IntegrationTest.Fixtures;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.Quiz
{
    [Collection("Seeded DB Collection")]
    public class GetAllQuizesTests
    {
        private readonly HttpClient _client;
        private readonly TestDatabaseFixture _fixture;
        private string apiURL = "/api/Quiz";
        public GetAllQuizesTests(TestDatabaseFixture fixture)
        {
            _fixture = fixture;
            _client = fixture.Client;
        }

        [Fact]
        public async Task GetAllQuizes_WhenCourseIdNotProvided_ReturnsOkWithQuizes()
        {
            // Arrange
            await _fixture.ResetDatabaseAsync();

            // Act
            var response = await _client.GetAsync(apiURL);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var content = await response.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<QuizDto>>>();
            Assert.NotNull(content);
            Assert.True(content!.IsSuccess);
            Assert.NotNull(content.Data);

            var quizes = content.Data!;
            foreach(var quiz in quizes) {
                Assert.False(string.IsNullOrWhiteSpace(quiz.Title));
                Assert.True(quiz.TimeLimit > 0);
                Assert.True(quiz.PassingScore >= 0);
            }
        }

        [Fact]
        public async Task GetAllQuizes_WhenCourseIdProvided_ReturnsOkWithQuizes()
        {
            // Arrange
            await _fixture.ResetDatabaseAsync();
            var courseId = "f30ac0c2-1513-4803-b99a-7d56dd810a8e";
            apiURL = apiURL + $"?{courseId}";

            // Act
            var response = await _client.GetAsync(apiURL);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var content = await response.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<QuizDto>>>();
            Assert.NotNull(content);
            Assert.True(content!.IsSuccess);
            Assert.NotNull(content.Data);

            var quizes = content.Data!;
            foreach (var quiz in quizes)
            {
                Assert.False(string.IsNullOrWhiteSpace(quiz.Title));
                Assert.True(quiz.TimeLimit > 0);
                Assert.True(quiz.PassingScore >= 0);
            }
        }
    }
}
