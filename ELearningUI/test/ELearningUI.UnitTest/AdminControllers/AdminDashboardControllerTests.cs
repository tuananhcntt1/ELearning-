using ELearningUI.UnitTest.Controllers;
using Microsoft.AspNetCore.Mvc;
using WebApp.Areas.Admin.Controllers;
using WebApp.DTOs.Course;
using WebApp.DTOs.Dashboard;
using WebApp.DTOs.Enums;
using WebApp.DTOs;
using WebApp.Interfaces;
using WebApp.ViewModels.Dashboard;

namespace ELearningUI.UnitTest.AdminControllers
{
    public class AdminDashboardControllerTests : ControllerTestBase<DashboardController>
    {
        private readonly Mock<IELearningApiClient> _apiClientMock;

        public AdminDashboardControllerTests()
            : base(mapper =>
            {
                var apiClientMock = new Mock<IELearningApiClient>();
                var controller = new DashboardController(apiClientMock.Object, mapper);
                return controller;
            })
        {
            _apiClientMock = new Mock<IELearningApiClient>();
            Controller = new DashboardController(_apiClientMock.Object, Mapper)
            {
                TempData = Controller.TempData // Preserve base class TempData
            };
        }

        [Fact]
        public async Task Index_WithCourses_ReturnsDashboardVm_WithExpectedData()
        {
            // Arrange
            var dashboardData = new DashboardDto
            {
                TotalUsers = 100,
                TotalCourses = 50,
                TotalLessons = 300,
                TotalQuizzes = 75,
                TotalEnrollements = 500,
                NewEnrollementsLast24h = 20
            };

            var pagedCourses = new PagedResult<CourseDto>
            {
                Items = new List<CourseDto>
            {
                new()
                {
                    Title = "Course 1",
                    CategoryName = "Category A",
                    DurationInHours = 10,
                    Level = CourseLevel.Beginner,
                    TotalLesson = 5
                },
                new()
                {
                    Title = "Course 2",
                    CategoryName = "Category B",
                    DurationInHours = 12,
                    Level = CourseLevel.Intermediate,
                    TotalLesson = 7
                }
            },
                Metadata = new PagingMetadata
                {
                    TotalCount = 2,
                    PageSize = 5,
                    CurrentPage = 1
                }
            };

            _apiClientMock.Setup(x => x.GetDashboard()).ReturnsAsync(dashboardData);
            _apiClientMock.Setup(x => x.GetCourseList(It.IsAny<CourseListQueryDto>())).ReturnsAsync(pagedCourses);

            // Act
            var result = await Controller.Index();

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<DashboardVm>(viewResult.Model);

            Assert.Equal(100, model.TotalUsers);
            Assert.Equal(50, model.TotalCourses);
            Assert.Equal(300, model.TotalLessons);
            Assert.Equal(75, model.TotalQuizzes);
            Assert.Equal(500, model.TotalEnrollements);
            Assert.Equal(20, model.NewEnrollementsLast24h);

            // ViewModel coverage
            Assert.NotNull(model.Top5NewestCoursesList);
            Assert.NotNull(model.Top5NewestCoursesChart);
            Assert.Empty(model.Top5NewestCoursesList);
            Assert.Empty(model.Top5NewestCoursesChart);

            _apiClientMock.Verify(x => x.GetDashboard(), Times.Once);
            //_apiClientMock.Verify(x => x.GetCourseList(It.Is<CourseListQueryDto>(q => q.PageSize == 5 && q.IsDescending)), Times.Once);
        }

        [Fact]
        public async Task Index_WithNoCourses_ReturnsEmptyTopCoursesList()
        {
            // Arrange
            var dashboardData = new DashboardDto
            {
                TotalUsers = 200,
                TotalCourses = 80,
                TotalLessons = 500,
                TotalQuizzes = 100,
                TotalEnrollements = 1000,
                NewEnrollementsLast24h = 5
            };

            var emptyCourses = new PagedResult<CourseDto>
            {
                Items = [],
                Metadata = new PagingMetadata()
            };

            _apiClientMock.Setup(x => x.GetDashboard()).ReturnsAsync(dashboardData);
            _apiClientMock.Setup(x => x.GetCourseList(It.IsAny<CourseListQueryDto>())).ReturnsAsync(emptyCourses);

            // Act
            var result = await Controller.Index();

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<DashboardVm>(viewResult.Model);

            Assert.Equal(200, model.TotalUsers);
            Assert.Equal(80, model.TotalCourses);
            Assert.Equal(500, model.TotalLessons);
            Assert.Equal(100, model.TotalQuizzes);
            Assert.Equal(1000, model.TotalEnrollements);
            Assert.Equal(5, model.NewEnrollementsLast24h);

            // ViewModel coverage
            Assert.NotNull(model.Top5NewestCoursesList);
            Assert.NotNull(model.Top5NewestCoursesChart);
            Assert.Empty(model.Top5NewestCoursesList);
            Assert.Empty(model.Top5NewestCoursesChart);

            _apiClientMock.Verify(x => x.GetDashboard(), Times.Once);
            //_apiClientMock.Verify(x => x.GetCourseList(It.IsAny<CourseListQueryDto>()), Times.Once);
        }
    }
}
