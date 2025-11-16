using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Application.DTOs.Quiz;
using ELearningAPI.Application.DTOs.QuizAnswer;
using ELearningAPI.Application.DTOs.QuizQuestion;
using ELearningAPI.Application.Response;
using ELearningAPI.IntegrationTest.Fixtures;
using ELearningAPI.IntegrationTest.TestInfrastructure.Auth;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.Quiz
{
    [Collection("Seeded DB Collection")]
    public class GetByIdQuizTests
    {
        private readonly HttpClient _client;
        private readonly TestDatabaseFixture _fixture;
        private const string apiURL = "/api/Quiz";
        public GetByIdQuizTests(TestDatabaseFixture fixture)
        {
            _fixture = fixture;
            _client = fixture.Client;
        }
        [Fact]
        public async Task GetQuizById_WhenQuizExists_ReturnsOkWithFullDetails()
        {
            // Arrange
            await _fixture.ResetDatabaseAsync();

            var quizId = Guid.Parse("60EF150B-7052-47DC-B028-922F0EA1A79E");

            // Act
            var response = await _client.GetAsync(apiURL + $"/{quizId}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var content = await response.Content.ReadFromJsonAsync<ApiResponse<QuizDto>>();
            Assert.NotNull(content);
            Assert.True(content!.IsSuccess);
            Assert.NotNull(content.Data);

            var quiz = content.Data!;
            Assert.Equal(quizId, quiz.Id);
            Assert.False(string.IsNullOrWhiteSpace(quiz.Title));
            Assert.True(quiz.TimeLimit > 0);
            Assert.True(quiz.PassingScore >= 0);
            Assert.True(quiz.QuizQuestions.Count > 0);

            foreach (var question in quiz.QuizQuestions)
            {
                Assert.False(string.IsNullOrWhiteSpace(question.Question));
                //Assert.True(question.QuizAnswers.Count > 0);
            }
        }

        [Fact]
        public async Task GetQuizById_WhenQuizDoesNotExist_ReturnsNotFound()
        {
            await _fixture.ResetDatabaseAsync();
            // Arrange
            var nonExistentId = Guid.NewGuid();

            // Act
            var response = await _client.GetAsync(apiURL + $"/{nonExistentId}");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

            var content = await response.Content.ReadFromJsonAsync<ApiResponse>();
            Assert.NotNull(content);
            Assert.False(content!.IsSuccess);
        }

    }
}

