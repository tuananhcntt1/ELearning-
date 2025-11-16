using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using WebApp.Controllers;
using WebApp.Exceptions.ApiClient;
using WebApp.Interfaces;

namespace ELearningUI.UnitTest.Controllers.CourseControllerTests;

public class CoursesController_EnrollTests
{
    private readonly Mock<IELearningApiClient> _mockApiClient;
    private readonly CoursesController _controller;

    public CoursesController_EnrollTests()
    {
        _mockApiClient = new Mock<IELearningApiClient>();
        var mockMapper = new Mock<IMapper>();
        _controller = new CoursesController(_mockApiClient.Object, mockMapper.Object);

        var httpContext = new DefaultHttpContext();
        _controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
        _controller.TempData = new TempDataDictionary(
            httpContext,
            new Mock<ITempDataProvider>().Object
        );
    }

    [Fact]
    public async Task Enroll_Success_SetsSuccessTempDataAndRedirectsToDetails()
    {
        // Arrange
        var slug = "course-slug";
        var courseId = Guid.NewGuid();
        _mockApiClient
            .Setup(x => x.EnrollCourse(courseId))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _controller.Enroll(slug, courseId);

        // Assert
        _mockApiClient.Verify(x => x.EnrollCourse(courseId), Times.Once);
        Assert.Equal("Enrolled successfully.", _controller.TempData["Success"]);
        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Details", redirect.ActionName);
        Assert.Equal(slug, redirect.RouteValues["slug"]);
    }

    [Fact]
    public async Task Enroll_WhenApiBadRequestException_SetsErrorTempDataAndRedirectsToDetails()
    {
        // Arrange
        var slug = "course-slug";
        var courseId = Guid.NewGuid();
        var errorMessage = "Already enrolled";

        _mockApiClient
            .Setup(x => x.EnrollCourse(courseId))
            .ThrowsAsync(new ApiBadRequestException(errorMessage));

        // Act
        var result = await _controller.Enroll(slug, courseId);

        // Assert
        _mockApiClient.Verify(x => x.EnrollCourse(courseId), Times.Once);
        Assert.Equal(errorMessage, _controller.TempData["Error"]);
        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Details", redirect.ActionName);
        Assert.Equal(slug, redirect.RouteValues["slug"]);
    }
}
