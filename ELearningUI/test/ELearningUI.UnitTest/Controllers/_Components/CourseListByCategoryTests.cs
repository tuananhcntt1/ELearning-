using AutoMapper;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using WebApp.DTOs;
using WebApp.DTOs.Course;
using WebApp.DTOs.Enums;
using WebApp.Interfaces;
using WebApp.ViewModels.Course;
using WebApp.Views.Shared.Components.CourseListByCategory;

namespace ELearningUI.UnitTest.Controllers._Components
{
    public class CourseListByCategoryTests
    {
        private readonly Mock<IMapper> _mapperMock;
        private readonly Mock<IELearningApiClient> _apiClientMock;
        private readonly CourseListByCategory _viewComponent;

        public CourseListByCategoryTests()
        {
            _mapperMock = new Mock<IMapper>();
            _apiClientMock = new Mock<IELearningApiClient>();
            _viewComponent = new CourseListByCategory(_mapperMock.Object, _apiClientMock.Object);
        }

        [Fact]
        public async Task InvokeAsync_ReturnsViewWithMappedCourses()
        {
            // Arrange
            var categoryId = Guid.NewGuid();

            var courseDtos = new List<CourseDto>
        {
            new CourseDto { Id = Guid.NewGuid(), Title = "Course 1" },
            new CourseDto { Id = Guid.NewGuid(), Title = "Course 2" }
        };

            var pagedResult = new PagedResult<CourseDto>
            {
                Items = courseDtos,
                Metadata = new PagingMetadata
                {
                    TotalCount = 2,
                    CurrentPage = 1,
                    PageSize = 10,
                    TotalPages = 1,
                    HasNext = false,
                    HasPrevious = false
                }
            };

            var courseVms = new List<CourseVm>
        {
            new CourseVm
            {
                Id = courseDtos[0].Id,
                Title = "Course 1",
                Description = "Desc 1",
                ShortDescription = "Short 1",
                Slug = "course-1",
                ImageUrl = "img1.jpg",
                InstructorId = Guid.NewGuid(),
                InstructorName = "Instructor 1",
                CategoryId = categoryId,
                CategoryName = "Category",
                TotalLesson = 10,
                DurationInHours = 5,
                Level = CourseLevel.Beginner,
                CreatedDate = DateTime.UtcNow,
                CreatedBy = Guid.NewGuid(),
                //LearningProgress = 0
            },
            new CourseVm
            {
                Id = courseDtos[1].Id,
                Title = "Course 2",
                Description = "Desc 2",
                ShortDescription = "Short 2",
                Slug = "course-2",
                ImageUrl = "img2.jpg",
                InstructorId = Guid.NewGuid(),
                InstructorName = "Instructor 2",
                CategoryId = categoryId,
                CategoryName = "Category",
                TotalLesson = 12,
                DurationInHours = 7,
                Level = CourseLevel.Intermediate,
                CreatedDate = DateTime.UtcNow,
                CreatedBy = Guid.NewGuid(),
                //LearningProgress = 0
            }
        };

            _apiClientMock
                .Setup(api => api.GetCourseList(It.Is<CourseListQueryDto>(q => q.CategoryId == categoryId)))
                .ReturnsAsync(pagedResult);

            _mapperMock
                .Setup(m => m.Map<List<CourseVm>>(courseDtos))
                .Returns(courseVms);

            // Act
            var result = await _viewComponent.InvokeAsync(categoryId);

            // Assert
            var viewResult = Assert.IsType<ViewViewComponentResult>(result);
            var model = Assert.IsAssignableFrom<List<CourseVm>>(viewResult.ViewData!.Model);
            Assert.Equal(2, model.Count);
            Assert.Equal("Course 1", model[0].Title);
            Assert.Equal("Course 2", model[1].Title);
        }
    }
}
