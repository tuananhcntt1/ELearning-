using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Build.Framework;
using WebApp.Controllers;
using WebApp.Exceptions.ApiClient;
using WebApp.Interfaces;

namespace ELearningUI.UnitTest.Controllers.CourseControllerTests
{
    public class CourseController_CompleteLessonTests : ControllerTestBase<CoursesController>
    {
        private readonly Mock<IELearningApiClient> _mockApiClient;

        public CourseController_CompleteLessonTests()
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
        public async Task CompleteLesson_WhenSuccessful_ReturnsOkResult()
        {
            // Arrange
            var lessonId = Guid.NewGuid();
            var expectedProgress = 80;

            _mockApiClient.Setup(x => x.UserCompleteLesson(lessonId))
                          .ReturnsAsync(expectedProgress);

            // Act
            var result = await Controller.CompleteLesson(lessonId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var json = JsonSerializer.Serialize(okResult.Value);
            var response = JsonSerializer.Deserialize<CompleteLessonResponse>(json);

            Assert.True(response?.success);
            Assert.Equal("Complete Lesson successfully!", response?.message);
            Assert.Equal(expectedProgress, response?.learningProgress);
            Assert.Equal(lessonId, response?.lessonId);
        }

        [Fact]
        public async Task CompleteLesson_WhenApiBadRequestExceptionThrown_ReturnsBadRequest()
        {
            // Arrange
            var lessonId = Guid.NewGuid();
            var errorMessage = "Lesson not found";

            _mockApiClient.Setup(x => x.UserCompleteLesson(lessonId))
                          .ThrowsAsync(new ApiBadRequestException(errorMessage));

            // Act
            var result = await Controller.CompleteLesson(lessonId);

            // Assert
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            var json = JsonSerializer.Serialize(badRequest.Value);
            var response = JsonSerializer.Deserialize<CompleteLessonResponse>(json);

            Assert.False(response?.success);
            Assert.Equal(errorMessage, response?.message);
        }

        [Fact]
        public async Task CompleteLesson_WhenHttpRequestExceptionThrown_ReturnsBadRequest()
        {
            // Arrange
            var lessonId = Guid.NewGuid();
            var exceptionMessage = "Server unreachable";

            _mockApiClient.Setup(x => x.UserCompleteLesson(lessonId))
                          .ThrowsAsync(new HttpRequestException(exceptionMessage));

            // Act
            var result = await Controller.CompleteLesson(lessonId);

            // Assert
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            var json = JsonSerializer.Serialize(badRequest.Value);
            var response = JsonSerializer.Deserialize<CompleteLessonResponse>(json);

            Assert.False(response?.success);
            Assert.Contains("Some error happend", response?.message);
            Assert.Contains(exceptionMessage, response?.message);
        }
        private class CompleteLessonResponse
        {
            public bool success { get; set; }
            public string message { get; set; } = string.Empty;
            public Guid lessonId { get; set; }
            public int learningProgress { get; set; }
        }
        private class BadrequestLessonResponse
        {
            public bool success { get; set; }
            public string message { get; set; } = string.Empty;
        }
    }

}
