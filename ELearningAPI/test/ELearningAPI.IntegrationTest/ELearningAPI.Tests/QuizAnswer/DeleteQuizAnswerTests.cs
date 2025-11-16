using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using ELearningAPI.Application.Response;
using ELearningAPI.IntegrationTest.Fixtures;
using ELearningAPI.IntegrationTest.TestInfrastructure.Auth;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.QuizAnswer
{
    [Collection("Seeded DB Collection")]
    public class DeleteQuizAnswerTests : IAsyncLifetime
    {
        private readonly HttpClient _client;
        private readonly TestDatabaseFixture _fixture;

        // Known answer ID from DataSeed.sql
        private readonly Guid _seedAnswerId = new Guid("644e806f-ec92-4996-8141-793519d1ce16"); // Using a known answer ID from seed data
        private readonly Guid _seedAnswerIdNotHasSubmission = new Guid("c2326bfa-82dc-46d7-9cdb-08604baaba52"); // Using a known answer ID from seed data


        public DeleteQuizAnswerTests(TestDatabaseFixture fixture)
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

            
            // Verify the seed answer exists before attempting to delete it
            var checkResponse = await _client.GetAsync($"/api/QuizAnswer/{_seedAnswerId}");
            if (!checkResponse.IsSuccessStatusCode)
            {
                throw new Exception($"Seed data quiz answer not found: {_seedAnswerId}. Check if seed data was loaded correctly.");
            }
        }

        public Task DisposeAsync()
        {
            return Task.CompletedTask;
        }

        [Fact]
        public async Task Delete_ValidIdAndNotHasSubmission_ReturnsSuccess()
        {
            // Act
            var response = await _client.DeleteAsync($"/api/QuizAnswer/{_seedAnswerIdNotHasSubmission}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
            Assert.True(result!.IsSuccess);

            // Verify the answer is actually deleted
            var getResponse = await _client.GetAsync($"/api/QuizAnswer/{_seedAnswerIdNotHasSubmission}");
            Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
        }

        [Fact]
        public async Task Delete_ValidIdAndHasSubmission_ReturnsBadRequest()
        {
            // Act
            var response = await _client.DeleteAsync($"/api/QuizAnswer/{_seedAnswerId}");

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
            Assert.False(result!.IsSuccess);

            // Verify the answer is actually deleted
            var getResponse = await _client.GetAsync($"/api/QuizAnswer/{_seedAnswerId}");
            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        }

        [Fact]
        public async Task Delete_NonExistentId_ReturnsNotFound()
        {
            // Arrange
            var nonExistentId = Guid.NewGuid();

            // Act
            var response = await _client.DeleteAsync($"/api/QuizAnswer/{nonExistentId}");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
            Assert.False(result!.IsSuccess);
            Assert.Contains("not found", result.Message.ToLower());
        }

        [Fact]
        public async Task Delete_AlreadyDeletedAnswer_ReturnsNotFound()
        {
            // First delete the answer
            await _client.DeleteAsync($"/api/QuizAnswer/{_seedAnswerIdNotHasSubmission}");

            // Act - try to delete it again
            var secondDeleteResponse = await _client.DeleteAsync($"/api/QuizAnswer/{_seedAnswerIdNotHasSubmission}");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, secondDeleteResponse.StatusCode);

            var result = await secondDeleteResponse.Content.ReadFromJsonAsync<ApiResponse>();
            Assert.False(result!.IsSuccess);
            Assert.Contains("not found", result.Message.ToLower());

            // Clean up - reset database at end of test
            await _fixture.ResetDatabaseAsync();
        }

        [Fact]
        public async Task Delete_InvalidId_ReturnsBadRequest()
        {
            // Act
            var response = await _client.DeleteAsync("/api/QuizAnswer/not-a-guid");

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

            // Clean up - reset database at end of test
            await _fixture.ResetDatabaseAsync();
        }
    }
}
