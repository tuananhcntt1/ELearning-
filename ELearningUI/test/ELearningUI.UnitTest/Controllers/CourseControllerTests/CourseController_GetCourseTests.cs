using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using WebApp.Controllers;
using WebApp.DTOs;
using WebApp.DTOs.Course;
using WebApp.Interfaces;

namespace ELearningUI.UnitTest.Controllers.CourseControllerTests;

public class CourseController_GetCourseTests : ControllerTestBase<CoursesController>
{
    private readonly Mock<IELearningApiClient> _mockApiClient;

    public CourseController_GetCourseTests()
        : base(mapper =>
        {
            var mockApiClient = new Mock<IELearningApiClient>();
            var controller = new CoursesController(mockApiClient.Object, mapper);

            // Proper TempData setup
            controller.TempData = new TempDataDictionary(
                new DefaultHttpContext(), new Mock<ITempDataProvider>().Object);

            return controller;
        })
    {
        // Save reference to actual injected mock for use in tests
        _mockApiClient = new Mock<IELearningApiClient>();
        Controller = new CoursesController(_mockApiClient.Object, Mapper)
        {
            TempData = new TempDataDictionary(new DefaultHttpContext(), new Mock<ITempDataProvider>().Object)
        };
    }

    [Fact]
    public async Task CoursePagingGet_WhenCalled_ReturnsPagingView()
    {
        // Arrange
        var query = new CourseListQueryDto {};
        _mockApiClient
            .Setup(x => x.GetCourseList(It.IsAny<CourseListQueryDto>()))
            .ReturnsAsync(new PagedResult<CourseDto>());

        // Act
        var result = await Controller.Index(query);

        // Assert
        Assert.IsType<ViewResult>(result);
    }
}