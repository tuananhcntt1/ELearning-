using System;
using Microsoft.AspNetCore.Mvc;
using Moq;
using WebApp.Controllers;
using WebApp.Interfaces;
using WebApp.ViewModels.UserQuiz;
using Xunit;

namespace ELearningUI.UnitTest.Controllers.CourseControllerTests;

public class CoursesController_HandleCourseLearnTests
{
    private readonly CoursesController _controller;

    public CoursesController_HandleCourseLearnTests()
    {
        // Arrange: create controller with dummy dependencies
        var mockApiClient = new Mock<IELearningApiClient>();
        var mockMapper = new Mock<AutoMapper.IMapper>();
        _controller = new CoursesController(mockApiClient.Object, mockMapper.Object);
    }

    [Fact]
    public void HandleCourseLearnLesson_ReturnsCourseLearnLessonViewComponent()
    {
        // Arrange
        var lessonId = Guid.NewGuid();

        // Act
        var result = _controller.HandleCourseLearnLesson(lessonId);

        // Assert
        var vc = Assert.IsType<ViewComponentResult>(result);
        Assert.Equal("CourseLearnLesson", vc.ViewComponentName);

        // Reflectively inspect the anonymous Arguments object
        var args = vc.Arguments;
        var argType = args.GetType();
        var prop = argType.GetProperty("lessonId");
        Assert.NotNull(prop);
        var value = (Guid)prop.GetValue(args);
        Assert.Equal(lessonId, value);
    }

    [Fact]
    public void HandleCourseLearnQuiz_ReturnsCourseLearnQuizViewComponent()
    {
        // Arrange
        var quizId = Guid.NewGuid();

        // Act
        var result = _controller.HandleCourseLearnQuiz(quizId);

        // Assert
        var vc = Assert.IsType<ViewComponentResult>(result);
        Assert.Equal("CourseLearnQuiz", vc.ViewComponentName);

        // Reflectively inspect the anonymous Arguments object
        var args = vc.Arguments;
        var argType = args.GetType();
        var prop = argType.GetProperty("quizId");
        Assert.NotNull(prop);
        var value = (Guid)prop.GetValue(args);
        Assert.Equal(quizId, value);
    }

    [Fact]
    public void HandleCourseLearnQuizTaking_ReturnsQuizTakingViewComponentWithCorrectModel()
    {
        // Arrange
        var quizId = Guid.NewGuid();
        var userQuizId = Guid.NewGuid();
        var timeLimitMin = "15";

        // Act
        var result = _controller.HandleCourseLearnQuizTaking(quizId, userQuizId, timeLimitMin);

        // Assert
        var vc = Assert.IsType<ViewComponentResult>(result);
        Assert.Equal("CourseLearnQuizTaking", vc.ViewComponentName);

        // The argument is a QuizTakingVm instance
        var model = Assert.IsType<QuizTakingVm>(vc.Arguments);
        Assert.Equal(quizId, model.QuizId);
        Assert.Equal(userQuizId, model.UserQuizId);
        Assert.Equal(15, model.TimeLimitMinute);
    }

    [Fact]
    public void HandleCourseLearnQuizTakingFinalResult_ReturnsFinalResultViewComponent()
    {
        // Arrange
        var userQuizId = Guid.NewGuid();

        // Act
        var result = _controller.HandleCourseLearnQuizTakingFinalResult(userQuizId);

        // Assert
        var vc = Assert.IsType<ViewComponentResult>(result);
        Assert.Equal("CourseLearnQuizTakingFinalResult", vc.ViewComponentName);

        // Reflectively inspect the anonymous Arguments object
        var args = vc.Arguments;
        var argType = args.GetType();
        var prop = argType.GetProperty("userQuizId");
        Assert.NotNull(prop);
        var value = (Guid)prop.GetValue(args);
        Assert.Equal(userQuizId, value);
    }

    [Fact]
    public void HandleCourseLearnQuizAnswerResult_ReturnsAnswerResultViewComponent()
    {
        // Arrange
        var userQuizId = Guid.NewGuid();

        // Act
        var result = _controller.HandleCourseLearnQuizAnswerResult(userQuizId);

        // Assert
        var vc = Assert.IsType<ViewComponentResult>(result);
        Assert.Equal("CourseLearnQuizAnswerResult", vc.ViewComponentName);

        // Reflectively inspect the anonymous Arguments object
        var args = vc.Arguments;
        var argType = args.GetType();
        var prop = argType.GetProperty("userQuizId");
        Assert.NotNull(prop);
        var value = (Guid)prop.GetValue(args);
        Assert.Equal(userQuizId, value);
    }
}
