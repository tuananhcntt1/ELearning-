using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Application.DTOs.Quiz;
using ELearningAPI.Application.DTOs.QuizQuestion;
using ELearningAPI.Application.Response;
using ELearningAPI.IntegrationTest.Fixtures;
using FluentAssertions;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.Quiz
{
    [Collection("Seeded DB Collection")]
    public class UpdateQuizTests
    {
        private readonly HttpClient _client;
        private readonly TestDatabaseFixture _fixture;
        private string apiURL = "/api/Quiz";

        public UpdateQuizTests(TestDatabaseFixture fixture)
        {
            _fixture = fixture;
            _client = fixture.Client;
        }

        [Fact]
        public async Task UpdateQuiz_ValidDto_ReturnsUpdatedQuiz()
        {
            // Arrange
            await _fixture.ResetDatabaseAsync();
            var updateQuizDto = new UpdateQuizWithDetailsDto
            {
                Id = Guid.Parse("60ef150b-7052-47dc-b028-922f0ea1a79e"),
                Title = "C# Fundamentals Quiz",
                Description = "This quiz tests your understanding of basic C# concepts.",
                TimeLimit = 20,
                PassingScore = 70,
            };

            var authResult = await _fixture.GetAuthResponseAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                "Bearer",
                authResult.AccessToken
            );
            apiURL = apiURL + $"/{updateQuizDto.Id}";
            // Act
            var response = await _client.PutAsJsonAsync(apiURL, updateQuizDto);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<QuizDto>>();
            result.Should().NotBeNull();
            result!.Data.Should().NotBeNull();
            result.Data.Title.Should().Be("C# Fundamentals Quiz");
        }

        [Fact]
        public async Task UpdateQuiz_ValidDtoWrongIdInPath_ReturnsIdMismatch()
        {
            // Arrange
            await _fixture.ResetDatabaseAsync();
            var updateQuizDto = new UpdateQuizWithDetailsDto
            {
                Id = Guid.Parse("60ef150b-7052-47dc-b028-922f0ea1a79e"),
                Title = "C# Fundamentals Quiz",
                Description = "This quiz tests your understanding of basic C# concepts.",
                TimeLimit = 20,
                PassingScore = 70,
            };

            var mockId = Guid.Parse("60ef150b-7052-47dc-b028-922f0ea1a79f");
            var authResult = await _fixture.GetAuthResponseAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                "Bearer",
                authResult.AccessToken
            );
            apiURL = apiURL + $"/{mockId}";
            // Act
            var response = await _client.PutAsJsonAsync(apiURL, updateQuizDto);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<QuizDto>>();
            result.Should().NotBeNull();
            result.Message.Should().Be("Id mismatch");
        }

        [Fact]
        public async Task UpdateQuiz_TimeLimitZero_ReturnsBadRequest()
        {
            await _fixture.ResetDatabaseAsync();
            var dto = new UpdateQuizWithDetailsDto
            {
                Id = Guid.Parse("60ef150b-7052-47dc-b028-922f0ea1a79e"),
                Title = "Zero Time Quiz",
                Description = "Invalid time limit",
                TimeLimit = 0,
                PassingScore = 60,
            };

            var auth = await _fixture.GetAuthResponseAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                "Bearer",
                auth.AccessToken
            );
            apiURL = apiURL + $"/{dto.Id}";
            // Act
            var response = await _client.PutAsJsonAsync(apiURL, dto);

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task UpdateQuiz_NegativePassingScore_ReturnsBadRequest()
        {
            await _fixture.ResetDatabaseAsync();
            var dto = new UpdateQuizWithDetailsDto
            {
                Id = Guid.Parse("60ef150b-7052-47dc-b028-922f0ea1a79e"),
                Title = "Negative Score Quiz",
                Description = "Invalid score",
                TimeLimit = 20,
                PassingScore = -5,
            };

            var auth = await _fixture.GetAuthResponseAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                "Bearer",
                auth.AccessToken
            );

            var response = await _client.PutAsJsonAsync($"/api/Quiz/{dto.Id}", dto);

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task UpdateQuiz_TitleTooShort_ReturnsBadRequest()
        {
            await _fixture.ResetDatabaseAsync();
            var dto = new UpdateQuizWithDetailsDto
            {
                Id = Guid.Parse("60ef150b-7052-47dc-b028-922f0ea1a79e"),
                Title = "Q", // Too short
                Description = "Too short title",
                TimeLimit = 20,
                PassingScore = 50,
            };

            var auth = await _fixture.GetAuthResponseAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                "Bearer",
                auth.AccessToken
            );

            var response = await _client.PutAsJsonAsync($"/api/Quiz/{dto.Id}", dto);

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }
    }
}
