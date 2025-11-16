using System.Net.Http.Json;
using System.Net;
using System.Net.Http.Headers;
using ELearningAPI.Application.DTOs.QuizQuestion;
using ELearningAPI.Application.DTOs.Quiz;
using ELearningAPI.Application.Response;
using ELearningAPI.IntegrationTest.Fixtures;
using ELearningAPI.IntegrationTest.TestInfrastructure.Auth;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.QuizQuestion
{
    [Collection("Seeded DB Collection")]
    public class GetQuizQuestionByIdTests : IAsyncLifetime
    {
        private readonly HttpClient _client;
        private readonly TestDatabaseFixture _fixture;
        // Known quiz question IDs from DataSeed.sql
        private readonly Guid _reactQuestionId = new Guid("2f8d7fae-1aa3-4f86-9db9-ff7f7f273130"); // "What is JSX in React?"
        private Guid _reactQuizId;

        public GetQuizQuestionByIdTests(TestDatabaseFixture fixture)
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
            TestIdentityContext.UserId = userId;

            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authResult.AccessToken);
            _client.DefaultRequestHeaders.Add("Refresh-Token", authResult.RefreshToken);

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
        public async Task GetById_ValidId_ReturnsQuizQuestion()
        {
            // Arrange - already set up in InitializeAsync

            // Act
            var response = await _client.GetAsync($"/api/QuizQuestion/{_reactQuestionId}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<QuizQuestionDto>>();
            Assert.True(result!.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Equal(_reactQuestionId, result.Data.Id);
            Assert.Equal("What is JSX in React?", result.Data.Question);
            Assert.Equal(2, result.Data.Points);
            Assert.Equal(_reactQuizId, result.Data.QuizId);
        }

        [Fact]
        public async Task GetById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            var nonExistentId = Guid.NewGuid();

            // Act
            var response = await _client.GetAsync($"/api/QuizQuestion/{nonExistentId}");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
            Assert.False(result!.IsSuccess);
            Assert.Contains("not found", result.Message.ToLower());
        }

        [Fact]
        public async Task GetById_MalformedId_ReturnsBadRequest()
        {
            // Act
            var response = await _client.GetAsync("/api/QuizQuestion/not-a-guid");

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
    }
}