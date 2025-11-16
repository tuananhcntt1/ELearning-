using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningUI.UnitTest.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Newtonsoft.Json;
using WebApp.ApiClients;
using WebApp.Areas.Admin.Controllers;
using WebApp.DTOs.Course;
using WebApp.DTOs.Quiz;
using WebApp.DTOs.QuizAnswer;
using WebApp.DTOs.QuizQuestion;
using WebApp.DTOs.Section;
using WebApp.Exceptions.ApiClient;
using WebApp.Interfaces;
using WebApp.ViewModels.Quiz;
using WebApp.ViewModels.QuizQuestion;

namespace ELearningUI.UnitTest.AdminControllers
{
    public class AdminQuizControllerTests : ControllerTestBase<QuizController>
    {
        private readonly Mock<IELearningApiClient> _apiClientMock;

        public AdminQuizControllerTests()
            : base(mapper =>
            {
                var apiClientMock = new Mock<IELearningApiClient>();
                var controller = new QuizController(mapper, apiClientMock.Object);
                return controller;
            })
        {
            _apiClientMock = new Mock<IELearningApiClient>();
            Controller = new QuizController(Mapper, _apiClientMock.Object)
            {
                TempData = Controller.TempData, // Preserve base class TempData
            };
        }

        #region GET Create

        [Fact]
        public async Task Create_Get_WithTempData_ReturnsDeserializedModelAsync()
        {
            // Arrange
            var sectionId = Guid.NewGuid();
            var courseSlug = "test-course";
            var model = new CreateQuizWithDetailsVm
            {
                Title = "Quiz",
                SectionId = sectionId,
                CourseSlug = courseSlug,
            };
            Controller.TempData["QuizModel"] = JsonConvert.SerializeObject(model);

            _apiClientMock.Setup(x => x.GetSectionByIdAsync(sectionId))
                .ReturnsAsync(new SectionDto { Name = "Some Title" });
            // Act
            var result = await Controller.Create(sectionId, courseSlug) as ViewResult;

            // Assert
            Assert.NotNull(result);
            var returnedModel = Assert.IsType<CreateQuizWithDetailsVm>(result.Model);
            Assert.Equal(model.Title, returnedModel.Title);
        }

        [Fact]
        public async Task Create_Get_WithoutTempData_ReturnsNewModelAsync()
        {
            // Arrange
            var sectionId = Guid.NewGuid();
            var courseSlug = "course-slug";


            _apiClientMock.Setup(x => x.GetSectionByIdAsync(sectionId))
                .ReturnsAsync(new SectionDto { Name = "Some Title" });
            // Act
            var result =  await Controller.Create(sectionId, courseSlug) as ViewResult;

            // Assert
            Assert.NotNull(result);
            var model = Assert.IsType<CreateQuizWithDetailsVm>(result.Model);
            Assert.Equal(sectionId, model.SectionId);
            Assert.Equal(courseSlug, model.CourseSlug);
        }

        #endregion

        #region POST Create

        [Fact]
        public async Task Create_Post_Successful_ReturnsRedirectToEdit()
        {
            // Arrange
            var model = BuildValidQuizVm();

            _apiClientMock
                .Setup(x => x.CreateQuiz(It.IsAny<CreateQuizWithDetailsDto>()))
                .ReturnsAsync(
                    new QuizDto
                    {
                        Id = Guid.NewGuid(),
                        Title = "Test Quiz",
                        TimeLimit = 10,
                        PassingScore = 70,
                        SectionId = Guid.NewGuid(),
                        CreatedDate = DateTime.UtcNow,
                        CreatedBy = Guid.NewGuid(),
                        TotalPoints = 10,
                        TotalQuestion = 1,
                        QuizQuestions = new List<QuizQuestionDto>(),
                    }
                );

            _apiClientMock.Setup(x => x.GetSectionByIdAsync(model.SectionId))
                .ReturnsAsync(new SectionDto { Name = "Some Title" });
            // Act
            var result = await Controller.Create(model) as RedirectToActionResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Edit", result.ActionName);
            Assert.Equal("Section", result.ControllerName);
            Assert.Equal("Admin", result.RouteValues["area"]);
            Assert.Equal(model.SectionId, result.RouteValues["sectionId"]);
            Assert.Equal(model.CourseSlug, result.RouteValues["courseSlug"]);
        }

