using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using WebApp.DTOs.Quiz;
using WebApp.DTOs.QuizQuestion;
using WebApp.Interfaces;
using WebApp.ViewModels.Quiz;
using WebApp.ViewModels.QuizQuestion;
using WebApp.ViewModels.UserQuiz;
using WebApp.Views.Shared.Components.CourseLearnQuiz;

namespace ELearningUI.UnitTest.Controllers._Components
{
    public class CourseLearnQuizTakingTests
    {
        private readonly Mock<IMapper> _mapperMock;
        private readonly Mock<IELearningApiClient> _apiClientMock;
        private readonly CourseLearnQuizTaking _viewComponent;

        public CourseLearnQuizTakingTests()
        {
            _mapperMock = new Mock<IMapper>();
            _apiClientMock = new Mock<IELearningApiClient>();
            _viewComponent = new CourseLearnQuizTaking(_apiClientMock.Object, _mapperMock.Object);

            // Create TempData dictionary
            var tempData = new TempDataDictionary(
                new DefaultHttpContext(),
                Mock.Of<ITempDataProvider>()
            );

            // Create ViewData dictionary
            var viewData = new ViewDataDictionary(
                new EmptyModelMetadataProvider(),
                new ModelStateDictionary()
            );

            // Create a ViewContext with both ViewData and TempData
            var httpContext = new DefaultHttpContext();
            var actionContext = new ActionContext(httpContext, new RouteData(), new ActionDescriptor());
            var viewContext = new ViewContext(
                actionContext,
                Mock.Of<IView>(),
                viewData,
                tempData,
                new StringWriter(),
                new HtmlHelperOptions()
            );

            // Create and assign the ViewComponentContext
            var viewComponentContext = new ViewComponentContext
            {
                ViewContext = viewContext
            };

            _viewComponent.ViewComponentContext = viewComponentContext;
        }

        [Fact]
        public async Task InvokeAsync_ReturnsViewWithQuestionsList()
        {
            // Arrange
            var quizId = Guid.NewGuid();
            var userQuizId = Guid.NewGuid();
            var timeLimit = 30;

            var quizTakingVm = new QuizTakingVm
            {
                QuizId = quizId,
                UserQuizId = userQuizId,
                TimeLimitMinute = timeLimit
            };

            var quizQuestions = new List<QuizQuestionDto>
            {
                new QuizQuestionDto { Id = Guid.NewGuid(), Question = "Question 1" },
                new QuizQuestionDto { Id = Guid.NewGuid(), Question = "Question 2" }
            };

            var quizDto = new QuizDto
            {
                Id = quizId,
                Title = "Test Quiz",
                QuizQuestions = quizQuestions
            };

            var questionVms = new List<QuizQuestionVm>
            {
                new QuizQuestionVm { Id = quizQuestions[0].Id, Question = "Question 1" },
                new QuizQuestionVm { Id = quizQuestions[1].Id, Question = "Question 2" }
            };

            var quizVm = new QuizVm
            {
                Id = quizId,
                Title = "Test Quiz",
                QuizQuestions = questionVms
            };

            _apiClientMock
                .Setup(api => api.GetQuiz(quizId))
                .ReturnsAsync(quizDto);

            _mapperMock
                .Setup(m => m.Map<QuizVm>(quizDto))
                .Returns(quizVm);

            // Act
            var result = await _viewComponent.InvokeAsync(quizTakingVm);

            // Assert
            var viewResult = Assert.IsType<ViewViewComponentResult>(result);
            var model = Assert.IsAssignableFrom<List<QuizQuestionVm>>(viewResult.ViewData.Model);
            Assert.Equal(2, model.Count);
            Assert.Equal("Question 1", model[0].Question);
            Assert.Equal("Question 2", model[1].Question);
            Assert.Equal(timeLimit, _viewComponent.ViewBag.TimeLimitMinute);
            Assert.Equal(userQuizId, _viewComponent.ViewBag.UserQuizId);
        }

        [Fact]
        public async Task InvokeAsync_ApiException_ReturnsEmptyViewAndSetsErrorMessage()
        {
            // Arrange
            var quizId = Guid.NewGuid();
            var userQuizId = Guid.NewGuid();

            var quizTakingVm = new QuizTakingVm
            {
                QuizId = quizId,
                UserQuizId = userQuizId,
                TimeLimitMinute = 30
            };

            _apiClientMock
                .Setup(api => api.GetQuiz(quizId))
                .ThrowsAsync(new Exception("API Error"));

            // Act
            var result = await _viewComponent.InvokeAsync(quizTakingVm);

            // Assert
            var viewResult = Assert.IsType<ViewViewComponentResult>(result);
            Assert.Null(viewResult.ViewData.Model);
            Assert.Equal("API Error", _viewComponent.TempData["Error"]);
        }
    }
}