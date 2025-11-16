using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Routing;
using System.IO;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using WebApp.DTOs.Quiz;
using WebApp.DTOs.UserQuiz;
using WebApp.Interfaces;
using WebApp.ViewModels.Quiz;
using WebApp.ViewModels.QuizQuestion;
using WebApp.ViewModels.UserQuiz;
using WebApp.Views.Shared.Components.CourseLearnQuiz;

namespace ELearningUI.UnitTest.Controllers._Components
{
  public class CourseLearnQuizTests
  {
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<IELearningApiClient> _apiClientMock;
    private readonly CourseLearnQuiz _viewComponent;

    public CourseLearnQuizTests()
    {
      _mapperMock = new Mock<IMapper>();
      _apiClientMock = new Mock<IELearningApiClient>();
      _viewComponent = new CourseLearnQuiz(_apiClientMock.Object, _mapperMock.Object);

      // Create ViewData dictionary
      var viewData = new ViewDataDictionary(
          new EmptyModelMetadataProvider(),
          new ModelStateDictionary()
      );

      // Create a ViewContext with ViewData
      var httpContext = new DefaultHttpContext();
      var actionContext = new ActionContext(httpContext, new RouteData(), new ActionDescriptor());
      var viewContext = new ViewContext(
          actionContext,
          Mock.Of<IView>(),
          viewData,
          new TempDataDictionary(httpContext, Mock.Of<ITempDataProvider>()),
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
    public async Task InvokeAsync_ReturnsViewWithMappedQuiz()
    {
      // Arrange
      var quizId = Guid.NewGuid();

      var quizDto = new QuizDto
      {
        Id = quizId,
        Title = "Test Quiz",
        Description = "Quiz Description"
      };

      var quizVm = new QuizVm
      {
        Id = quizId,
        Title = "Test Quiz",
        Description = "Quiz Description",
        QuizQuestions = new List<QuizQuestionVm>()
      };

      var userQuizDto = new List<UserQuizDto>
            {
                new UserQuizDto
                {
                    Id = Guid.NewGuid(),
                    QuizId = quizId,
                    CompletedAt = null
                }
            };

      var userQuizVm = new List<UserQuizVm>
            {
                new UserQuizVm
                {
                    Id = userQuizDto[0].Id,
                    QuizId = quizId,
                    CompletedAt = null
                }
            };

      _apiClientMock
          .Setup(api => api.GetLatestUserQuiz(quizId))
          .ReturnsAsync(userQuizDto);

      _apiClientMock
          .Setup(api => api.GetQuiz(quizId))
          .ReturnsAsync(quizDto);

      _mapperMock
          .Setup(m => m.Map<List<UserQuizVm>>(userQuizDto))
          .Returns(userQuizVm);

      _mapperMock
          .Setup(m => m.Map<QuizVm>(quizDto))
          .Returns(quizVm);

      // Act
      var result = await _viewComponent.InvokeAsync(quizId);

      // Assert
      var viewResult = Assert.IsType<ViewViewComponentResult>(result);
      var model = Assert.IsAssignableFrom<QuizVm>(viewResult.ViewData.Model);
      Assert.Equal(quizId, model.Id);
      Assert.Equal("Test Quiz", model.Title);
      Assert.Equal(userQuizVm[0].Id, _viewComponent.ViewBag.UserQuizId);
    }

    [Fact]
    public async Task InvokeAsync_NoOngoingQuiz_DoesNotSetUserQuizId()
    {
      // Arrange
      var quizId = Guid.NewGuid();

      var quizDto = new QuizDto
      {
        Id = quizId,
        Title = "Test Quiz"
      };

      var quizVm = new QuizVm
      {
        Id = quizId,
        Title = "Test Quiz",
        QuizQuestions = new List<QuizQuestionVm>()
      };

      // Empty list - no ongoing quiz
      var userQuizDto = new List<UserQuizDto>();
      var userQuizVm = new List<UserQuizVm>();

      _apiClientMock
          .Setup(api => api.GetLatestUserQuiz(quizId))
          .ReturnsAsync(userQuizDto);

      _apiClientMock
          .Setup(api => api.GetQuiz(quizId))
          .ReturnsAsync(quizDto);

      _mapperMock
          .Setup(m => m.Map<List<UserQuizVm>>(userQuizDto))
          .Returns(userQuizVm);

      _mapperMock
          .Setup(m => m.Map<QuizVm>(quizDto))
          .Returns(quizVm);

      // Act
      var result = await _viewComponent.InvokeAsync(quizId);

      // Assert
      var viewResult = Assert.IsType<ViewViewComponentResult>(result);
      var model = Assert.IsAssignableFrom<QuizVm>(viewResult.ViewData.Model);
      Assert.Equal(quizId, model.Id);
      Assert.Null(_viewComponent.ViewBag.UserQuizId);
    }
  }
}