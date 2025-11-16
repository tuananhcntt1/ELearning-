using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ELearningUI.UnitTest.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestPlatform.ObjectModel.DataCollection;
using Moq;
using Newtonsoft.Json;
using WebApp.ApiClients;
using WebApp.Areas.Admin.Controllers;
using WebApp.DTOs.Lesson;
using WebApp.DTOs.Section;
using WebApp.Interfaces;
using WebApp.ViewModels.Lesson;

namespace ELearningUI.UnitTest.AdminControllers
{
    public class AdminLessonControllerTests : ControllerTestBase<LessonController>
    {
        private readonly Mock<IELearningApiClient> _apiClientMock;

        public AdminLessonControllerTests()
            : base(mapper =>
            {
                var apiClientMock = new Mock<IELearningApiClient>();
                var controller = new LessonController(apiClientMock.Object, mapper);
                return controller;
            })
        {
            _apiClientMock = new Mock<IELearningApiClient>();
            Controller = new LessonController(_apiClientMock.Object, Mapper)
            {
                TempData = Controller.TempData // Preserve base class TempData
            };
        }

        #region Create
        [Fact]
        public async Task Get_Create_ReturnsViewWithCorrectModel()
        {
            // Arrange
            var sectionId = Guid.NewGuid();
            var courseSlug = "course-slug";

            var courseId = Guid.NewGuid();

            var sectionDto = new SectionDto
            {
                Id = sectionId,
                CourseId = courseId,
                Name = "Some Title",
                PreviousId = null,
                NextId = null,
                Quiz = new SectionQuizDto
                {
                    Id = Guid.NewGuid(),
                    Description = "Test Quiz",
                    TimeLimit = 30,
                    TotalQuestion = 10,
                    PassingScore = 7
                },
                Lessons = new List<SectionLessonDto>
                {
                    new SectionLessonDto
                    {
                        Id = Guid.NewGuid(),
                        Title = "Lesson 1",
                        Description = "Intro to C#",
                        Slug = "lesson-1",
                        VideoUrl = "https://example.com/video1",
                        Content = "Content of Lesson 1",
                        DurationInMinutes = 10,
                        PreviousId = null,
                        NextId = null
                    }
                },
                CreatedDate = DateTime.UtcNow,
                CreatedBy = Guid.NewGuid(),
                LastModified = DateTime.UtcNow,
                LastModifiedBy = Guid.NewGuid()
            };

            _apiClientMock.Setup(x => x.GetSectionByIdAsync(sectionId))
                .ReturnsAsync(sectionDto);
            // Act
            var result = await Controller.Create(sectionId, courseSlug);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<CreateLessonVm>(viewResult.Model);
            Assert.Equal(sectionId, model.SectionId);
        }

        [Fact]
        public async Task Post_Create_InvalidModel_ReturnsViewAndSetsTempDataError()
        {
            // Arrange
            var sectionId = Guid.NewGuid();
            var courseSlug = "course-slug";
            var vm = new CreateLessonVm(); // missing required fields

            Controller.ModelState.AddModelError("Title", "Title is required");
            Controller.ModelState.AddModelError("DurationInMinutes", "Duration is required");

            _apiClientMock.Setup(x => x.GetSectionByIdAsync(sectionId))
                .ReturnsAsync(new SectionDto { Name = "Some Title" });
            // Act
            var result = await Controller.Create(sectionId, courseSlug, vm);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var returnedModel = Assert.IsType<CreateLessonVm>(viewResult.Model);
            Assert.Equal(vm, returnedModel);

            var errorMessage = Controller.TempData["Error"]?.ToString();
            Assert.NotNull(errorMessage);
            Assert.Contains("ModelState Invalid!", errorMessage);
            Assert.Contains("Title is required", errorMessage);
        }

        [Fact]
        public async Task Post_Create_ValidModel_RedirectsAndSetsTempDataSuccess()
        {
            // Arrange
            var sectionId = Guid.NewGuid();
            var courseSlug = "course-123";
            var vm = new CreateLessonVm
            {
                SectionId = sectionId,
                Title = "Lesson A",
                DurationInMinutes = 20
            };

            var lessonDto = new LessonDto
            {
                Id = Guid.NewGuid(),
                SectionId = sectionId,
                Title = vm.Title
            };

            _apiClientMock
                .Setup(x => x.CreateLessonAsync(It.Is<CreateLessonDto>(dto => dto.Title == vm.Title)))
            .ReturnsAsync(lessonDto);

            _apiClientMock.Setup(x => x.GetSectionByIdAsync(sectionId))
                .ReturnsAsync(new SectionDto { Name = "Some Title" });
            // Act
            var result = await Controller.Create(sectionId, courseSlug, vm);

            // Assert
            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Edit", redirect.ActionName);
            Assert.Equal("Section", redirect.ControllerName);
            Assert.Equal(sectionId, redirect.RouteValues["sectionId"]);
            Assert.Equal(courseSlug, redirect.RouteValues["courseSlug"]);

            var successMessage = Controller.TempData["Success"]?.ToString();
            Assert.Equal("Create Lesson Successfully!", successMessage);
        }

