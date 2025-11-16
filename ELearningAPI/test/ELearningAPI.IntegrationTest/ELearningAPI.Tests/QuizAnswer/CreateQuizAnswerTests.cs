
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using ELearningAPI.Application.DTOs.QuizAnswer;
using ELearningAPI.Application.Response;
using ELearningAPI.IntegrationTest.Fixtures;
using ELearningAPI.IntegrationTest.TestInfrastructure.Auth;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.QuizAnswer
{
    [Collection("Seeded DB Collection")]
    public class CreateQuizAnswerTests : IAsyncLifetime
    {
        private readonly HttpClient _client;
        private readonly TestDatabaseFixture _fixture;
        
        // Known question ID from DataSeed.sql
        private readonly Guid _reactQuestionId = new Guid("2f8d7fae-1aa3-4f86-9db9-ff7f7f273130"); // "What is JSX in React?"

        public CreateQuizAnswerTests(TestDatabaseFixture fixture)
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

            // Verify the seed question exists before attempting to create an answer for it
            var response = await _client.GetAsync($"/api/QuizQuestion/{_reactQuestionId}");
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Seed data quiz question not found: {_reactQuestionId}. Check if seed data was loaded correctly.");
            }
        }

        public Task DisposeAsync()
        {
            return Task.CompletedTask;
        }

        [Fact]
        public async Task Create_ValidRequest_ReturnsCreatedQuizAnswer()
        {
            // Arrange
            var dto = new CreateQuizAnswerDto
            {
                QuestionId = _reactQuestionId,
                AnswerText = "JSX is a syntax extension for JavaScript that looks similar to HTML",
                IsCorrect = false
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/QuizAnswer", dto);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<QuizAnswerDto>>();
            Assert.True(result!.IsSuccess);
            Assert.Equal("JSX is a syntax extension for JavaScript that looks similar to HTML", result.Data.AnswerText);
            Assert.False(result.Data.IsCorrect);
            Assert.Equal(_reactQuestionId, result.Data.QuestionId);
            Assert.Equal("Quiz answer created successfully", result.Message);

            await _fixture.ResetDatabaseAsync(); // Clean up after test

        }

        [Fact]
        public async Task Create_EmptyAnswerText_ReturnsBadRequest()
        {
            // Arrange
            var dto = new CreateQuizAnswerDto
            {
                QuestionId = _reactQuestionId,
                AnswerText = "", // Empty answer text
                IsCorrect = false
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/QuizAnswer", dto);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
            Assert.False(result!.IsSuccess);
            Assert.Contains("validation", result.Message, StringComparison.OrdinalIgnoreCase);

            await _fixture.ResetDatabaseAsync(); // Clean up after test
        }

        [Fact]
        public async Task Create_InvalidQuestionId_ReturnsBadRequest()
        {
            // Arrange
            var dto = new CreateQuizAnswerDto
            {
                QuestionId = Guid.NewGuid(), // Non-existent question ID
                AnswerText = "This is a valid answer text",
                IsCorrect = false
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/QuizAnswer", dto);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
            Assert.False(result!.IsSuccess);
            Assert.Contains("not found", result.Message, StringComparison.OrdinalIgnoreCase);

            await _fixture.ResetDatabaseAsync(); // Clean up after test
        }

        [Fact]
        public async Task Create_TooManyCorrectAnswers_ReturnsBadRequest()
        {
            // First create a correct answer
            var firstDto = new CreateQuizAnswerDto
            {
                QuestionId = _reactQuestionId,
                AnswerText = "First correct answer",
                IsCorrect = true
            };

            await _client.PostAsJsonAsync("/api/QuizAnswer", firstDto);

            // Try to create another correct answer (assuming the business rule is max 1 correct answer)
            var secondDto = new CreateQuizAnswerDto
            {
                QuestionId = _reactQuestionId,
                AnswerText = "Second correct answer",
                IsCorrect = true
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/QuizAnswer", secondDto);

            // Assert
            // Note: The exact status code depends on your implementation. Some APIs return BadRequest,
            // others might use Conflict or another appropriate code
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
            Assert.False(result!.IsSuccess);
            Assert.Contains("correct answer", result.Message, StringComparison.OrdinalIgnoreCase);

        }
    }
}