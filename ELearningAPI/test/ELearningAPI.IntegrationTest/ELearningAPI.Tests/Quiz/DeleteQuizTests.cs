using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Application.DTOs.Quiz;
using ELearningAPI.Application.Response;
using ELearningAPI.IntegrationTest.Fixtures;
using System.Net.Http.Headers;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.Quiz
{
    [Collection("Seeded DB Collection")]
    public class DeleteQuizTests : IAsyncLifetime
    {
        private readonly HttpClient _client;
        private readonly TestDatabaseFixture _fixture;
        private string apiURL = "/api/Quiz";
        public DeleteQuizTests(TestDatabaseFixture fixture)
        {
            _fixture = fixture;
            _client = fixture.Client;

            var authResult = _fixture.GetAuthResponseAsync().GetAwaiter().GetResult();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authResult.AccessToken);
        }

        public async Task InitializeAsync()
        {
            await _fixture.ResetDatabaseAsync();
        }

        public Task DisposeAsync()
        {
            return Task.CompletedTask;
        }

        [Fact]
        public async Task DeleteQuizById_WhenQuizExistsAndHaveSubmission_ReturnsSuccess()
        {
            // Arrange
            var quizId = Guid.Parse("60ef150b-7052-47dc-b028-922f0ea1a79e");

            // Act
            var response = await _client.DeleteAsync(apiURL + $"/{quizId}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var content = await response.Content.ReadFromJsonAsync<ApiResponse<QuizDto>>();
            Assert.NotNull(content);
            Assert.True(content.IsSuccess);
        }

        [Fact]
        public async Task DeleteQuizById_WhenQuizExistsAndNotHaveSubmission_ReturnsOK()
        {
            // Arrange
            var quizId = Guid.Parse("23621125-045f-43f9-b991-a6cb7d6c4213");

            // Act
            var response = await _client.DeleteAsync(apiURL + $"/{quizId}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var content = await response.Content.ReadFromJsonAsync<ApiResponse<QuizDto>>();
            Assert.NotNull(content);
            Assert.True(content!.IsSuccess);
        }

        [Fact]
        public async Task DeleteQuizById_WhenQuizDoesNotExist_ReturnsNotFound()
        {
            // Arrange
            await _fixture.ResetDatabaseAsync();

            var authResult = await _fixture.GetAuthResponseAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authResult.AccessToken);

            var quizId = Guid.Parse("60EF150B-7052-47DC-B028-922F0EA1A79f");

            // Act
            var response = await _client.DeleteAsync(apiURL + $"/{quizId}");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

            var content = await response.Content.ReadFromJsonAsync<ApiResponse<QuizDto>>();
            Assert.NotNull(content);
            Assert.False(content!.IsSuccess);
        }
    }
}
