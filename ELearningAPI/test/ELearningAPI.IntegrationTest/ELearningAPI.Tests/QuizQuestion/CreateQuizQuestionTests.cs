using System.Net.Http.Json;
using System.Net;
using ELearningAPI.Application.DTOs.QuizQuestion;
using ELearningAPI.Application.DTOs.Quiz;
using ELearningAPI.Application.Response;
using ELearningAPI.IntegrationTest.Fixtures;
using ELearningAPI.IntegrationTest.TestInfrastructure.Auth;
using System.Net.Http.Headers;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.QuizQuestion
{
    [Collection("Seeded DB Collection")]
    public class CreateQuizQuestionTests : IAsyncLifetime
    {
        private readonly HttpClient _client;
        private readonly TestDatabaseFixture _fixture;
        // Known quiz question IDs from DataSeed.sql
        private readonly Guid _reactQuestionId = new Guid("2f8d7fae-1aa3-4f86-9db9-ff7f7f273130"); // "What is JSX in React?"
        private Guid _reactQuizId;

        public CreateQuizQuestionTests(TestDatabaseFixture fixture)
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
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authResult.AccessToken);

            // Get quiz ID from the existing question
            var response = await _client.GetAsync($"/api/QuizQuestion/{_reactQuestionId}");
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Seed data quiz question not found: {_reactQuestionId}. Check if seed data was loaded correctly.");
            }

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<QuizQuestionDto>>();
            _reactQuizId = result!.Data.QuizId;
        }

        public Task DisposeAsync()
        {
            return Task.CompletedTask;
        }

        [Fact]
        public async Task Create_ValidRequest_ReturnsCreatedQuizQuestion()
        {
            // Arrange
            var dto = new CreateQuizQuestionDto
            {
                QuizId = _reactQuizId,
                Question = "What is the capital of France?",
                Points = 10
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/QuizQuestion", dto);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<QuizQuestionDto>>();
            Assert.True(result!.IsSuccess);
            Assert.Equal("What is the capital of France?", result.Data.Question);
            Assert.Equal(10, result.Data.Points);
            Assert.Equal(_reactQuizId, result.Data.QuizId);
            Assert.Equal("Quiz question created successfully", result.Message);
        }
        [Fact]
        public async Task Create_MissingQuestion_ReturnsBadRequest()
        {
            // Arrange
            var dto = new CreateQuizQuestionDto
            {
                QuizId = _reactQuizId,
                Question = "", // Empty question triggers validation
                Points = 10
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/QuizQuestion", dto);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
            Assert.False(result!.IsSuccess);
            Assert.Contains("validation", result.Message, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task Create_InvalidQuizId_ReturnsNotFound()
        {
            // Arrange
            var dto = new CreateQuizQuestionDto
            {
                QuizId = Guid.NewGuid(), // Non-existent quiz ID
                Question = "What is the capital of Germany?",
                Points = 10
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/QuizQuestion", dto);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
            Assert.False(result!.IsSuccess);
            Assert.Contains("not found", result.Message, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task Create_NegativePoints_ReturnsBadRequest()
        {
            // Arrange
            var dto = new CreateQuizQuestionDto
            {
                QuizId = _reactQuizId,
                Question = "What is the capital of Spain?",
                Points = -5 // Negative points should fail validation
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/QuizQuestion", dto);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
            Assert.False(result!.IsSuccess);
            Assert.Contains("validation", result.Message, StringComparison.OrdinalIgnoreCase);
        }

    }
}