using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using ELearningAPI.Application.DTOs.Quiz;
using ELearningAPI.Application.DTOs.QuizQuestion;
using ELearningAPI.Application.Response;
using ELearningAPI.IntegrationTest.Fixtures;
using ELearningAPI.IntegrationTest.TestInfrastructure.Auth;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.QuizQuestion
{
    [Collection("Seeded DB Collection")]
    public class GetAllQuizQuestionTests : IAsyncLifetime
    {
        private readonly HttpClient _client;
        private readonly TestDatabaseFixture _fixture;

        // Known quiz question IDs from DataSeed.sql
        private readonly Guid _reactQuestionId = new Guid("2f8d7fae-1aa3-4f86-9db9-ff7f7f273130"); // "What is JSX in React?"
        private Guid _reactQuizId; // Need to store a valid quiz ID for filtering questions

        public GetAllQuizQuestionTests(TestDatabaseFixture fixture)
        {
            _fixture = fixture;
            _client = fixture.Client;
        }

        public async Task InitializeAsync()
        {
            // Reset database and reload seed data before each test
            await _fixture.ResetDatabaseAsync();
            // Authentication setup
            var (authResult, userId) = await _fixture.GetAuthResponseAndUserIdAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                "Bearer",
                authResult.AccessToken
            );

            // Get quiz ID from the existing question
            var response = await _client.GetAsync($"/api/QuizQuestion/{_reactQuestionId}");
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(
                    $"Seed data quiz question not found: {_reactQuestionId}. Check if seed data was loaded correctly."
                );
            }

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<QuizQuestionDto>>();
            _reactQuizId = result!.Data.QuizId;
        }

        public Task DisposeAsync()
        {
            return Task.CompletedTask;
        }

        [Fact]
        public async Task GetAll_ReturnsAllQuizQuestions()
        {
            // Arrange - already set up in InitializeAsync

            // Act
            var response = await _client.GetAsync("/api/QuizQuestion");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<
                ApiResponse<IEnumerable<QuizQuestionDto>>
            >();
            Assert.True(result!.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.NotEmpty(result.Data);
        }

        [Fact]
        public async Task GetAll_WithQuizIdFilter_ReturnsFilteredQuizQuestions()
        {
            // Arrange - already set up in InitializeAsync

            // Act
            var response = await _client.GetAsync($"/api/QuizQuestion?quizId={_reactQuizId}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<
                ApiResponse<IEnumerable<QuizQuestionDto>>
            >();
            Assert.True(result!.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.NotEmpty(result.Data);

            // Verify all returned questions belong to our specific quiz
            Assert.All(result.Data, question => Assert.Equal(_reactQuizId, question.QuizId));
        }

        [Fact]
        public async Task GetAll_WithEmptyQuiz_ReturnsEmptyList()
        {
            // Arrange - Use the existing empty quiz from the seed data
            var emptyQuizId = new Guid("4180f445-65c3-4ca2-ac5f-fea184fad54b"); // Flutter Empty Quiz

            // First verify the quiz exists
            var quizResponse = await _client.GetAsync($"/api/Quiz/{emptyQuizId}");
            Assert.Equal(HttpStatusCode.OK, quizResponse.StatusCode);

            // Act - Try to get questions for this empty quiz
            var response = await _client.GetAsync($"/api/QuizQuestion?quizId={emptyQuizId}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<
                ApiResponse<IEnumerable<QuizQuestionDto>>
            >();
            Assert.True(result!.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Empty(result.Data); // We expect an empty list, not an error
        }

        [Fact]
        public async Task GetAll_WithInvalidQuizId_ReturnsNotFound()
        {
            // Arrange
            var invalidQuizId = Guid.NewGuid();

            // Act
            var response = await _client.GetAsync($"/api/QuizQuestion?quizId={invalidQuizId}");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<
                ApiResponse<IEnumerable<QuizQuestionDto>>
            >();
            Assert.False(result!.IsSuccess);
            Assert.Contains("not found", result.Message.ToLower());
        }
    }
}
