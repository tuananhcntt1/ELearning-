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
    public class UpdateQuizAnswerTests : IAsyncLifetime
    {
        private readonly HttpClient _client;
        private readonly TestDatabaseFixture _fixture;
        
        // Known question and answer IDs from DataSeed.sql
        private readonly Guid _reactQuestionId = new Guid("2f8d7fae-1aa3-4f86-9db9-ff7f7f273130"); // "What is JSX in React?"
        // 2f8d7fae-1aa3-4f86-9db9-ff7f7f273130
        private readonly Guid _reactAnswerId = new Guid("44bdc8dd-0043-4240-ae0c-4cb6f6ff3dfb"); // Using a known answer ID from seed data
        private readonly Guid _reactIncorrectAnswerId = new Guid("644e806f-ec92-4996-8141-793519d1ce16"); // Using a known answer ID from seed data
        public UpdateQuizAnswerTests(TestDatabaseFixture fixture)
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
            
            // Verify the seed answer exists before attempting to update it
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
        public async Task Update_ExistingAnswer_UpdatesSuccessfully()
        {
            // Arrange
            var updateDto = new UpdateQuizAnswerDto
            {
                Id = _reactAnswerId,
                QuestionId = _reactQuestionId,
                AnswerText = "UPDATED: JavaScript XML - a syntax extension for JavaScript",
                IsCorrect = true
            };

            // Act
            var updateResponse = await _client.PutAsJsonAsync($"/api/QuizAnswer/{_reactAnswerId}", updateDto);

            // Assert 
            Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);

            var updateResult = await updateResponse.Content.ReadFromJsonAsync<ApiResponse<QuizAnswerDto>>();
            Assert.True(updateResult!.IsSuccess);
            Assert.Equal("UPDATED: JavaScript XML - a syntax extension for JavaScript", updateResult.Data.AnswerText);
            Assert.True(updateResult.Data.IsCorrect);

            // Verify update with GetById
            var getResponse = await _client.GetAsync($"/api/QuizAnswer/{_reactAnswerId}");
            var getResult = await getResponse.Content.ReadFromJsonAsync<ApiResponse<QuizAnswerDto>>();
            Assert.Equal("UPDATED: JavaScript XML - a syntax extension for JavaScript", getResult!.Data.AnswerText);

            // Clean up - reset database at end of test
            await _fixture.ResetDatabaseAsync();
        }

        [Fact]
        public async Task Update_MissingAnswerText_ReturnsBadRequest()
        {
            // Arrange
            var updateDto = new UpdateQuizAnswerDto
            {
                Id = _reactAnswerId,
                AnswerText = "", // Empty answer text
                IsCorrect = true
            };

            // Act
            var updateResponse = await _client.PutAsJsonAsync($"/api/QuizAnswer/{_reactAnswerId}", updateDto);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, updateResponse.StatusCode);

            var result = await updateResponse.Content.ReadFromJsonAsync<ApiResponse>();
            Assert.False(result!.IsSuccess);
            Assert.Contains("validation", result.Message.ToLower());

            // Clean up - reset database at end of test
            await _fixture.ResetDatabaseAsync();
        }
        
        [Fact]
        public async Task Update_InvalidId_ReturnsBadRequest()
        {
            // Arrange
            var nonExistentId = Guid.NewGuid();

            var updateDto = new UpdateQuizAnswerDto
            { 
                Id = nonExistentId,
                AnswerText = "This answer doesn't exist",
                IsCorrect = true
            };
            
            // Act
            var updateResponse = await _client.PutAsJsonAsync($"/api/QuizAnswer/{nonExistentId}", updateDto);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, updateResponse.StatusCode);

            var result = await updateResponse.Content.ReadFromJsonAsync<ApiResponse>();
            Assert.False(result!.IsSuccess);
            Assert.Contains("not found", result.Message.ToLower());

            // Clean up - reset database at end of test
            await _fixture.ResetDatabaseAsync();
        }

        [Fact]
        public async Task Update_TooManyCorrectAnswers_ReturnsBadRequest()
        {
            // Find an incorrect answer to update
           
                var updateDto = new UpdateQuizAnswerDto
                {
                    Id = _reactIncorrectAnswerId,
                    AnswerText = "Updated to another correct answer",
                    IsCorrect = true // Try to make this answer correct as well
                };

                // Act
                var updateResponse = await _client.PutAsJsonAsync($"/api/QuizAnswer/{_reactIncorrectAnswerId}", updateDto);

                // Assert
                Assert.Equal(HttpStatusCode.BadRequest, updateResponse.StatusCode);

                var result = await updateResponse.Content.ReadFromJsonAsync<ApiResponse>();
                Assert.False(result!.IsSuccess);
                Assert.Contains("correct answer", result.Message, StringComparison.OrdinalIgnoreCase);
            
            
            // Clean up - reset database at end of test
            await _fixture.ResetDatabaseAsync();
        }
    }
}
