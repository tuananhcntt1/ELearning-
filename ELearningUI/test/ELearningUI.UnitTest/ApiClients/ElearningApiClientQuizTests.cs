// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;
// using ELearningUI.UnitTest.TestUtils;
// using FluentAssertions;
// using Microsoft.Extensions.Configuration;
// using WebApp.ApiClients;
// using WebApp.DTOs.Quiz;
// using WebApp.DTOs.QuizQuestion;
// using WebApp.DTOs.QuizAnswer;
// using WebApp.Exceptions.ApiClient;
// using WireMock.Server;
// using Xunit;
//
// namespace ELearningUI.UnitTest.ApiClients
// {
//     [TestCaseOrderer("ELearningUI.UnitTest.TestUtils.SequentialOrderer", "ELearningUI.UnitTest")]
//     [Collection("WireMock Collection")]
//     public class ELearningApiClientQuizTests
//     {
//         private readonly HttpClient _httpClient;
//         private readonly WireMockServer _server;
//         private readonly ELearningApiClient _client;
//
//         public ELearningApiClientQuizTests(WireMockFixture fixture)
//         {
//             _server = fixture.Server;
//             _httpClient = new HttpClient { BaseAddress = new Uri(_server.Url!) };
//
//             var config = new ConfigurationBuilder()
//                 .AddInMemoryCollection(new Dictionary<string, string>
//                 {
//                     { "Api:Mock:Enable", "true" },
//                     { "Api:Mock:Port", "1025" }
//                 })
//                 .Build();
//
//             _client = new ELearningApiClient(_httpClient, config);
//         }
//
//
//         #region GetQuiz
//         [Fact]
//         public async Task GetQuiz_WithValidId_ReturnsQuizDetails()
//         {
//             // Arrange
//             var quizId = Guid.Parse("bf4347b7-e502-4162-95d4-97d203cbdd26");
//
//             // Expected quiz data based on details.json mock file
//             var expectedQuizDto = new QuizDto
//             {
//                 Id = quizId,
//                 Title = "Python Basics Assessment",
//                 Description = "Evaluate your understanding of Python syntax, variables, and control structures",
//                 TimeLimit = 20,
//                 TotalQuestion = 8,
//                 PassingScore = 75,
//                 TotalPoints = 100,
//                 SectionId = Guid.Parse("d768f8fc-ca33-412f-9dea-2b7e9889f379"),
//                 CreatedDate = DateTime.Parse("2025-06-11T07:53:13.97"),
//                 CreatedBy = Guid.Parse("11665566-c6ee-44e1-1ac5-08dda8b3570b"),
//                 LastModified = DateTime.Parse("2025-06-11T07:53:13.97"),
//                 LastModifiedBy = Guid.Parse("11665566-c6ee-44e1-1ac5-08dda8b3570b"),
//                 QuizQuestions = new List<QuizQuestionDto>()
//             };
//
//             // Expected question data (first question in the quiz)
//             var expectedFirstQuestion = new QuizQuestionDto
//             {
//                 Id = Guid.Parse("dc15bf5f-0d56-42d7-8526-057fd0a5b643"),
//                 QuizId = quizId,
//                 Question = "What is the purpose of the __init__ method?",
//                 Points = 12
//             };
//
//             // Act
//             var result = await _client.GetQuiz(quizId);
//
//             // Assert
//             // Verify quiz metadata
//             result.Should().BeEquivalentTo(expectedQuizDto,
//                 options => options.Excluding(x => x.QuizQuestions));
//
//             // Verify questions collection
//             Assert.NotNull(result.QuizQuestions);
//             Assert.NotEmpty(result.QuizQuestions);
//
//             // Verify first question content
//             var firstQuestion = result.QuizQuestions.First();
//             firstQuestion.Should().BeEquivalentTo(expectedFirstQuestion,
//                 options => options.Excluding(q => q.QuizAnswers));
//
//             // Verify question answers
//             Assert.NotNull(firstQuestion.QuizAnswers);
//             Assert.NotEmpty(firstQuestion.QuizAnswers);
//             Assert.Equal(2, firstQuestion.QuizAnswers.Count);
//
//             // Verify correct answer is present
//             var correctAnswer = firstQuestion.QuizAnswers.FirstOrDefault(a => a.IsCorrect);
//             Assert.NotNull(correctAnswer);
//             Assert.Equal("It initializes a class instance", correctAnswer.AnswerText);
//         }
//
//         [Fact]
//         public async Task GetQuiz_WithInvalidId_ThrowsApiNotFoundException()
//         {
//             // Arrange
//             var invalidQuizId = Guid.Parse("00000000-0000-0000-0000-000000000001");
//
//             // Act & Assert
//             var exception = await Assert.ThrowsAsync<ApiNotFoundException>(
//                 async () => await _client.GetQuiz(invalidQuizId)
//             );
//
//             // Verify exception contains appropriate message
//             Assert.Contains("Quiz not found", exception.Message, StringComparison.OrdinalIgnoreCase);
//         }
//         #endregion
//
//         #region CreateQuiz
//         [Fact]
//         public async Task CreateQuiz_ShouldReturnQuizDto_WhenSuccess()
//         {
//             // Arrange
//             var request = new CreateQuizWithDetailsDto
//             {
//                 Title = "JavaScript Fundamentals Quiz",
//                 Description = "Test your knowledge of JavaScript basics",
//                 TimeLimit = 45,
//                 PassingScore = 0,
//                 SectionId = Guid.Parse("e78cca61-5510-48a5-8f44-3ebc76c58081"),
//                 QuizQuestions = new List<CreateQuizQuestionForQuizDto>
//                 {
//                     new CreateQuizQuestionForQuizDto
//                     {
//                         Question = "What is the correct way to declare a variable in JavaScript?",
//                         Points = 10,
//                         QuizAnswers = new List<CreateQuizAnswerForQuestionDto>
//                         {
//                             new() { AnswerText = "var myVar;", IsCorrect = true },
//                             new() { AnswerText = "variable myVar;", IsCorrect = false }
//                         }
//                     }
//                 }
//             };
//
//             // Act
//             var result = await _client.CreateQuiz(request);
//
//             // Assert
//             result.Should().NotBeNull();
//             result.Title.Should().Be("JavaScript Fundamentals Quiz");
//             result.QuizQuestions.Should().HaveCount(2);
//             result.QuizQuestions.First().QuizAnswers.Should().Contain(a => a.IsCorrect);
//         }
//
//         [Fact]
//         public async Task CreateQuiz_ShouldThrowApiBadRequestException_WhenValidationFails()
//         {
//             // Arrange
//             var request = new CreateQuizWithDetailsDto
//             {
//                 Title = "", // Intentionally invalid
//                 Description = "",
//                 PassingScore = 0,
//                 SectionId = Guid.NewGuid(),
//                 QuizQuestions = new List<CreateQuizQuestionForQuizDto>()
//             };
//
//             // Act
//             Func<Task> act = async () => await _client.CreateQuiz(request);
//
//             // Assert
//             var ex = await Assert.ThrowsAsync<ApiBadRequestException>(act);
//             ex.Message.Should().Be("Validation failed");
//             ex.Errors.Should().ContainKey("Title");
//             ex.Errors.Should().ContainKey("PassingScore");
//         }
//
//         [Fact]
//         public async Task CreateQuiz_ShouldThrowApiUnauthorizedException_WhenUnauthorized()
//         {
//             // Arrange
//             var request = new CreateQuizWithDetailsDto
//             {
//                 Title = "Unauthorized Quiz",
//                 Description = "Test unauthorized case",
//                 PassingScore = 50,
//                 SectionId = Guid.NewGuid(),
//                 QuizQuestions = new List<CreateQuizQuestionForQuizDto>()
//             };
//
//             // Act
//             Func<Task> act = async () => await _client.CreateQuiz(request);
//
//             // Assert
//             await Assert.ThrowsAsync<ApiUnauthorizedException>(act);
//         }
//
//         [Fact]
//         public async Task CreateQuiz_ShouldThrowApiNotFoundException_WhenSectionNotFound()
//         {
//             // Arrange
//             var request = new CreateQuizWithDetailsDto
//             {
//                 Title = "Quiz No section found",
//                 Description = "No section found",
//                 PassingScore = 50,
//                 SectionId = Guid.NewGuid(), // Not found section ID
//                 QuizQuestions = new List<CreateQuizQuestionForQuizDto>()
//             };
//
//             // Act
//             Func<Task> act = async () => await _client.CreateQuiz(request);
//
//             // Assert
//             var ex = await Assert.ThrowsAsync<ApiNotFoundException>(act);
//             ex.Message.Should().Be("Section not found");
//         }
//         #endregion
//
//         #region DeleteQuiz
//         [Fact]
//         public async Task DeleteQuiz_WhenQuizExists_ReturnSucceed()
//         {
//             var validQuizId = Guid.Parse("194983a2-6d63-472f-acaf-08ddae4a7a28");
//             // Act
//             Func<Task> act = async () => await _client.DeleteQuiz(validQuizId);
//
//             // Assert
//             await act.Should().NotThrowAsync("because the quiz exists and the API should return 204 with isSuccess=true");
//         }
//
//         [Fact]
//         public async Task DeleteQuiz_WhenUserIsNotAuthenticated_ThrowUnauthorized()
//         {
//             var unauthorizedQuizId = Guid.Parse("22222222-2222-2222-2222-222222222222");
//             // Act
//             Func<Task> act = async () => await _client.DeleteQuiz(unauthorizedQuizId);
//
//             // Assert
//             var ex = await act.Should()
//                 .ThrowAsync<ApiUnauthorizedException>()
//                 .WithMessage("*Unauthorized*");
//
//             ex.Which.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
//         }
//
//         [Fact]
//         public async Task DeleteQuiz_WhenQuizDoesNotExist_ThrowNotFound()
//         {
//             var notFoundQuizId = Guid.Parse("11111111-1111-1111-1111-111111111111");
//             // Act
//             Func<Task> act = async () => await _client.DeleteQuiz(notFoundQuizId);
//
//             // Assert
//             var ex = await act.Should()
//                 .ThrowAsync<ApiNotFoundException>()
//                 .WithMessage("*not found*");
//
//             ex.Which.StatusCode.Should().Be(HttpStatusCode.NotFound);
//         }
//
//         [Fact]
//         public async Task DeleteQuiz_WhenUserLacksPermission_ThrowForbidden()
//         {
//             var forbiddenQuizId = Guid.Parse("33333333-3333-3333-3333-333333333333");
//             // Act
//             Func<Task> act = async () => await _client.DeleteQuiz(forbiddenQuizId);
//
//             // Assert
//             var ex = await act.Should()
//                 .ThrowAsync<ApiForbiddenException>()
//                 .WithMessage("*Forbidden*");
//
//             ex.Which.StatusCode.Should().Be(HttpStatusCode.Forbidden);
//         }
//         #endregion
//
//         #region UpdateQuiz
//         private static UpdateQuizWithDetailsDto GetSampleUpdateDto() => new()
//         {
//             Id = Guid.Parse("123e4567-e89b-12d3-a456-426614174000"),
//             Title = "Update",
//             Description = "string",
//             TimeLimit = 30,
//             PassingScore = 70,
//             QuizQuestions = []
//         };
//
//         [Fact]
//         public async Task UpdateQuiz_WhenSuccess_ReturnQuizDto()
//         {
//             // Arrange
//             var quiz = GetSampleUpdateDto();
//             // Act
//             var result = await _client.UpdateQuiz(quiz.Id, quiz);
//
//             // Assert
//             result.Should().NotBeNull();
//             result.Id.Should().Be(quiz.Id);
//             result.Title.Should().Be("Update");
//             result.PassingScore.Should().Be(70);
//         }
//         [Fact]
//         public async Task UpdateQuiz_WhenInputIsInvalid_ThrowBadRequest()
//         {
//             // Arrange
//             var quiz = GetSampleUpdateDto();
//             quiz.Title = "Bad Request";
//             // Act
//             Func<Task> act = async () => await _client.UpdateQuiz(quiz.Id, quiz);
//
//             // Assert
//             await act.Should().ThrowAsync<ApiBadRequestException>()
//                 .WithMessage("*Bad Request*");
//         }
//
//         [Fact]
//         public async Task UpdateQuiz_WhenUnauthorized_ThrowUnauthorized()
//         {
//             // Arrange
//             var quiz = GetSampleUpdateDto();
//             quiz.Title = "Unauthorized";
//             // Act
//             Func<Task> act = async () => await _client.UpdateQuiz(quiz.Id, quiz);
//
//             // Assert
//             await act.Should().ThrowAsync<ApiUnauthorizedException>()
//                 .WithMessage("*Unauthorized*");
//         }
//
//         [Fact]
//         public async Task UpdateQuiz_WhenAccessDenied_ThrowForbidden()
//         {
//             // Arrange
//             var quiz = GetSampleUpdateDto();
//             quiz.Title = "Forbidden";
//             // Act
//             Func<Task> act = async () => await _client.UpdateQuiz(quiz.Id, quiz);
//
//             // Assert
//             await act.Should().ThrowAsync<ApiForbiddenException>()
//                 .WithMessage("*Forbidden*");
//         }
//
//         [Fact]
//         public async Task UpdateQuiz_WhenQuizDoesNotExist_ThrowNotFound()
//         {
//             // Arrange
//             var quiz = GetSampleUpdateDto();
//             quiz.Title = "Not Found";
//             // Act
//             Func<Task> act = async () => await _client.UpdateQuiz(Guid.NewGuid(), quiz);
//
//             // Assert
//             await act.Should().ThrowAsync<ApiNotFoundException>()
//                 .WithMessage("*Not Found*");
//         }
//         #endregion
//     }
// }