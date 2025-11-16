using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningUI.UnitTest.Controllers;
using Microsoft.AspNetCore.Mvc;
using WebApp.Areas.Admin.Controllers;
using WebApp.DTOs.Course;
using WebApp.DTOs.Section;
using WebApp.Interfaces;
using WebApp.ViewModels.Section;

namespace ELearningUI.UnitTest.AdminControllers
{
    public class AdminSectionControllerTests : ControllerTestBase<SectionController>
    {
        private readonly Mock<IELearningApiClient> _apiClientMock;

        public AdminSectionControllerTests()
            : base(mapper =>
            {
                var apiClientMock = new Mock<IELearningApiClient>();
                var controller = new SectionController(apiClientMock.Object, mapper);
                return controller;
            })
        {
            _apiClientMock = new Mock<IELearningApiClient>();
            Controller = new SectionController(_apiClientMock.Object, Mapper)
            {
                TempData = Controller.TempData // Preserve base class TempData
            };
        }

        [Fact]
        public async Task Create_Get_ReturnsViewWithModel()
        {
            // Arrange
            var courseId = Guid.NewGuid();
            var courseSlug = "course-slug";

            _apiClientMock.Setup(x => x.GetCourseDetails(courseSlug))
                .ReturnsAsync(new CourseDetailDto { Title = "Some Title" });


            // Act
            var result = await Controller.Create(courseId, courseSlug);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<CreateSectionVm>(viewResult.Model);
            Assert.Equal(courseId, model.CourseId);
        }

        #region Create
        [Fact]
        public async Task Create_Post_ValidModel_MapsCorrectly_AndRedirects()
        {
            // Arrange
            var vm = new CreateSectionVm
            {
                CourseId = Guid.NewGuid(),
                Name = "Introduction",
                PreviousId = Guid.NewGuid(),
                NextId = Guid.NewGuid()
            };

            CreateSectionDto? capturedDto = null;
            _apiClientMock.Setup(x => x.CreateSectionAsync(It.IsAny<CreateSectionDto>()))
                .Callback<CreateSectionDto>(dto => capturedDto = dto)
                .Returns(Task.CompletedTask);

            _apiClientMock.Setup(x => x.GetCourseDetails("course-slug"))
                .ReturnsAsync(new CourseDetailDto { Title = "Some Title" });


            // Act
            var result = await Controller.Create(vm.CourseId, "course-slug", vm);

            // Assert
            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Edit", redirect.ActionName);
            Assert.Equal("Course", redirect.ControllerName);

            Assert.NotNull(capturedDto);
            Assert.Equal(vm.CourseId, capturedDto!.CourseId);
            Assert.Equal(vm.Name, capturedDto.Name);
            Assert.Equal(vm.PreviousId, capturedDto.PreviousId);
            Assert.Equal(vm.NextId, capturedDto.NextId);
        }

        [Fact]
        public async Task Create_Post_InvalidModelState_ReturnsView()
        {
            // Arrange
            Controller.ModelState.AddModelError("Name", "Required");

            var vm = new CreateSectionVm
            {
                CourseId = Guid.NewGuid(),
                Name = "", // Invalid
                PreviousId = null,
                NextId = null
            };

            // Act
            var result = await Controller.Create(vm.CourseId, "slug", vm);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<CreateSectionVm>(viewResult.Model);
            Assert.Equal(vm.CourseId, model.CourseId);
            Assert.Equal(vm.Name, model.Name);
        }
        [Fact]
        public async Task Create_Post_ExceptionThrown_ReturnsViewWithModel()
        {
            // Arrange
            var vm = new CreateSectionVm
            {
                CourseId = Guid.NewGuid(),
                Name = "Section A",
                PreviousId = null,
                NextId = null
            };

            _apiClientMock.Setup(x => x.CreateSectionAsync(It.IsAny<CreateSectionDto>()))
                .ThrowsAsync(new Exception("API error"));

            // Act
            var result = await Controller.Create(vm.CourseId, "slug", vm);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.Equal(vm, viewResult.Model);
        }

        #endregion

