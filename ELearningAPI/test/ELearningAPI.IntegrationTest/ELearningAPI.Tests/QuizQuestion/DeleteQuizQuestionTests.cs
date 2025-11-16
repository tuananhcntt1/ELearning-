using System.Net.Http.Json;
using System.Net;
using System.Net.Http.Headers;
using ELearningAPI.Application.DTOs.QuizQuestion;
using ELearningAPI.Application.Response;
using ELearningAPI.IntegrationTest.Fixtures;
using ELearningAPI.IntegrationTest.TestInfrastructure.Auth;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.QuizQuestion
{
    [Collection("Seeded DB Collection")]
    public class DeleteQuizQuestionTests : IAsyncLifetime
    {
        private readonly HttpClient _client;
        private readonly TestDatabaseFixture _fixture;
        
        // Known quiz question ID from DataSeed.sql
        private readonly Guid _seedQuestionId = new Guid("2f8d7fae-1aa3-4f86-9db9-ff7f7f273130"); // "What is JSX in React?"

        public DeleteQuizQuestionTests(TestDatabaseFixture fixture)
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

            // Verify the seed question exists before attempting deletion
            var checkResponse = await _client.GetAsync($"/api/QuizQuestion/{_seedQuestionId}");
            if (!checkResponse.IsSuccessStatusCode)
            {
                throw new Exception("Seed data quiz question not found. Check if seed data was loaded correctly.");
            }
        }

        public Task DisposeAsync()
        {
            return Task.CompletedTask;
        }

        [Fact]
        public async Task Delete_ValidIdAndHasSubmission_ReturnsSuccess()
        {
            // Act - Delete using seed data ID
            var response = await _client.DeleteAsync($"/api/QuizQuestion/{_seedQuestionId}");

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            
            var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
            Assert.False(result!.IsSuccess);
            Assert.Equal("Cannot delete a quiz question that has submissions.", result.Message);

            // Verify question is actually deleted
            var getResponse = await _client.GetAsync($"/api/QuizQuestion/{_seedQuestionId}");
            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        }

        [Fact]
        public async Task Delete_ValidIdAndNotHasSubmission_ReturnsSuccess()
        {
            // Act - Delete using seed data ID
            var response = await _client.DeleteAsync($"/api/QuizQuestion/012b3b1d-fa11-4ecc-b16b-273bcf254056");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
            Assert.True(result!.IsSuccess);
            Assert.Equal("Quiz question deleted successfully", result.Message);

            // Verify question is actually deleted
            var getResponse = await _client.GetAsync($"/api/QuizQuestion/012b3b1d-fa11-4ecc-b16b-273bcf254056");
            Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
        }

        [Fact]
        public async Task Delete_InvalidId_ReturnsNotFound()
        {
            // Arrange - use a non-existent ID
            var nonExistentId = Guid.NewGuid();

            // Act
            var response = await _client.DeleteAsync($"/api/QuizQuestion/{nonExistentId}");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
            Assert.False(result!.IsSuccess);
            Assert.Contains("not found", result.Message.ToLower());
        }

        [Fact]
        public async Task Delete_AlreadyDeletedQuestion_ReturnsNotFound()
        {
            // Delete the question first
            var res = await _client.DeleteAsync($"/api/QuizQuestion/012b3b1d-fa11-4ecc-b16b-273bcf254056");

            // Act - Try to delete again
            var secondDeleteResponse = await _client.DeleteAsync($"/api/QuizQuestion/012b3b1d-fa11-4ecc-b16b-273bcf254056");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, secondDeleteResponse.StatusCode);

            var result = await secondDeleteResponse.Content.ReadFromJsonAsync<ApiResponse>();
            Assert.False(result!.IsSuccess);
            Assert.Contains("not found", result.Message.ToLower());
        }
    }
}