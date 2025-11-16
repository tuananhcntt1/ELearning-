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
    public class GetByIdQuizAnswerTests : IAsyncLifetime
    {
        private readonly HttpClient _client;
        private readonly TestDatabaseFixture _fixture;
        
        // Known question and answer IDs from DataSeed.sql
        private readonly Guid _reactQuestionId = new Guid("2f8d7fae-1aa3-4f86-9db9-ff7f7f273130"); // "What is JSX in React?"
        private readonly Guid _reactAnswerId = new Guid("44bdc8dd-0043-4240-ae0c-4cb6f6ff3dfb"); // Using a known answer ID from seed data
        
        public GetByIdQuizAnswerTests(TestDatabaseFixture fixture)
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
            
            // Verify the seed answer exists before attempting to retrieve it
            var response = await _client.GetAsync($"/api/QuizAnswer/{_reactAnswerId}");
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Seed data quiz answer not found: {_reactAnswerId}. Check if seed data was loaded correctly.");
            }
        }

        public Task DisposeAsync()
        {
            return Task.CompletedTask;
        }

        [Fact]
        public async Task GetById_ValidId_ReturnsQuizAnswer()
        {
            // Act
            var response = await _client.GetAsync($"/api/QuizAnswer/{_reactAnswerId}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<QuizAnswerDto>>();
            Assert.True(result!.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Equal(_reactAnswerId, result.Data.Id);
            Assert.Equal(_reactQuestionId, result.Data.QuestionId);
            Assert.NotEmpty(result.Data.AnswerText);
            Assert.Contains("A syntax extension for JavaScript", result.Data.AnswerText); // Expected content based on seed data
            
            // Clean up - reset database at end of test
            await _fixture.ResetDatabaseAsync();
        }

        [Fact]
        public async Task GetById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            var nonExistentId = Guid.NewGuid();

            // Act
            var response = await _client.GetAsync($"/api/QuizAnswer/{nonExistentId}");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
            Assert.False(result!.IsSuccess);
            Assert.Contains("not found", result.Message.ToLower());

            // Clean up - reset database at end of test
            await _fixture.ResetDatabaseAsync();
        }

        [Fact]
        public async Task GetById_MalformedId_ReturnsBadRequest()
        {
            // Act
            var response = await _client.GetAsync("/api/QuizAnswer/not-a-guid");

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

            // Clean up - reset database at end of test
            await _fixture.ResetDatabaseAsync();
        }
    }
}
