using System.Threading.Tasks;
using ELearningUI.UnitTest.AdminControllers.helpers;
using ELearningUI.UnitTest.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using WebApp.ApiClients;
using WebApp.Areas.Admin.Controllers;
using WebApp.DTOs.Lesson;
using WebApp.DTOs.LessonMaterial;
using WebApp.DTOs.Section;
using WebApp.Interfaces;
using WebApp.ViewModels.LessonMaterial;

namespace ELearningUI.UnitTest.AdminControllers
{

    public class AdminLessonMaterialControllerTetsts : ControllerTestBase<LessonMaterialController>
    {
        private readonly Mock<IELearningApiClient> _apiClientMock;

        public AdminLessonMaterialControllerTetsts()
            : base(mapper =>
            {
                var apiClientMock = new Mock<IELearningApiClient>();
                var controller = new LessonMaterialController(apiClientMock.Object, mapper);
                return controller;
            })
        {
            _apiClientMock = new Mock<IELearningApiClient>();
            Controller = new LessonMaterialController(_apiClientMock.Object, Mapper)
            {
                TempData = Controller.TempData // Preserve base class TempData
            };
        }
        #region Create
        [Fact]
        public async Task Create_Get_ReturnsViewWithViewModel()
        {
            // Arrange
            var lessonId = Guid.NewGuid();
            var sectionId = Guid.NewGuid();
            var courseSlug = "course-slug";


            _apiClientMock.Setup(x => x.GetLessonById(lessonId))
                .ReturnsAsync(new LessonDto { Title = "Some Title" });
            // Act
            var result = await Controller.Create(lessonId, sectionId, courseSlug);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<CreateLessonMaterialVm>(viewResult.Model);
            Assert.Equal(lessonId, model.LessonId);
        }

        [Fact]
        public async Task Create_Post_InvalidModelState_ReturnsViewWithErrors()
        {
            // Arrange
            var lessonId = Guid.NewGuid();
            var sectionId = Guid.NewGuid();
            var courseSlug = "course-slug";

            var vm = new CreateLessonMaterialVm { LessonId = lessonId };

            Controller.ModelState.AddModelError("File", "Please select a file to upload.");


            _apiClientMock.Setup(x => x.GetLessonById(lessonId))
                .ReturnsAsync(new LessonDto { Title = "Some Title" });
            // Act
            var result = await Controller.Create(lessonId, sectionId, courseSlug, vm);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var returnedVm = Assert.IsType<CreateLessonMaterialVm>(viewResult.Model);
            Assert.Equal(vm, returnedVm);
        }

        [Fact]
        public async Task Create_Post_ValidModel_RedirectsToEdit()
        {
            // Arrange
            var lessonId = Guid.NewGuid();
            var sectionId = Guid.NewGuid();
            var courseSlug = "course-slug";

            var fileMock = new Mock<IFormFile>();
            fileMock.Setup(f => f.Length).Returns(1);

            var vm = new CreateLessonMaterialVm
            {
                LessonId = lessonId,
                File = fileMock.Object
            };

            var dto = new LessonMaterialDto
            {
                Id = Guid.NewGuid(),
                LessonId = lessonId,
                Title = "title",
                FileUrl = "url",
                CreatedDate = DateTime.UtcNow,
                CreatedBy = Guid.NewGuid()
            };

            _apiClientMock
                .Setup(api => api.CreateLessonMaterialAsync(It.IsAny<CreateLessonMaterialDto>()))
            .ReturnsAsync(dto);

            _apiClientMock.Setup(x => x.GetLessonById(lessonId))
                .ReturnsAsync(new LessonDto { Title = "Some Title" });
            // Act
            var result = await Controller.Create(lessonId, sectionId, courseSlug, vm);

            // Assert
            var redirectResult = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Edit", redirectResult.ActionName);
            Assert.Equal("Lesson", redirectResult.ControllerName);
            Assert.Equal(courseSlug, redirectResult.RouteValues["courseSlug"]);
            Assert.Equal(sectionId, redirectResult.RouteValues["sectionId"]);
            Assert.Equal(lessonId, redirectResult.RouteValues["lessonId"]);
        }

        [Fact]
        public async Task Create_Post_ExceptionThrown_ReturnsViewWithError()
        {
            // Arrange
            var lessonId = Guid.NewGuid();
            var sectionId = Guid.NewGuid();
            var courseSlug = "course-slug";

            var fileMock = new Mock<IFormFile>();
            fileMock.Setup(f => f.Length).Returns(1);

            var vm = new CreateLessonMaterialVm
            {
                LessonId = lessonId,
                File = fileMock.Object
            };

            _apiClientMock
                .Setup(api => api.CreateLessonMaterialAsync(It.IsAny<CreateLessonMaterialDto>()))
                .ThrowsAsync(new Exception("API error"));

            _apiClientMock.Setup(x => x.GetLessonById(lessonId))
                .ReturnsAsync(new LessonDto { Title = "Some Title" });
            // Act
            var result = await Controller.Create(lessonId, sectionId, courseSlug, vm);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var returnedVm = Assert.IsType<CreateLessonMaterialVm>(viewResult.Model);
            Assert.Equal(vm, returnedVm);
        }

        #endregion

        #region Download
        [Fact]
        public async Task OnGetDownloadFile_Success_ReturnsFile()
        {
            var fileUrl = "https://example.com/files/doc.pdf";
            var bytes = new byte[] { 1, 2, 3 };
            var mediaType = "application/pdf";

            var handlerMock = new Mock<HttpMessageHandler>();
            handlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>("SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new ByteArrayContent(bytes)
                    {
                        Headers = { ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(mediaType) }
                    }
                });

            var httpClient = new HttpClient(handlerMock.Object);
            var controller = new TestableLessonMaterialController(_apiClientMock.Object, Mapper, httpClient)
            {
                TempData = Controller.TempData
            };

            var result = await controller.OnGetDownloadFile(fileUrl);

            var fileResult = Assert.IsType<FileContentResult>(result);
            Assert.Equal(bytes, fileResult.FileContents);
            Assert.Equal(mediaType, fileResult.ContentType);
            Assert.Equal("doc.pdf", fileResult.FileDownloadName);
        }

        #endregion

        #region Delete
        [Fact]
        public async Task Delete_Success_RedirectsToEdit()
        {
            var lessonMaterialId = Guid.NewGuid();
            var lessonId = Guid.NewGuid();
            var sectionId = Guid.NewGuid();
            var courseSlug = "slug";

            var result = await Controller.Delete(lessonMaterialId, lessonId, sectionId, courseSlug);

            _apiClientMock.Verify(x => x.DeleteLessonMaterialAsync(lessonMaterialId), Times.Once);
            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Edit", redirect.ActionName);
            Assert.Equal("Lesson", redirect.ControllerName);
        }

        [Fact]
        public async Task Delete_Throws_RedirectsToEdit()
        {
            var lessonMaterialId = Guid.NewGuid();
            var lessonId = Guid.NewGuid();
            var sectionId = Guid.NewGuid();
            var courseSlug = "slug";

            _apiClientMock
                .Setup(x => x.DeleteLessonMaterialAsync(lessonMaterialId))
                .ThrowsAsync(new Exception("delete failed"));

            var result = await Controller.Delete(lessonMaterialId, lessonId, sectionId, courseSlug);

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Edit", redirect.ActionName);
        }

        #endregion
    }
}
