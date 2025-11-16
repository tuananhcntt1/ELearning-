using AutoMapper;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using WebApp.DTOs.UserQuiz;
using WebApp.Interfaces;
using WebApp.ViewModels.UserQuiz;
using WebApp.Views.Shared.Components.CourseLearnQuizAnswerResult;

namespace ELearningUI.UnitTest.Controllers._Components
{
    public class CourseLearnQuizAnswerResultTests
    {
        private readonly Mock<IMapper> _mapperMock;
        private readonly Mock<IELearningApiClient> _apiClientMock;
        private readonly CourseLearnQuizAnswerResult _viewComponent;

        public CourseLearnQuizAnswerResultTests()
        {
            _mapperMock = new Mock<IMapper>();
            _apiClientMock = new Mock<IELearningApiClient>();
            _viewComponent = new CourseLearnQuizAnswerResult(_apiClientMock.Object, _mapperMock.Object);
        }

        [Fact]
        public async Task InvokeAsync_ReturnsViewWithDetailedQuizResult()
        {
            // Arrange
            var userQuizId = Guid.NewGuid();
            var quizId = Guid.NewGuid();
            var question1Id = Guid.NewGuid();
            var question2Id = Guid.NewGuid();

            var userQuizResultDto = new UserQuizResultDto
            {
                UserQuizId = userQuizId,
                QuizId = quizId,
                Score = 80,
                TotalQuestions = 10,
                CorrectAnswers = 8,
                IsPassed = true,
                QuizQuestionResults = new List<QuizQuestionResultDto> 
              {
                  new QuizQuestionResultDto 
                  {
                      QuestionId = question1Id,
                      QuizId = quizId,
                      Question = "Question 1",
                      Points = 10,
                      QuizAnswers = new List<QuizAnswerResultDto>
                      {
                          new QuizAnswerResultDto
                          {
                              AnswerId = Guid.NewGuid(),
                              QuestionId = question1Id,
                              AnswerText = "Answer 1",
                              IsCorrect = true,
                              IsSelected = true
                          }
                      }
                  },
                  new QuizQuestionResultDto
                  {
                      QuestionId = question2Id,
                      QuizId = quizId,
                      Question = "Question 2",
                      Points = 10,
                      QuizAnswers = new List<QuizAnswerResultDto>
                      {
                          new QuizAnswerResultDto
                          {
                              AnswerId = Guid.NewGuid(),
                              QuestionId = question2Id,
                              AnswerText = "Answer 2",
                              IsCorrect = true,
                              IsSelected = false
                          }
                      }
                  }
              }
            };

            var userQuizResultVm = new UserQuizResultVm
            {
                UserQuizId = userQuizId,
                QuizId = quizId,
                Score = 80,
                TotalQuestions = 10,
                CorrectAnswers = 8,
                IsPassed = true,
                QuizQuestionResults = new List<QuizQuestionResultVm>  
              {
                  new QuizQuestionResultVm
                  {
                      QuestionId = question1Id,
                      QuizId = quizId,
                      Question = "Question 1",
                      Points = 10,
                      QuizAnswers = new List<QuizAnswerResultVm>
                      {
                          new QuizAnswerResultVm
                          {
                              AnswerId = Guid.NewGuid(),
                              QuestionId = question1Id,
                              AnswerText = "Answer 1",
                              IsCorrect = true,
                              IsSelected = true
                          }
                      }
                  },
                  new QuizQuestionResultVm
                  {
                      QuestionId = question2Id,
                      QuizId = quizId,
                      Question = "Question 2",
                      Points = 10,
                      QuizAnswers = new List<QuizAnswerResultVm>
                      {
                          new QuizAnswerResultVm
                          {
                              AnswerId = Guid.NewGuid(),
                              QuestionId = question2Id,
                              AnswerText = "Answer 2",
                              IsCorrect = true,
                              IsSelected = false
                          }
                      }
                  }
              }
            };

            _apiClientMock
                .Setup(api => api.GetUserQuizResult(userQuizId))
                .ReturnsAsync(userQuizResultDto);

            _mapperMock
                .Setup(m => m.Map<UserQuizResultVm>(userQuizResultDto))
                .Returns(userQuizResultVm);

            // Act
            var result = await _viewComponent.InvokeAsync(userQuizId);

            // Assert
            var viewResult = Assert.IsType<ViewViewComponentResult>(result);
            var model = Assert.IsAssignableFrom<UserQuizResultVm>(viewResult.ViewData.Model);
            Assert.Equal(userQuizId, model.UserQuizId);
            Assert.Equal(80, model.Score);
            Assert.Equal(10, model.TotalQuestions);
            Assert.Equal(8, model.CorrectAnswers);
            Assert.True(model.IsPassed);
            Assert.Equal(2, model.QuizQuestionResults.Count);
            Assert.True(model.QuizQuestionResults[0].QuizAnswers[0].IsCorrect);
            Assert.True(model.QuizQuestionResults[1].QuizAnswers[0].IsCorrect);
        }
    }
}