        [Fact]
        public async Task Create_Post_ApiBadRequest_WithErrors_RedirectsToCreate()
        {
            // Arrange
            var model = BuildValidQuizVm();
            var errors = new Dictionary<string, List<string>> { ["Title"] = new List<string> { "Title is required" } };

            var exception = new ApiBadRequestException("Bad Request", errors);

            _apiClientMock.Setup(x => x.CreateQuiz(It.IsAny<CreateQuizWithDetailsDto>())).ThrowsAsync(exception);

            _apiClientMock.Setup(x => x.GetSectionByIdAsync(model.SectionId))
                .ReturnsAsync(new SectionDto { Name = "Some Title" });
            // Act
            var result = await Controller.Create(model) as RedirectToActionResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Create", result.ActionName);
            Assert.Equal("Quiz", result.ControllerName);
            Assert.Equal("Admin", result.RouteValues["area"]);
            Assert.Equal(model.SectionId, result.RouteValues["sectionId"]);
            Assert.Equal(model.CourseSlug, result.RouteValues["courseSlug"]);

            Assert.True(Controller.TempData.ContainsKey("QuizModel"));
        }

        [Fact]
        public async Task Create_Post_ApiBadRequest_WithoutErrors_RedirectsToCreate()
        {
            // Arrange
            var model = BuildValidQuizVm();
            var exception = new ApiBadRequestException("Only message");

            _apiClientMock.Setup(x => x.CreateQuiz(It.IsAny<CreateQuizWithDetailsDto>())).ThrowsAsync(exception);

            _apiClientMock.Setup(x => x.GetSectionByIdAsync(model.SectionId))
                .ReturnsAsync(new SectionDto { Name = "Some Title" });
            // Act
            var result = await Controller.Create(model) as RedirectToActionResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Create", result.ActionName);
            Assert.True(Controller.TempData.ContainsKey("QuizModel"));
        }

        #endregion

        #region Helpers

        private static CreateQuizWithDetailsVm BuildValidQuizVm()
        {
            return new CreateQuizWithDetailsVm
            {
                Title = "Sample Quiz",
                Description = "A test quiz",
                TimeLimit = 10,
                PassingScore = 70,
                SectionId = Guid.NewGuid(),
                CourseSlug = "test-course",
                QuizQuestions = new List<CreateQuizQuestionForQuizVm>
                {
                    new()
                    {
                        Question = "Q1",
                        Points = 5,
                        CorrectAnswerIndex = 1,
                        QuizAnswers = new List<CreateQuizAnswerForQuestionVm>
                        {
                            new() { AnswerText = "A1" },
                            new() { AnswerText = "A2" },
                            new() { AnswerText = "A3" },
                        },
                    },
                },
            };
        }

        #endregion

        #region GET Edit

        [Fact]
        public async Task Edit_Get_Success_ReturnsViewWithMappedModel()
        {
            // Arrange
            var quizId = Guid.NewGuid();
            var sectionId = Guid.NewGuid();
            var courseSlug = "test-course";

            var quizDto = new QuizDto
            {
                Id = quizId,
                Title = "Quiz Title",
                Description = "Description",
                SectionId = sectionId,
                TimeLimit = 60,
                PassingScore = 70,
                CreatedBy = Guid.NewGuid(),
                CreatedDate = DateTime.UtcNow,
                TotalPoints = 10,
                TotalQuestion = 1,
                QuizQuestions = new List<QuizQuestionDto>
                {
                    new QuizQuestionDto
                    {
                        Id = Guid.NewGuid(),
                        Question = "Q1",
                        Points = 5,
                        QuizAnswers = new List<QuizAnswerDto>
                        {
                            new QuizAnswerDto
                            {
                                Id = Guid.NewGuid(),
                                AnswerText = "A1",
                                IsCorrect = false,
                            },
                            new QuizAnswerDto
                            {
                                Id = Guid.NewGuid(),
                                AnswerText = "A2",
                                IsCorrect = true,
                            },
                            new QuizAnswerDto
                            {
                                Id = Guid.NewGuid(),
                                AnswerText = "A3",
                                IsCorrect = false,
                            },
                            new QuizAnswerDto
                            {
                                Id = Guid.NewGuid(),
                                AnswerText = "A4",
                                IsCorrect = false,
                            },
                        },
                    },
                },
            };

            _apiClientMock.Setup(x => x.GetQuiz(quizId)).ReturnsAsync(quizDto);

            _apiClientMock.Setup(x => x.GetSectionByIdAsync(sectionId))
                .ReturnsAsync(new SectionDto { Name = "Some Title" });
            // Act
            var result = await Controller.Edit(quizId, sectionId, courseSlug) as ViewResult;

            // Assert
            Assert.NotNull(result);
            var model = Assert.IsType<QuizEditVm>(result.Model);
            Assert.Equal(1, model.QuizQuestions.First().CorrectAnswerIndex); // based on IsCorrect = true at index 1
            Assert.Equal(courseSlug, model.CourseSlug);
        }

