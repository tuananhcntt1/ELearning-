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
    public class UpdateQuizQuestionTests : IAsyncLifetime
    {
        private readonly HttpClient _client;
        private readonly TestDatabaseFixture _fixture;
        
        // Known quiz question IDs from DataSeed.sql
        private readonly Guid _reactQuestionId = new Guid("2f8d7fae-1aa3-4f86-9db9-ff7f7f273130"); // "What is JSX in React?"
        private Guid _reactQuizId; 

        public UpdateQuizQuestionTests(TestDatabaseFixture fixture)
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
        public async Task Update_ExistingQuestion_UpdatesSuccessfully()
        {
            // Arrange
            var originalQuestion = _reactQuizId;
            
            // Act
            var updateDto = new UpdateQuizQuestionDto
            {
                Id = _reactQuestionId,
                QuizId = _reactQuizId,
                Question = "UPDATED: What is JSX in React?",
                Points = 3
            };

            var updateResponse = await _client.PutAsJsonAsync($"/api/QuizQuestion/{_reactQuestionId}", updateDto);

            // Assert 
            Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);

            var updateResult = await updateResponse.Content.ReadFromJsonAsync<ApiResponse<QuizQuestionDto>>();
            Assert.True(updateResult!.IsSuccess);
            Assert.Equal("UPDATED: What is JSX in React?", updateResult.Data.Question);
            Assert.Equal(3, updateResult.Data.Points);

            // Verify update with GetById
            var getResponse = await _client.GetAsync($"/api/QuizQuestion/{_reactQuestionId}");
            var getResult = await getResponse.Content.ReadFromJsonAsync<ApiResponse<QuizQuestionDto>>();
            Assert.Equal("UPDATED: What is JSX in React?", getResult!.Data.Question);

            // Clean up - reset database at end of test
            await _fixture.ResetDatabaseAsync();
        }

        [Fact]
        public async Task Update_MissingQuestionText_ReturnsBadRequest()
        {
            // Arrange
            var updateDto = new UpdateQuizQuestionDto
            {
                Id = _reactQuestionId,
                QuizId = _reactQuizId,
                Question = "", // Empty question text
                Points = 5
            };

            // Act
            var updateResponse = await _client.PutAsJsonAsync($"/api/QuizQuestion/{_reactQuestionId}", updateDto);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, updateResponse.StatusCode);

            var result = await updateResponse.Content.ReadFromJsonAsync<ApiResponse>();
            Assert.False(result!.IsSuccess);
            Assert.Contains("validation", result.Message.ToLower());

            // Clean up - reset database at end of test
            await _fixture.ResetDatabaseAsync();
        }

        [Fact]
        public async Task Update_NegativePoints_ReturnsBadRequest()
        {
            // Arrange 
            var updateDto = new UpdateQuizQuestionDto
            {
                Id = _reactQuestionId,
                QuizId = _reactQuizId,
                Question = "Valid question text",
                Points = -5 // Negative points should fail validation
            };

            // Act
            var updateResponse = await _client.PutAsJsonAsync($"/api/QuizQuestion/{_reactQuestionId}", updateDto);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, updateResponse.StatusCode);

            var result = await updateResponse.Content.ReadFromJsonAsync<ApiResponse>();
            Assert.False(result!.IsSuccess);
            Assert.Contains("validation", result.Message.ToLower());

            // Clean up - reset database at end of test
            await _fixture.ResetDatabaseAsync();
        }
        
        [Fact]
        public async Task Update_InvalidId_ReturnsNotFound()
        {
            // Arrange
            var nonExistentId = Guid.NewGuid();

            var updateDto = new UpdateQuizQuestionDto 
            { 
                Id = nonExistentId,
                QuizId = _reactQuizId,
                Question = "This question doesn't exist",
                Points = 5
            };
            
            // Act
            var updateResponse = await _client.PutAsJsonAsync($"/api/QuizQuestion/{nonExistentId}", updateDto);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, updateResponse.StatusCode);

            var result = await updateResponse.Content.ReadFromJsonAsync<ApiResponse>();
            Assert.False(result!.IsSuccess);
            Assert.Contains("not found", result.Message.ToLower());

            // Clean up - reset database at end of test
            await _fixture.ResetDatabaseAsync();
        }
      

        [Fact]
        public async Task Update_InvalidQuizId_ReturnsNotFound()
        {
            // Arrange
            var invalidQuizId = Guid.NewGuid();

            var updateDto = new UpdateQuizQuestionDto 
            { 
                Id = _reactQuestionId,
                QuizId = invalidQuizId, // Non-existent quiz ID
                Question = "Valid question text",
                Points = 5
            };

            // Act
            var updateResponse = await _client.PutAsJsonAsync($"/api/QuizQuestion/{_reactQuestionId}", updateDto);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, updateResponse.StatusCode);

            var result = await updateResponse.Content.ReadFromJsonAsync<ApiResponse>();
            Assert.False(result!.IsSuccess);
            Assert.Contains("not found", result.Message.ToLower());

            // Clean up - reset database at end of test
            await _fixture.ResetDatabaseAsync();
        }
        
    }
}