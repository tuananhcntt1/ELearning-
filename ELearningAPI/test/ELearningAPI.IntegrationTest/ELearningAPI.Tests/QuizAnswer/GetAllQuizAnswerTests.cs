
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
    public class GetAllQuizAnswerTests : IAsyncLifetime
    {
        private readonly HttpClient _client;
        private readonly TestDatabaseFixture _fixture;
        
        // Known question ID from DataSeed.sql for testing
        private readonly Guid _reactQuestionId = new Guid("2f8d7fae-1aa3-4f86-9db9-ff7f7f273130"); // "What is JSX in React?"

        public GetAllQuizAnswerTests(TestDatabaseFixture fixture)
        {
            _fixture = fixture;
            _client = fixture.Client;


            // Authentication setup
            var token = _fixture.GetAuthTokenAsync().GetAwaiter().GetResult();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        public async Task InitializeAsync()
        {
            // Reset database and reload seed data before each test
            await _fixture.ResetDatabaseAsync();
            
            // Verify the seed question exists before attempting to get its answers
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
        public async Task GetAll_NoParameters_ReturnsAllQuizAnswers()
        {
            // Act
            var response = await _client.GetAsync("/api/QuizAnswer");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<List<QuizAnswerDto>>>();
            Assert.True(result!.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.NotEmpty(result.Data);
        }

        [Fact]
        public async Task GetAll_ByQuestionId_ReturnsFilteredQuizAnswers()
        {
            // Act
            var response = await _client.GetAsync($"/api/QuizAnswer/?questionId={_reactQuestionId}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<List<QuizAnswerDto>>>();
            Assert.True(result!.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.NotEmpty(result.Data);
            
            // All answers should be for the specified question
            Assert.All(result.Data, answer => Assert.Equal(_reactQuestionId, answer.QuestionId));
        }

        [Fact]
        public async Task GetAll_WithEmptyQuizQuestionId_ReturnsEmptyList()
        {
            // Arrange
            var emptyQuizQuestionId = new Guid("b6c4e225-d053-44f5-9dc8-66a023e84b3a");

            // Act
            var response = await _client.GetAsync($"/api/QuizAnswer/?questionId={emptyQuizQuestionId}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<List<QuizAnswerDto>>>();
            Assert.True(result!.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Empty(result.Data);
        }
        
        [Fact]
        public async Task GetAll_InvalidQuestionId_ReturnsBadRequest()
        {
            // Act
            var response = await _client.GetAsync($"/api/QuizAnswer/?questionId=invalid-guid");

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
            Assert.False(result!.IsSuccess);
            Assert.Contains("validation errors", result.Message.ToLower());
        }
        [Fact]
        public async Task GetAll_NotFoundQuestionId_ReturnsNotFound()
        {
            // Arrange
            var nonExistentId = Guid.NewGuid();

            // Act
            var response = await _client.GetAsync($"/api/QuizAnswer/?questionId={nonExistentId}");
            

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
            Assert.False(result!.IsSuccess);
            Assert.Contains("not found", result.Message.ToLower());
        }

    }
}