        [Fact]
        public async Task Edit_Get_NotFound_ReturnsRedirectWithError()
        {
            // Arrange
            var quizId = Guid.NewGuid();
            var sectionId = Guid.NewGuid();
            var courseSlug = "test-course";

            _apiClientMock.Setup(x => x.GetQuiz(quizId)).ThrowsAsync(new ApiNotFoundException());

            _apiClientMock.Setup(x => x.GetSectionByIdAsync(sectionId))
                .ReturnsAsync(new SectionDto { Name = "Some Title" });
            // Act
            var result = await Controller.Edit(quizId, sectionId, courseSlug) as RedirectToActionResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Edit", result.ActionName);
            Assert.Equal("Section", result.ControllerName);
            Assert.Equal(sectionId, result.RouteValues["sectionId"]);
            Assert.Equal(courseSlug, result.RouteValues["courseSlug"]);
        }

        #endregion

        #region POST Edit

        [Fact]
        public async Task Edit_Post_SuccessfulUpdate_RedirectsToSectionEdit()
        {
            // Arrange
            var model = BuildValidQuizEditVm();

            _apiClientMock
                .Setup(x => x.UpdateQuiz(model.Id, It.IsAny<UpdateQuizWithDetailsDto>()))
                .ReturnsAsync(
                    new QuizDto
                    {
                        Id = Guid.NewGuid(),
                        Title = "Test Quiz",
                        TimeLimit = 10,
                        PassingScore = 70,
                        SectionId = Guid.NewGuid(),
                        CreatedDate = DateTime.UtcNow,
                        CreatedBy = Guid.NewGuid(),
                        TotalPoints = 10,
                        TotalQuestion = 1,
                        QuizQuestions = new List<QuizQuestionDto>(),
                    }
                );

            _apiClientMock.Setup(x => x.GetSectionByIdAsync(model.SectionId))
                .ReturnsAsync(new SectionDto { Name = "Some Title" });
            // Act
            var result = await Controller.Edit(model) as RedirectToActionResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Edit", result.ActionName);
            Assert.Equal("Section", result.ControllerName);
            Assert.Equal(model.SectionId, result.RouteValues["sectionId"]);
            Assert.Equal(model.CourseSlug, result.RouteValues["courseSlug"]);
        }

        [Fact]
        public async Task Edit_Post_ApiBadRequest_WithErrors_RedirectsToSectionEdit()
        {
            // Arrange
            var model = BuildValidQuizEditVm();
            var errors = new Dictionary<string, List<string>> { ["Title"] = new List<string> { "Title is required" } };

            _apiClientMock
                .Setup(x => x.UpdateQuiz(model.Id, It.IsAny<UpdateQuizWithDetailsDto>()))
                .ThrowsAsync(new ApiBadRequestException("Bad request", errors));
            _apiClientMock.Setup(x => x.GetSectionByIdAsync(model.SectionId))
                .ReturnsAsync(new SectionDto { Name = "Some Title" });
            // Act
            var result = await Controller.Edit(model) as RedirectToActionResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Edit", result.ActionName);
            Assert.Equal("Section", result.ControllerName);
        }

