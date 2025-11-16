using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using ELearningUI.UnitTest.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using WebApp.Controllers;
using WebApp.DTOs.Course;
using WebApp.Interfaces;
using WebApp.ViewModels.Course;

namespace ELearningUI.UnitTest.Controllers.CourseControllerTests;

public class CourseController_LearnTests : ControllerTestBase<CoursesController>
{
    private readonly Mock<IELearningApiClient> _mockApiClient;
    private readonly Mock<IMapper> _mapperMock;
    public CourseController_LearnTests()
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
        _mapperMock = new Mock<IMapper>();
        _mockApiClient = new Mock<IELearningApiClient>();
        Controller = new CoursesController(_mockApiClient.Object, Mapper)
        {
            TempData = new TempDataDictionary(new DefaultHttpContext(), new Mock<ITempDataProvider>().Object)
        };
    }
    [Fact]
    public async Task Learn_WithMappedViewModel_ReturnsRedirectoAction()
    {
        // Arrange
        string slug = "sample-course";
        var courseDetailDto = new CourseDetailDto { Title = "Test Course", IsEnrolled = false };
        var expectedViewModel = new CourseDetailVm { Title = "Test Course", IsEnrolled = false };

        _mockApiClient.Setup(x => x.GetCourseDetails(slug))
                      .ReturnsAsync(courseDetailDto);

        _mapperMock.Setup(m => m.Map<CourseDetailVm>(courseDetailDto))
                   .Returns(expectedViewModel);

        // Act
        var result = await Controller.Learn(slug);

        // Assert
        var viewResult = Assert.IsType<RedirectToActionResult>(result);

        _mockApiClient.Verify(x => x.GetCourseDetails(slug), Times.Once);
    }
    [Fact]
    public async Task Learn_WithMappedViewModel_ReturnsView()
    {
        // Arrange
        string slug = "sample-course";
        var courseDetailDto = new CourseDetailDto { Title = "Test Course", IsEnrolled = true };
        var expectedViewModel = new CourseDetailVm { Title = "Test Course", IsEnrolled = true };

        _mockApiClient.Setup(x => x.GetCourseDetails(slug))
                      .ReturnsAsync(courseDetailDto);

        _mapperMock.Setup(m => m.Map<CourseDetailVm>(courseDetailDto))
                   .Returns(expectedViewModel);

        // Act
        var result = await Controller.Learn(slug);

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<CourseDetailVm>(viewResult.Model);
        Assert.Equal(expectedViewModel.Title, model.Title);

        _mockApiClient.Verify(x => x.GetCourseDetails(slug), Times.Once);
    }
}