        [Fact]
        public async Task Post_Create_ExceptionThrown_ReturnsViewAndSetsTempDataError()
        {
            // Arrange
            var sectionId = Guid.NewGuid();
            var courseSlug = "course-bug";
            var vm = new CreateLessonVm
            {
                SectionId = sectionId,
                Title = "Faulty Lesson",
                DurationInMinutes = 15
            };

            _apiClientMock
                .Setup(x => x.CreateLessonAsync(It.IsAny<CreateLessonDto>()))
                .ThrowsAsync(new Exception("API failure"));

            _apiClientMock.Setup(x => x.GetSectionByIdAsync(sectionId))
                .ReturnsAsync(new SectionDto { Name = "Some Title" });
            // Act
            var result = await Controller.Create(sectionId, courseSlug, vm);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var returnedModel = Assert.IsType<CreateLessonVm>(viewResult.Model);
            Assert.Equal(vm.Title, returnedModel.Title);

            var errorMessage = Controller.TempData["Error"]?.ToString();
            Assert.Equal("API failure", errorMessage);
        }

        [Fact]
        public async Task Post_Create_SectionFetchFails_ThrowsException()
        {
            // Arrange
            var sectionId = Guid.NewGuid();
            var courseSlug = "course-error";
            var vm = new CreateLessonVm
            {
                SectionId = sectionId,
                Title = "Some Lesson",
                DurationInMinutes = 15
            };

            _apiClientMock.Setup(x => x.GetSectionByIdAsync(sectionId))
                          .ThrowsAsync(new Exception("Section not found"));

            // Act & Assert
            var ex = await Assert.ThrowsAsync<Exception>(() => Controller.Create(sectionId, courseSlug, vm));
            Assert.Equal("Section not found", ex.Message);
        }
        #endregion

        #region Edit
        [Fact]
        public async Task Post_Edit_InvalidModel_ReturnsViewAndTempDataError()
        {
            // Arrange
            var lessonId = Guid.NewGuid();
            var sectionId = Guid.NewGuid();
            var courseSlug = "slug-err";

            var vm = new UpdateLessonVm(); // Invalid: required fields missing

            Controller.ModelState.AddModelError("Title", "Title is required");
            Controller.ModelState.AddModelError("DurationInMinutes", "Duration must be greater than 0");

            _apiClientMock.Setup(x => x.GetSectionByIdAsync(sectionId))
                .ReturnsAsync(new SectionDto { Name = "Some Title" });
            // Act
            var result = await Controller.Edit(lessonId, sectionId, courseSlug, vm);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var returnedModel = Assert.IsType<UpdateLessonVm>(viewResult.Model);

            var error = Controller.TempData["Error"]?.ToString();
            Assert.Contains("ModelState Invalid!", error);
            Assert.Contains("Title is required", error);
        }

        [Fact]
        public async Task Post_Edit_ValidModel_UpdatesLessonAndRedirects()
        {
            // Arrange
            var lessonId = Guid.NewGuid();
            var sectionId = Guid.NewGuid();
            var courseSlug = "update-course";

            var vm = new UpdateLessonVm
            {
                Id = lessonId,
                SectionId = sectionId,
                Title = "Updated Title",
                Slug = "updated-title",
                DurationInMinutes = 15
            };

            var updatedDto = new LessonDto
            {
                Id = lessonId,
                SectionId = sectionId,
                Title = vm.Title
            };

            _apiClientMock.Setup(x => x.UpdateLessonAsync(lessonId, It.IsAny<UpdateLessonDto>()))
                          .ReturnsAsync(updatedDto);

            _apiClientMock.Setup(x => x.GetSectionByIdAsync(sectionId))
                .ReturnsAsync(new SectionDto { Name = "Some Title" });
            // Act
            var result = await Controller.Edit(lessonId, sectionId, courseSlug, vm);

            // Assert
            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Edit", redirect.ActionName);
            Assert.Equal("Section", redirect.ControllerName);
            Assert.Equal(sectionId, redirect.RouteValues["sectionId"]);
            Assert.Equal(courseSlug, redirect.RouteValues["courseSlug"]);

            Assert.Equal("Update Lesson Successfully!", Controller.TempData["Success"]);
        }

