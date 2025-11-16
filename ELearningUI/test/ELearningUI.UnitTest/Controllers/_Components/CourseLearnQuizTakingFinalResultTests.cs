using AutoMapper;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using WebApp.DTOs.UserQuiz;
using WebApp.Interfaces;
using WebApp.ViewModels.UserQuiz;
using WebApp.Views.Shared.Components.CourseLearnQuizTakingFinalResult;

namespace ELearningUI.UnitTest.Controllers._Components
{
    public class CourseLearnQuizTakingFinalResultTests
    {
        private readonly Mock<IMapper> _mapperMock;
        private readonly Mock<IELearningApiClient> _apiClientMock;
        private readonly CourseLearnQuizTakingFinalResult _viewComponent;

        public CourseLearnQuizTakingFinalResultTests()
        {
            _mapperMock = new Mock<IMapper>();
            _apiClientMock = new Mock<IELearningApiClient>();
            _viewComponent = new CourseLearnQuizTakingFinalResult(_apiClientMock.Object, _mapperMock.Object);
        }

        [Fact]
        public async Task InvokeAsync_ReturnsViewWithQuizResult()
        {
            // Arrange
            var userQuizId = Guid.NewGuid();
            var quizId = Guid.NewGuid();
            
            var userQuizResultDto = new UserQuizResultDto
            {
                UserQuizId = userQuizId,
                QuizId = quizId,
                Score = 80,
                TotalQuestions = 10,
                CorrectAnswers = 8,
                IsPassed = true
            };
            
            var userQuizResultVm = new UserQuizResultVm
            {
                UserQuizId = userQuizId,
                QuizId = quizId,
                Score = 80,
                TotalQuestions = 10,
                CorrectAnswers = 8,
                IsPassed = true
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
            var model = Assert.IsAssignableFrom<UserQuizResultVm>(viewResult!.ViewData!.Model);
            Assert.Equal(userQuizId, model.UserQuizId);
            Assert.Equal(80, model.Score);
            Assert.Equal(10, model.TotalQuestions);
            Assert.Equal(8, model.CorrectAnswers);
            Assert.True(model.IsPassed);
        }
    }
}