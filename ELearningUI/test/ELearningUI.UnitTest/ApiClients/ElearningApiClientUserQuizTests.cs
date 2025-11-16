using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ELearningUI.UnitTest.TestUtils;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using WebApp.ApiClients;
using WebApp.DTOs.UserQuiz;
using WebApp.Exceptions.ApiClient;
using WireMock.Server;
using Xunit;

namespace ELearningUI.UnitTest.ApiClients
{
    [TestCaseOrderer("ELearningUI.UnitTest.TestUtils.SequentialOrderer", "ELearningUI.UnitTest")]
    [Collection("WireMock Collection")]
    public class ELearningApiClientUserQuizTests
    {
        private readonly HttpClient _httpClient;
        private readonly WireMockServer _server;
        private readonly ELearningApiClient _client;

        public ELearningApiClientUserQuizTests(WireMockFixture fixture)
        {
            _server = fixture.Server;
            _httpClient = new HttpClient { BaseAddress = new Uri(_server.Url!) };

            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string>
                {
                    { "Api:Mock:Enable", "true" },
                    { "Api:Mock:Port", "1025" }
                })
                .Build();

            _client = new ELearningApiClient(_httpClient, config);
        }


        #region GetUserQuizResult
        [Fact]
        public async Task GetUserQuizResult_WithValidId_ReturnsQuizResultDetails()
        {
            // Arrange
            var userQuizId = Guid.Parse("a7b23456-c789-4def-0123-456789abcdef");

            var expectedDto = new UserQuizResultDto
            {
                UserQuizId = userQuizId,
                QuizId = Guid.Parse("bf4347b7-e502-4162-95d4-97d203cbdd26"),
                UserId = Guid.Parse("11665566-c6ee-44e1-1ac5-08dda8b3570b"),
                Score = 75,
                TotalQuestions = 8,
                CorrectAnswers = 6,
                IsPassed = true,
                TimeSpentInSeconds = 180,
                StartedAt = DateTime.Parse("2025-06-11T07:53:13.97"),
                CompletedAt = DateTime.Parse("2025-06-11T08:03:13.97"),
                QuizQuestionResults = new List<QuizQuestionResultDto>()
            };

            // Setup mock response for GET UserQuiz/{userQuizId}
            _server
                .Given(WireMock.RequestBuilders.Request.Create()
                    .WithPath($"/UserQuiz/{userQuizId}")
                    .UsingGet())
                .RespondWith(WireMock.ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithHeader("Content-Type", "application/json")
                    .WithBody(@"{
                ""data"": {
                    ""userQuizId"": ""a7b23456-c789-4def-0123-456789abcdef"",
                    ""quizId"": ""bf4347b7-e502-4162-95d4-97d203cbdd26"",
                    ""userId"": ""11665566-c6ee-44e1-1ac5-08dda8b3570b"",
                    ""score"": 75,
                    ""totalQuestions"": 8,
                    ""correctAnswers"": 6,
                    ""isPassed"": true,
                    ""timeSpentInSeconds"": 180,
                    ""startedAt"": ""2025-06-11T07:53:13.97"",
                    ""completedAt"": ""2025-06-11T08:03:13.97"",
                    ""quizQuestionResults"": [
                        {
                            ""questionId"": ""c1111111-2222-3333-4444-555555555555"",
                            ""quizId"": ""bf4347b7-e502-4162-95d4-97d203cbdd26"",
                            ""question"": ""What is the purpose of the __init__ method?"",
                            ""points"": 10,
                            ""quizAnswers"": [
                                {
                                    ""answerId"": ""d1111111-2222-3333-4444-555555555555"",
                                    ""questionId"": ""c1111111-2222-3333-4444-555555555555"",
                                    ""answerText"": ""It initializes a class instance"",
                                    ""isCorrect"": true,
                                    ""isSelected"": true
                                }
                            ]
                        }
                    ]
                },
                ""isSuccess"": true,
                ""message"": ""User quiz result retrieved successfully"",
                ""statusCode"": 200
            }"));

            // Act
            var result = await _client.GetUserQuizResult(userQuizId);

            // Assert
            result.Should().BeEquivalentTo(expectedDto,
                options => options.Excluding(x => x.QuizQuestionResults));

            // Additional assertions for complex properties
            Assert.NotEmpty(result.QuizQuestionResults);
            var question = result.QuizQuestionResults.First();
            Assert.NotEmpty(question.QuizAnswers);
        }

        [Fact]
        public async Task GetUserQuizResult_WithInvalidId_ThrowsApiNotFoundException()
        {
            // Arrange
            var invalidUserQuizId = Guid.Parse("00000000-0000-0000-0000-000000000001");

            // Act & Assert
            await Assert.ThrowsAsync<ApiNotFoundException>(
                async () => await _client.GetUserQuizResult(invalidUserQuizId)
            );
        }
        #endregion
        #region GetLatestUserQuiz
        [Fact]
        public async Task GetLatestUserQuiz_WithValidQuizId_ReturnsLatestAttempt()
        {
            // Arrange
            var quizId = Guid.Parse("bf4347b7-e502-4162-95d4-97d203cbdd26");

            // Setup specific mock response with exact URL matching
            _server
                .Given(WireMock.RequestBuilders.Request.Create()
                    .WithPath("/UserQuiz/")
                    .WithParam("quizId", quizId.ToString())
                    .WithParam("latestAttempt", "true")
                    .UsingGet())
                .RespondWith(WireMock.ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithHeader("Content-Type", "application/json")
                    .WithBody("{\"data\":[{\"id\":\"a7b23456-c789-4def-0123-456789abcdef\",\"userId\":\"11665566-c6ee-44e1-1ac5-08dda8b3570b\",\"quizId\":\"bf4347b7-e502-4162-95d4-97d203cbdd26\",\"score\":75,\"correctAnswers\":6,\"isPassed\":true,\"timeSpentInSeconds\":180,\"startedAt\":\"2025-06-11T07:53:13.97\",\"completedAt\":\"2025-06-11T08:03:13.97\"},{\"id\":\"b8c94f58-2e3b-5c4d-0e1f-607080901a2b\",\"userId\":\"11665566-c6ee-44e1-1ac5-08dda8b3570b\",\"quizId\":\"bf4347b7-e502-4162-95d4-97d203cbdd26\",\"score\":60,\"correctAnswers\":5,\"isPassed\":false,\"timeSpentInSeconds\":210,\"startedAt\":\"2025-06-10T15:30:22.33\",\"completedAt\":\"2025-06-10T15:40:15.78\"}],\"isSuccess\":true,\"message\":\"Latest quiz attempts retrieved successfully\",\"statusCode\":200,\"errors\":null,\"timestamp\":\"2025-06-22T12:00:00Z\"}"));

            // Act
            var result = await _client.GetLatestUserQuiz(quizId);

            // Assert
            Assert.NotNull(result);
            Assert.NotEmpty(result);
            Assert.Equal(2, result.Count);

            // Check specific properties of the first item
            var firstQuiz = result[0];
            Assert.Equal(Guid.Parse("a7b23456-c789-4def-0123-456789abcdef"), firstQuiz.Id);
            Assert.Equal(75, firstQuiz.Score);
            Assert.True(firstQuiz.IsPassed);

            // Verify ordering
            Assert.True(result[0].StartedAt >= result[1].StartedAt,
                "Results should be ordered by StartedAt in descending order");
        }

        [Fact]
        public async Task GetLatestUserQuiz_WithNoAttempts_ReturnsEmptyList()
        {
            // Arrange
            var unusedQuizId = Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffffffff");

            // Setup specific mock response with exact URL matching
            _server
                .Given(WireMock.RequestBuilders.Request.Create()
                    .WithPath("/UserQuiz/")
                    .WithParam("quizId", unusedQuizId.ToString())
                    .WithParam("latestAttempt", "true")
                    .UsingGet())
                .RespondWith(WireMock.ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithHeader("Content-Type", "application/json")
                    .WithBody("{\"data\":[],\"isSuccess\":true,\"message\":\"No quiz attempts found.\",\"statusCode\":200,\"errors\":null,\"timestamp\":\"2025-06-22T12:00:00Z\"}"));

            // Act
            var result = await _client.GetLatestUserQuiz(unusedQuizId);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }
        #endregion
        #region StartTakingQuiz
        [Fact]
        public async Task StartTakingQuiz_WithValidQuizId_ReturnsUserQuizStartInfo()
        {
            // Arrange
            var quizId = Guid.Parse("bf4347b7-e502-4162-95d4-97d203cbdd26");
            var createDto = new CreateUserQuizDto { QuizId = quizId };

            var expectedDto = new UserQuizStartDto
            {
                QuizId = quizId,
                UserQuizId = Guid.Parse("a7b23456-c789-4def-0123-456789abcdef"),
                StartedAt = DateTime.Parse("2025-06-11T07:53:13.97")
            };

            // Clear any previous mocks and set up a proper response
            _server.Reset();
            _server
                .Given(WireMock.RequestBuilders.Request.Create()
                    .WithPath("/UserQuiz/start")
                    .UsingPost()
                    .WithBody(body => body.Contains(quizId.ToString())))
                .RespondWith(WireMock.ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithHeader("Content-Type", "application/json")
                    .WithBody(@"{
                        ""data"": {
                            ""quizId"": ""bf4347b7-e502-4162-95d4-97d203cbdd26"",
                            ""userQuizId"": ""a7b23456-c789-4def-0123-456789abcdef"",
                            ""startedAt"": ""2025-06-11T07:53:13.97""
                        },
                        ""isSuccess"": true,
                        ""message"": ""Quiz started successfully"",
                        ""statusCode"": 200
                    }"));

            // Act
            var result = await _client.StartTakingQuiz(createDto);

            // Assert
            result.Should().BeEquivalentTo(expectedDto);
        }
        [Fact]
        public async Task StartTakingQuiz_WithInvalidQuizId_ThrowsApiBadRequestException()
        {
            // Arrange
            var createDto = new CreateUserQuizDto
            {
                QuizId = Guid.Parse("00000000-0000-0000-0000-000000000001")
            };

            // Clear any previous rules and set up an exact match for this test
            _server.Reset();
            _server
                .Given(WireMock.RequestBuilders.Request.Create()
                    .WithPath("/UserQuiz/start")
                    .UsingPost()
                    .WithBody(body => body.Contains("00000000-0000-0000-0000-000000000001")))
                .RespondWith(WireMock.ResponseBuilders.Response.Create()
                    .WithStatusCode(400)
                    .WithHeader("Content-Type", "application/json")
                    .WithBody(@"{
                ""message"": ""Invalid quiz ID"",
                ""isSuccess"": false,
                ""statusCode"": 400,
                ""errors"": {
                    ""general"": [""Quiz with ID 00000000-0000-0000-0000-000000000001 was not found""]
                }
            }"));

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ApiBadRequestException>(
                async () => await _client.StartTakingQuiz(createDto)
            );

            // Additional assertion to verify the exception message
            Assert.Contains("Invalid quiz ID", exception.Message);
        }
        #endregion
        #region SubmitQuiz
        [Fact]
        public async Task SubmitQuiz_WithValidUserQuizId_ReturnsQuizResults()
        {
            // Arrange
            var userQuizId = Guid.Parse("a7b23456-c789-4def-0123-456789abcdef");
            var submitDto = new UserQuizSubmissionDto
            {
                UserQuizId = userQuizId,
                TimeSpentInSeconds = 180,
                Answers = new List<QuizAnswerSubmissionDto>
        {
            new() {
                QuestionId = Guid.Parse("c1111111-2222-3333-4444-555555555555"),
                SelectedAnswerId = Guid.Parse("d1111111-2222-3333-4444-555555555555")
            }
        }
            };

            // Clear any previous rules and set up an exact match
            _server.Reset();
            _server
                .Given(WireMock.RequestBuilders.Request.Create()
                    .WithPath("/UserQuiz/submit")
                    .UsingPost())
                .RespondWith(WireMock.ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithHeader("Content-Type", "application/json")
                    .WithBody(@"{
                ""data"": {
                    ""userQuizId"": ""a7b23456-c789-4def-0123-456789abcdef"",
                    ""quizId"": ""bf4347b7-e502-4162-95d4-97d203cbdd26"",
                    ""userId"": ""11665566-c6ee-44e1-1ac5-08dda8b3570b"",
                    ""score"": 75,
                    ""totalQuestions"": 8,
                    ""correctAnswers"": 6,
                    ""isPassed"": true,
                    ""timeSpentInSeconds"": 180,
                    ""startedAt"": ""2025-06-11T07:53:13.97"",
                    ""completedAt"": ""2025-06-11T08:03:13.97"",
                    ""quizQuestionResults"": [
                        {
                            ""questionId"": ""c1111111-2222-3333-4444-555555555555"",
                            ""quizId"": ""bf4347b7-e502-4162-95d4-97d203cbdd26"",
                            ""question"": ""What is the purpose of the __init__ method?"",
                            ""points"": 10,
                            ""quizAnswers"": [
                                {
                                    ""answerId"": ""d1111111-2222-3333-4444-555555555555"",
                                    ""questionId"": ""c1111111-2222-3333-4444-555555555555"",
                                    ""answerText"": ""It initializes a class instance"",
                                    ""isCorrect"": true,
                                    ""isSelected"": true
                                }
                            ]
                        }
                    ]
                },
                ""isSuccess"": true,
                ""message"": ""Quiz submitted successfully"",
                ""statusCode"": 200
            }"));

            // Act
            var result = await _client.SubmitQuiz(submitDto);

            // Assert - Use the expected data from the mock response
            Assert.NotNull(result);
            Assert.Equal(userQuizId, result.UserQuizId);
            Assert.Equal(Guid.Parse("bf4347b7-e502-4162-95d4-97d203cbdd26"), result.QuizId);
            Assert.Equal(Guid.Parse("11665566-c6ee-44e1-1ac5-08dda8b3570b"), result.UserId);
            Assert.Equal(75, result.Score);
            Assert.Equal(8, result.TotalQuestions);
            Assert.Equal(6, result.CorrectAnswers);
            Assert.True(result.IsPassed);
            Assert.Equal(180, result.TimeSpentInSeconds);

            // Verify question results
            Assert.NotEmpty(result.QuizQuestionResults);
            var question = result.QuizQuestionResults.First();
            Assert.Equal(Guid.Parse("c1111111-2222-3333-4444-555555555555"), question.QuestionId);
            Assert.Equal("What is the purpose of the __init__ method?", question.Question);
            Assert.Equal(10, question.Points);

            Assert.NotEmpty(question.QuizAnswers);
            var answer = question.QuizAnswers.First();
            Assert.Equal(Guid.Parse("d1111111-2222-3333-4444-555555555555"), answer.AnswerId);
            Assert.Equal("It initializes a class instance", answer.AnswerText);
            Assert.True(answer.IsCorrect);
            Assert.True(answer.IsSelected);
        }

        [Fact]
        public async Task SubmitQuiz_WithInvalidUserQuizId_ThrowsApiBadRequestException()
        {
            // Arrange
            var submitDto = new UserQuizSubmissionDto
            {
                UserQuizId = Guid.Parse("00000000-0000-0000-0000-000000000001"),
                TimeSpentInSeconds = 180,
                Answers = new List<QuizAnswerSubmissionDto>
        {
            new() {
                QuestionId = Guid.Parse("c1111111-2222-3333-4444-555555555555"),
                SelectedAnswerId = Guid.Parse("d1111111-2222-3333-4444-555555555555")
            }
        }
            };

            // Clear any previous rules and set up an exact match for this test
            _server.Reset();
            _server
                .Given(WireMock.RequestBuilders.Request.Create()
                    .WithPath("/UserQuiz/submit")
                    .UsingPost()
                    .WithBody(body => body.Contains("00000000-0000-0000-0000-000000000001")))
                .RespondWith(WireMock.ResponseBuilders.Response.Create()
                    .WithStatusCode(400)
                    .WithHeader("Content-Type", "application/json")
                    .WithBody(@"{
                ""data"": null,
                ""message"": ""Invalid user quiz ID"",
                ""isSuccess"": false,
                ""statusCode"": 400,
                ""errors"": {
                    ""general"": [""UserQuiz with ID 00000000-0000-0000-0000-000000000001 was not found""]
                }
            }"));

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ApiBadRequestException>(
                async () => await _client.SubmitQuiz(submitDto)
            );

            // Verify exception contains expected content
            Assert.Contains("Invalid user quiz ID", exception.Message);
        }
        #endregion

    }
}