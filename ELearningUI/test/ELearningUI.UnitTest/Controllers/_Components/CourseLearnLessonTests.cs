using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using WebApp.Controllers;
using WebApp.DTOs.Lesson;
using WebApp.Interfaces;
using WebApp.ViewModels.Lesson;
using WebApp.Views.Shared.Components.CourseLearnLesson;

namespace ELearningUI.UnitTest.Controllers._Components
{
    public class CourseLearnLessonTests
    {
        private readonly Mock<IELearningApiClient> _apiClientMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly CourseLearnLesson _component;

        public CourseLearnLessonTests()
        {
            _apiClientMock = new Mock<IELearningApiClient>();
            _mapperMock = new Mock<IMapper>();
            _component = new CourseLearnLesson(_apiClientMock.Object, _mapperMock.Object);
        }
        [Fact]
        public async Task InvokeAsync_GetLesson_ReturnsViewWithLessonVm()
        {
            // Arrange
            var lessonId = Guid.NewGuid();

            var lessonDto = new LessonDto { Title = "Lesson Title" };
            var lessonVm = new LessonVm { Title = "Lesson Title" };

            var apiClientMock = new Mock<IELearningApiClient>();
            var mapperMock = new Mock<IMapper>();

            apiClientMock.Setup(x => x.GetLessonById(lessonId)).ReturnsAsync(lessonDto);
            mapperMock.Setup(m => m.Map<LessonVm>(lessonDto)).Returns(lessonVm);

            var component = new CourseLearnLesson(apiClientMock.Object, mapperMock.Object);

            // Act
            var result = await component.InvokeAsync(lessonId);

            // Assert
            var viewResult = Assert.IsType<ViewViewComponentResult>(result);
            var model = Assert.IsAssignableFrom<LessonVm>(viewResult.ViewData?.Model);
            Assert.Equal("Lesson Title", model.Title);

            apiClientMock.Verify(x => x.GetLessonById(lessonId), Times.Once);
            mapperMock.Verify(m => m.Map<LessonVm>(lessonDto), Times.Once);
        }
    }
}