        #region Edit
        [Fact]
        public async Task Edit_Post_ValidModel_MapsCorrectly_AndRedirects()
        {
            // Arrange
            var vm = new UpdateSectionVm
            {
                Id = Guid.NewGuid(),
                CourseId = Guid.NewGuid(),
                Name = "Updated Section",
                PreviousId = Guid.NewGuid(),
                NextId = Guid.NewGuid()
            };

            UpdateSectionDto? capturedDto = null;
            _apiClientMock.Setup(x => x.GetCourseDetails("slug"))
                .ReturnsAsync(new CourseDetailDto { Title = "Some Title" });

            _apiClientMock.Setup(x => x.UpdateSectionAsync(vm.Id, It.IsAny<UpdateSectionDto>()))
                .Callback<Guid, UpdateSectionDto>((id, dto) => capturedDto = dto)
                .Returns(Task.CompletedTask);

            // Act
            var result = await Controller.Edit(vm.Id, "slug", vm);

            // Assert
            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Edit", redirect.ActionName);
            Assert.Equal("Course", redirect.ControllerName);

            Assert.NotNull(capturedDto);
            Assert.Equal(vm.Id, capturedDto!.Id);
            Assert.Equal(vm.CourseId, capturedDto.CourseId);
            Assert.Equal(vm.Name, capturedDto.Name);
            Assert.Equal(vm.PreviousId, capturedDto.PreviousId);
            Assert.Equal(vm.NextId, capturedDto.NextId);
        }

        [Fact]
        public async Task Edit_Post_InvalidModelState_ReturnsViewWithModel()
        {
            // Arrange
            Controller.ModelState.AddModelError("Name", "Required");

            var vm = new UpdateSectionVm
            {
                Id = Guid.NewGuid(),
                CourseId = Guid.NewGuid(),
                Name = "", // Invalid
                PreviousId = null,
                NextId = null
            };

            _apiClientMock.Setup(x => x.GetCourseDetails("slug"))
                .ReturnsAsync(new CourseDetailDto { Title = "Some Title" });

            // Act
            var result = await Controller.Edit(vm.Id, "slug", vm);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<UpdateSectionVm>(viewResult.Model);
            Assert.Equal(vm.Id, model.Id);
            Assert.Equal(vm.CourseId, model.CourseId);
        }

        [Fact]
        public async Task Edit_Post_ExceptionThrown_ReturnsViewWithModel()
        {
            // Arrange
            var vm = new UpdateSectionVm
            {
                Id = Guid.NewGuid(),
                CourseId = Guid.NewGuid(),
                Name = "Valid",
                PreviousId = null,
                NextId = null
            };
            _apiClientMock.Setup(x => x.GetCourseDetails("slug"))
                .ReturnsAsync(new CourseDetailDto { Title = "Some Title" });

            _apiClientMock.Setup(x => x.UpdateSectionAsync(vm.Id, It.IsAny<UpdateSectionDto>()))
                .ThrowsAsync(new Exception("Something went wrong"));

            // Act
            var result = await Controller.Edit(vm.Id, "slug", vm);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.Equal(vm, viewResult.Model);
        }

        #endregion

        #region Delete
        [Fact]
        public async Task Delete_Success_Redirects()
        {
            // Arrange
            var sectionId = Guid.NewGuid();
            _apiClientMock.Setup(x => x.DeleteSectionAsync(sectionId))
                .Returns(Task.CompletedTask);

            // Act
            var result = await Controller.Delete(sectionId, "slug");

            // Assert
            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Edit", redirect.ActionName);
            Assert.Equal("Course", redirect.ControllerName);
        }

        [Fact]
        public async Task Delete_ExceptionThrown_Redirects()
        {
            // Arrange
            var sectionId = Guid.NewGuid();
            _apiClientMock.Setup(x => x.DeleteSectionAsync(sectionId))
                .ThrowsAsync(new Exception("delete failed"));

            // Act
            var result = await Controller.Delete(sectionId, "slug");

            // Assert
            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Edit", redirect.ActionName);
            Assert.Equal("Course", redirect.ControllerName);
        }

        #endregion
    }
}