        [Fact]
        public async Task Post_Edit_ApiThrows_ReturnsViewAndSetsTempDataError()
        {
            // Arrange
            var lessonId = Guid.NewGuid();
            var sectionId = Guid.NewGuid();
            var courseSlug = "error-course";

            var vm = new UpdateLessonVm
            {
                Id = lessonId,
                SectionId = sectionId,
                Title = "Error Case",
                Slug = "error-case",
                DurationInMinutes = 5
            };

            _apiClientMock.Setup(x => x.UpdateLessonAsync(lessonId, It.IsAny<UpdateLessonDto>()))
                          .ThrowsAsync(new Exception("Update failed"));

            _apiClientMock.Setup(x => x.GetSectionByIdAsync(sectionId))
                .ReturnsAsync(new SectionDto { Name = "Some Title" });
            // Act
            var result = await Controller.Edit(lessonId, sectionId, courseSlug, vm);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var returnedModel = Assert.IsType<UpdateLessonVm>(viewResult.Model);
            Assert.Equal(vm.Title, returnedModel.Title);
            Assert.Equal("Update failed", Controller.TempData["Error"]);
        }

        [Fact]
        public void UpdateLessonVm_ValidationAttributes_WorkAsExpected()
        {
            // Arrange
            var vm = new UpdateLessonVm
            {
                Title = "", // invalid
                DurationInMinutes = 0 // invalid
            };

            var context = new ValidationContext(vm);
            var results = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(vm, context, results, true);

            // Assert
            Assert.False(isValid);
            Assert.Contains(results, r => r.ErrorMessage!.Contains("Title is required"));
            Assert.Contains(results, r => r.ErrorMessage!.Contains("Duration must be greater than 0"));
        }

        [Fact]
        public async Task Edit_Get_ReturnsViewWithCorrectModel()
        {
            // Arrange
            var lessonId = Guid.NewGuid();
            var sectionId = Guid.NewGuid();
            var courseSlug = "some-course";

            var lessonDto = new LessonDto
            {
                Id = lessonId,
                SectionId = sectionId,
                Title = "Original Title",
                DurationInMinutes = 30
            };

            var sectionDto = new SectionDto
            {
                Id = sectionId,
                Name = "Section 1"
            };

            _apiClientMock.Setup(x => x.GetLessonById(lessonId))
                .ReturnsAsync(lessonDto);

            _apiClientMock.Setup(x => x.GetSectionByIdAsync(sectionId))
                .ReturnsAsync(sectionDto);

            // Act
            var result = await Controller.Edit(lessonId, sectionId, courseSlug);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<UpdateLessonVm>(viewResult.Model);

            Assert.Equal(lessonDto.Title, model.Title);
            Assert.Equal(lessonDto.SectionId, model.SectionId);
            Assert.Equal(model.Title, model.OriginalTitle);
            Assert.NotNull(model.JsonLessonVm); // serialized LessonVm

            var deserializedLesson = JsonConvert.DeserializeObject<LessonVm>(model.JsonLessonVm);
            Assert.Equal(model.Title, deserializedLesson.Title);

            Assert.Equal("Section 1", Controller.ViewBag.sectionTitle);
        }

        [Fact]
        public async Task Edit_Get_LessonApiThrows_ThrowsException()
        {
            var lessonId = Guid.NewGuid();
            var sectionId = Guid.NewGuid();
            var courseSlug = "some-course";

            _apiClientMock.Setup(x => x.GetLessonById(lessonId))
                .ThrowsAsync(new Exception("Lesson not found"));

            await Assert.ThrowsAsync<Exception>(() => Controller.Edit(lessonId, sectionId, courseSlug));
        }
        #endregion

        #region Delete
        [Fact]
        public async Task Delete_Success_CallsApiAndRedirectsWithSuccess()
        {
            // Arrange
            var lessonId = Guid.NewGuid();
            var sectionId = Guid.NewGuid();
            var courseSlug = "test-slug";

            _apiClientMock
                .Setup(x => x.DeleteLessonAsync(lessonId))
                .Returns(Task.CompletedTask);

            // Act
            var result = await Controller.Delete(lessonId, sectionId, courseSlug);

            // Assert
            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Edit", redirect.ActionName);
            Assert.Equal("Section", redirect.ControllerName);
            Assert.Equal(courseSlug, redirect.RouteValues["courseSlug"]);
            Assert.Equal(sectionId, redirect.RouteValues["sectionId"]);

            var success = Controller.TempData["Success"]?.ToString();
            Assert.Equal("Delete Lesson Successfully!", success);
        }

        [Fact]
        public async Task Delete_ApiThrows_SetsErrorAndRedirects()
        {
            // Arrange
            var lessonId = Guid.NewGuid();
            var sectionId = Guid.NewGuid();
            var courseSlug = "error-slug";

            _apiClientMock
                .Setup(x => x.DeleteLessonAsync(lessonId))
                .ThrowsAsync(new Exception("Deletion failed"));

            // Act
            var result = await Controller.Delete(lessonId, sectionId, courseSlug);

            // Assert
            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Edit", redirect.ActionName);
            Assert.Equal("Section", redirect.ControllerName);
            Assert.Equal(courseSlug, redirect.RouteValues["courseSlug"]);
            Assert.Equal(sectionId, redirect.RouteValues["sectionId"]);

            var error = Controller.TempData["Error"]?.ToString();
            Assert.Equal("Deletion failed", error);
        }

        #endregion
    }
}
