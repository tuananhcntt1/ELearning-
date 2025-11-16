using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;
using WebApp.Controllers;
using WebApp.DTOs.Quiz;
using WebApp.DTOs.UserQuiz;
using WebApp.Exceptions.ApiClient;
using WebApp.Interfaces;
using WebApp.ViewModels.UserQuiz;
using Xunit;

namespace ELearningUI.UnitTest.Controllers.CourseControllerTests
{
    public class CourseController_QuizMethodsTests : ControllerTestBase<CoursesController>
    {
        private readonly Mock<IELearningApiClient> _mockApiClient;

        public CourseController_QuizMethodsTests()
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
        public async Task SubmitQuiz_WhenCalled_ReturnsQuizResults()
        {
            // Arrange
            var submitVm = new UserQuizSubmissionVm { UserQuizId = Guid.NewGuid().ToString() };
            var resultDto = new UserQuizResultDto
            {
                UserQuizId = new Guid(submitVm.UserQuizId),
                Score = 80,
                IsPassed = true
            };

            _mockApiClient
                .Setup(x => x.SubmitQuiz(It.IsAny<UserQuizSubmissionDto>()))
                .ReturnsAsync(resultDto);

            // Act
            var result = await Controller.SubmitQuiz(submitVm);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<UserQuizResultDto>(okResult.Value);
            Assert.Equal(resultDto.UserQuizId, returnValue.UserQuizId);
            Assert.Equal(resultDto.Score, returnValue.Score);
            Assert.Equal(resultDto.IsPassed, returnValue.IsPassed);
        }

        [Fact]
        public async Task StartQuiz_WhenSuccessful_ReturnsOkWithQuizData()
        {
            // Arrange
            var startDto = new CreateUserQuizDto { QuizId = Guid.NewGuid() };
            var resultDto = new UserQuizStartDto
            {
                QuizId = startDto.QuizId,
                UserQuizId = Guid.NewGuid()
            };

            _mockApiClient
                .Setup(x => x.StartTakingQuiz(It.IsAny<CreateUserQuizDto>()))
                .ReturnsAsync(resultDto);

            // Act
            var result = await Controller.StartQuiz(startDto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<UserQuizStartDto>(okResult.Value);
            Assert.Equal(resultDto.QuizId, returnValue.QuizId);
            Assert.Equal(resultDto.UserQuizId, returnValue.UserQuizId);
        }

        [Fact]
        public async Task StartQuiz_WhenFailed_ReturnsBadRequest()
        {
            // Arrange
            var startDto = new CreateUserQuizDto { QuizId = Guid.NewGuid() };
            
            _mockApiClient
                .Setup(x => x.StartTakingQuiz(It.IsAny<CreateUserQuizDto>()))
                .ThrowsAsync(new HttpRequestException("API error"));

            // Act
            var result = await Controller.StartQuiz(startDto);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            
            // Convert to JSON and verify contents
            var json = System.Text.Json.JsonSerializer.Serialize(badRequestResult.Value);
            Assert.Contains("\"success\":false", json);
            Assert.Contains("Some error happend in complete lesson course api!", json);
        }

        [Fact]
        public void HandleCourseLearnQuizTakingSubmit_WhenCalled_ReturnsViewComponent()
        {
            // Arrange
            var userQuizId = Guid.NewGuid();

            // Act
            var result = Controller.HandleCourseLearnQuizTakingSubmit(userQuizId);

            // Assert
            var viewComponentResult = Assert.IsType<ViewComponentResult>(result);
            Assert.Equal("CourseLearnQuizTakingFinalResult", viewComponentResult.ViewComponentName);
            Assert.Equal(userQuizId, viewComponentResult.Arguments.GetType().GetProperty("UserQuizId")?.GetValue(viewComponentResult.Arguments));
        }
    }
}