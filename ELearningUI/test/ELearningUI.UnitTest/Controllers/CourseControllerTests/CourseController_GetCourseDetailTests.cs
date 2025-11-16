using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Mvc;
using WebApp.Controllers;
using WebApp.Interfaces;
using WebApp.DTOs.Course;
using WebApp.DTOs;

namespace ELearningUI.UnitTest.Controllers.CourseControllerTests
{
    public class CourseController_GetCourseDetailTests : ControllerTestBase<CoursesController>
    {
        private readonly Mock<IELearningApiClient> _mockApiClient;

        public CourseController_GetCourseDetailTests()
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
        public async Task GetCourseDetail_WhenCalled_ReturnsCourseDetail()
        {
            // Arrange
            var slugTest = "slug-test";
            _mockApiClient
                .Setup(x => x.GetCourseDetails(It.IsAny<string>()))
                .ReturnsAsync(new CourseDetailDto());

            // Act
            var result = await Controller.Details(slugTest);

            // Assert
            Assert.IsType<ViewResult>(result);
        }
    }
}