        [Fact]
        public async Task Edit_Post_ApiBadRequest_WithoutErrors_RedirectsToSectionEdit()
        {
            // Arrange
            var model = BuildValidQuizEditVm();
            var exception = new ApiBadRequestException("Something bad happened");

            _apiClientMock
                .Setup(x => x.UpdateQuiz(model.Id, It.IsAny<UpdateQuizWithDetailsDto>()))
                .ThrowsAsync(exception);
            _apiClientMock.Setup(x => x.GetSectionByIdAsync(model.SectionId))
                .ReturnsAsync(new SectionDto { Name = "Some Title" });
            // Act
            var result = await Controller.Edit(model) as RedirectToActionResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Edit", result.ActionName);
            Assert.Equal("Section", result.ControllerName);
        }

        [Fact]
        public async Task Edit_Post_UnexpectedError_RedirectsToSectionEdit()
        {
            // Arrange
            var model = BuildValidQuizEditVm();

            _apiClientMock
                .Setup(x => x.UpdateQuiz(model.Id, It.IsAny<UpdateQuizWithDetailsDto>()))
                .ThrowsAsync(new Exception("Unexpected"));

            _apiClientMock.Setup(x => x.GetSectionByIdAsync(model.SectionId))
                .ReturnsAsync(new SectionDto { Name = "Some Title" });
            // Act
            var result = await Controller.Edit(model) as RedirectToActionResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Edit", result.ActionName);
            Assert.Equal("Section", result.ControllerName);
        }

        #endregion

        #region GET Delete

        [Fact]
        public async Task Delete_Success_RedirectsToEditSection()
        {
            // Arrange
            var quizId = Guid.NewGuid();
            var sectionId = Guid.NewGuid();
            var courseSlug = "test-course";

            _apiClientMock.Setup(x => x.DeleteQuiz(quizId)).Returns(Task.CompletedTask);

            // Act
            var result = await Controller.Delete(quizId, sectionId, courseSlug) as RedirectToActionResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Edit", result.ActionName);
            Assert.Equal("Section", result.ControllerName);
            Assert.Equal(sectionId, result.RouteValues["sectionId"]);
            Assert.Equal(courseSlug, result.RouteValues["courseSlug"]);
        }

        [Fact]
        public async Task Delete_ApiBadRequest_RedirectsToEditSectionWithError()
        {
            // Arrange
            var quizId = Guid.NewGuid();
            var sectionId = Guid.NewGuid();
            var courseSlug = "test-course";

            _apiClientMock
                .Setup(x => x.DeleteQuiz(quizId))
                .ThrowsAsync(new ApiBadRequestException("Quiz cannot be deleted."));

            // Act
            var result = await Controller.Delete(quizId, sectionId, courseSlug) as RedirectToActionResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Edit", result.ActionName);
            Assert.Equal("Section", result.ControllerName);
            Assert.Equal(sectionId, result.RouteValues["sectionId"]);
            Assert.Equal(courseSlug, result.RouteValues["courseSlug"]);
        }

        #endregion

        private static QuizEditVm BuildValidQuizEditVm()
        {
            return new QuizEditVm
            {
                Id = Guid.NewGuid(),
                Title = "Updated Quiz",
                Description = "Updated Description",
                TimeLimit = 30,
                PassingScore = 80,
                SectionId = Guid.NewGuid(),
                CourseSlug = "updated-course",
                QuizQuestions = new List<QuizEditQuestionVm>
                {
                    new QuizEditQuestionVm
                    {
                        Id = Guid.NewGuid(),
                        Question = "Updated Question?",
                        Points = 5,
                        CorrectAnswerIndex = 2,
                        QuizAnswers = new List<QuizEditAnswerVm>
                        {
                            new() { Id = Guid.NewGuid(), AnswerText = "A1" },
                            new() { Id = Guid.NewGuid(), AnswerText = "A2" },
                            new() { Id = Guid.NewGuid(), AnswerText = "A3" },
                            new() { Id = Guid.NewGuid(), AnswerText = "A4" },
                        },
                    },
                },
            };
        }
    }
}
