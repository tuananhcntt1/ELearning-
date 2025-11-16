using ELearningAPI.Application.DTOs.Quiz;
using ELearningAPI.Application.DTOs.QuizAnswer;
using ELearningAPI.Application.DTOs.QuizQuestion;
using ELearningAPI.Application.Response;
using ELearningAPI.IntegrationTest.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.Quiz
{
    [Collection("Seeded DB Collection")]
    public class CreateQuizTests
    {
        private readonly HttpClient _client;
        private readonly TestDatabaseFixture _fixture;
        private const string apiURL = "/api/Quiz";
        public CreateQuizTests(TestDatabaseFixture fixture)
        {
            _fixture = fixture;
            _client = fixture.Client;
        }

        [Fact]
        public async Task CreateQuiz_ValidDto_ReturnsCreatedQuiz()
        {
            // Arrange
            await _fixture.ResetDatabaseAsync();
            CreateQuizAnswerForQuestionDto createQuizAnswerForQuestionDto1 = new CreateQuizAnswerForQuestionDto()
            {
                AnswerText = "2",
                IsCorrect = true
            };
            CreateQuizAnswerForQuestionDto createQuizAnswerForQuestionDto2 = new CreateQuizAnswerForQuestionDto()
            {
                AnswerText = "3",
                IsCorrect = false
            };
            List<CreateQuizAnswerForQuestionDto> createQuizAnswerForQuestionDtos = new List<CreateQuizAnswerForQuestionDto> { createQuizAnswerForQuestionDto1, createQuizAnswerForQuestionDto2 };
            CreateQuizQuestionForQuizDto createQuizQuestionForQuizDto = new CreateQuizQuestionForQuizDto()
            {
                Points = 3,
                Question = "1 + 1 = ?",
                QuizAnswers = createQuizAnswerForQuestionDtos
            };
            List<CreateQuizQuestionForQuizDto> createQuizQuestionForQuizDtos = new List<CreateQuizQuestionForQuizDto>()
            {
                createQuizQuestionForQuizDto
            };
            var createQuizDto = new CreateQuizWithDetailsDto
            {
                Title = "C# Fundamentals Quiz",
                Description = "This quiz tests your understanding of basic C# concepts.",
                TimeLimit = 20,
                PassingScore = 70,
                SectionId = Guid.Parse("f1d26cbc-189a-4b2b-8c3a-4a1824d609a6"),
                QuizQuestions = createQuizQuestionForQuizDtos
            };

            var authResult = await _fixture.GetAuthResponseAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authResult.AccessToken);

            // Act
            var response = await _client.PostAsJsonAsync(apiURL, createQuizDto);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<QuizDto>>();
            result.Should().NotBeNull();
            result!.Data.Should().NotBeNull();
            result.Data.Title.Should().Be("C# Fundamentals Quiz");
        }

        [Fact]
        public async Task CreateQuiz_TimeLimitZero_ReturnsBadRequest()
        {
            await _fixture.ResetDatabaseAsync();
            var dto = new CreateQuizDto
            {
                Title = "Zero Time Quiz",
                Description = "Invalid time limit",
                TimeLimit = 0,
                PassingScore = 60,
                SectionId = Guid.Parse("f1d26cbc-189a-4b2b-8c3a-4a1824d609a6")
            };

            var auth = await _fixture.GetAuthResponseAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.AccessToken);

            var response = await _client.PostAsJsonAsync(apiURL, dto);

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task CreateQuiz_NegativePassingScore_ReturnsBadRequest()
        {
            await _fixture.ResetDatabaseAsync();
            var dto = new CreateQuizWithDetailsDto
            {
                Title = "Negative Score Quiz",
                Description = "Invalid score",
                TimeLimit = 10,
                PassingScore = -5,  // Invalid
                SectionId = Guid.Parse("f1d26cbc-189a-4b2b-8c3a-4a1824d609a6")
            };

            var auth = await _fixture.GetAuthResponseAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.AccessToken);

            var response = await _client.PostAsJsonAsync(apiURL, dto);

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task CreateQuiz_InvalidSectionId_ReturnsNotFound()
        {
            await _fixture.ResetDatabaseAsync();
            var dto = new CreateQuizDto
            {
                Title = "Section Test Quiz",
                Description = "Should fail due to bad section ID",
                TimeLimit = 10,
                PassingScore = 60,
                SectionId = Guid.NewGuid()  // Non-existent
            };

            var auth = await _fixture.GetAuthResponseAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.AccessToken);

            var response = await _client.PostAsJsonAsync(apiURL, dto);

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }
    }
}
