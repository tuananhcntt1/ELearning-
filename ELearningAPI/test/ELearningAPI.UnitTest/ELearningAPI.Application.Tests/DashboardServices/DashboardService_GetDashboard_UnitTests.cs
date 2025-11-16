using System.Linq.Expressions;
using AutoMapper;
using ELearningAPI.Application.DTOs.Dashboard;
using ELearningAPI.Application.Services;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Enums;
using ELearningAPI.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.DashboardServices
{
    public class DashboardService_GetDashboard_UnitTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<ILogger<DashboardService>> _loggerMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly DashboardService _service;

        public DashboardService_GetDashboard_UnitTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _loggerMock = new Mock<ILogger<DashboardService>>();
            _mapperMock = new Mock<IMapper>();
            _service = new DashboardService(_unitOfWorkMock.Object, _loggerMock.Object, _mapperMock.Object);
        }

        [Fact]
        public async Task GetDashboard_ReturnsCorrectDashboardDto()
        {
            // Arrange
            var validCategory = new Category { Id = Guid.NewGuid(), Name = "Valid", IsDeleted = false };
            var courses = new List<Course>
                {
                    new() { Id = Guid.NewGuid(), Title = "Course 1", CreatedDate = DateTime.Now, Category = validCategory, UserCourses = new List<UserCourse>(), Level = CourseLevel.Beginner },
                    new() { Id = Guid.NewGuid(), Title = "Course 2", CreatedDate = DateTime.Now, Category = validCategory, UserCourses = new List<UserCourse>(), Level = CourseLevel.Intermediate }
                };
            SetupRepositoriesWithCounts(100, 2, 200, 50, 300, 15);
            SetupTop5Courses(courses);

            // Act
            var result = await _service.GetDashboard();

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(100, result.Data!.TotalUsers);
            Assert.Equal(2, result.Data.TotalCourses);
            Assert.Equal(200, result.Data.TotalEnrollements);
            Assert.Equal(50, result.Data.TotalQuizzes);
            Assert.Equal(300, result.Data.TotalLessons);
            Assert.Equal(15, result.Data.NewEnrollementsLast24h);

            Assert.NotNull(result.Data.Top5NewestCoursesList);
            Assert.NotNull(result.Data.Top5NewestCoursesChart);
            Assert.Equal(2, result.Data.Top5NewestCoursesList.Count());
            Assert.Equal(2, result.Data.Top5NewestCoursesChart.Count());
        }

        [Fact]
        public async Task GetDashboard_AllCountsZero_ReturnsZeroDashboardDto()
        {
            var validCategory = new Category { Id = Guid.NewGuid(), Name = "Valid", IsDeleted = false };
            SetupRepositoriesWithCounts(0, 0, 0, 0, 0, 0);
            SetupTop5Courses(new List<Course>(), new List<DashboardCourseRecord>());

            var result = await _service.GetDashboard();

            Assert.True(result.IsSuccess);
            Assert.All(new[] {
                    result.Data!.TotalUsers,
                    result.Data.TotalCourses,
                    result.Data.TotalEnrollements,
                    result.Data.TotalQuizzes,
                    result.Data.TotalLessons,
                    result.Data.NewEnrollementsLast24h
                }, count => Assert.Equal(0, count));
            Assert.Empty(result.Data.Top5NewestCoursesList);
            Assert.Empty(result.Data.Top5NewestCoursesChart);
        }

        [Fact]
        public async Task GetDashboard_OnlyNewEnrollmentsUseFilter()
        {
            var validCategory = new Category { Id = Guid.NewGuid(), Name = "Valid", IsDeleted = false };
            var enrollmentRepo = new Mock<IRepository<UserCourse, Guid>>();
            enrollmentRepo.Setup(r => r.CountAsync(null)).ReturnsAsync(123);
            enrollmentRepo.Setup(r => r.CountAsync(It.IsAny<Expression<Func<UserCourse, bool>>>())).ReturnsAsync(10);

            SetupRepositoriesWithCounts(1, 1, 123, 1, 1, 10, enrollmentRepo);
            SetupTop5Courses();

            await _service.GetDashboard();

            // Verify CountAsync with a filter was called once
            enrollmentRepo.Verify(r => r.CountAsync(
                It.Is<Expression<Func<UserCourse, bool>>>(expr => expr != null)), Times.Once);

            // Verify CountAsync without a filter (null) was called once
            enrollmentRepo.Verify(r => r.CountAsync(null), Times.Once);
        }

        [Fact]
        public async Task GetDashboard_Top5Courses_LessThan5Courses()
        {
            var validCategory = new Category { Id = Guid.NewGuid(), Name = "Valid", IsDeleted = false };
            var courses = new List<Course>
                {
                    new() {
                        Id = Guid.NewGuid(),
                        Title = "Course 1",
                        CreatedDate = DateTime.Now,
                        Category = validCategory,
                        UserCourses = [
                            new UserCourse { Status = UserCourseStatus.Completed },
                            new UserCourse { Status = UserCourseStatus.InProgress }
                        ]
                    }
                };

            var mappedRecords = new List<DashboardCourseRecord>
                {
                    new() { }
                };

            SetupRepositoriesWithCounts(10, 1, 20, 5, 30, 3);
            SetupTop5Courses(courses, mappedRecords);

            var result = await _service.GetDashboard();

            Assert.Single(result.Data!.Top5NewestCoursesList);
            Assert.Single(result.Data.Top5NewestCoursesChart);
            var chart = result.Data.Top5NewestCoursesChart.First();
            Assert.Equal("Course 1", chart.CourseTitle);
            Assert.Equal(2, chart.TotalEnrolled);
            Assert.Equal(1, chart.CourseCompleted);
            Assert.Equal(1, chart.CourseInProgress);
        }

        [Fact]
        public async Task GetDashboard_Top5Courses_NoEnrollments()
        {
            var validCategory = new Category { Id = Guid.NewGuid(), Name = "Valid", IsDeleted = false };
            var courses = new List<Course>
                {
                    new() {
                        Id = Guid.NewGuid(),
                        Title = "Course 1",
                        CreatedDate = DateTime.Now,
                        Category = validCategory,
                        UserCourses = [] // No enrollments
                    }
                };
            var mappedRecords = new List<DashboardCourseRecord>
                {
                    new() { }
                };

            SetupRepositoriesWithCounts(10, 1, 20, 5, 30, 3);
            SetupTop5Courses(courses, mappedRecords);

            var result = await _service.GetDashboard();

            Assert.Single(result.Data!.Top5NewestCoursesList);
            Assert.Single(result.Data.Top5NewestCoursesChart);
            var chart = result.Data.Top5NewestCoursesChart.First();
            Assert.Equal("Course 1", chart.CourseTitle);
            Assert.Equal(0, chart.TotalEnrolled);
            Assert.Equal(0, chart.CourseCompleted);
            Assert.Equal(0, chart.CourseInProgress);
        }

        private void SetupRepositoriesWithCounts(
            int users, int courses, int enrollments, int quizzes, int lessons, int newEnrollments,
            Mock<IRepository<UserCourse, Guid>>? enrollmentRepoMock = null)
        {
            var userRepo = new Mock<IRepository<DomainUser, Guid>>();
            var courseRepo = new Mock<IRepository<Course, Guid>>();
            var quizRepo = new Mock<IRepository<Quiz, Guid>>();
            var lessonRepo = new Mock<IRepository<Lesson, Guid>>();

            enrollmentRepoMock ??= new Mock<IRepository<UserCourse, Guid>>();

            userRepo.Setup(r => r.CountAsync(null)).ReturnsAsync(users);
            courseRepo.Setup(r => r.CountAsync(null)).ReturnsAsync(courses);
            enrollmentRepoMock.Setup(r => r.CountAsync(null)).ReturnsAsync(enrollments);
            quizRepo.Setup(r => r.CountAsync(null)).ReturnsAsync(quizzes);
            lessonRepo.Setup(r => r.CountAsync(null)).ReturnsAsync(lessons);
            enrollmentRepoMock.Setup(r => r.CountAsync(It.Is<Expression<Func<UserCourse, bool>>>(expr => expr != null)))
                      .ReturnsAsync(newEnrollments);

            _unitOfWorkMock.Setup(u => u.GetRepository<DomainUser, Guid>()).Returns(userRepo.Object);
            _unitOfWorkMock.Setup(u => u.GetRepository<Course, Guid>()).Returns(courseRepo.Object);
            _unitOfWorkMock.Setup(u => u.GetRepository<UserCourse, Guid>()).Returns(enrollmentRepoMock.Object);
            _unitOfWorkMock.Setup(u => u.GetRepository<Quiz, Guid>()).Returns(quizRepo.Object);
            _unitOfWorkMock.Setup(u => u.GetRepository<Lesson, Guid>()).Returns(lessonRepo.Object);
        }

        private void SetupTop5Courses(
            List<Course>? courses = null,
            IEnumerable<DashboardCourseRecord>? mappedRecords = null)
        {
            var validCategory = new Category { Id = Guid.NewGuid(), Name = "Valid", IsDeleted = false };
            courses ??=
            [
                new()
                    {
                        Id = Guid.NewGuid(),
                        Title = "Course 1",
                        CreatedDate = DateTime.Now,
                        Category = validCategory,
                        UserCourses = new List<UserCourse>
                        {
                            new() { Status = UserCourseStatus.Completed },
                            new() { Status = UserCourseStatus.InProgress }
                        }
                    },
                    new()
                    {
                        Id = Guid.NewGuid(),
                        Title = "Course 2",
                        CreatedDate = DateTime.Now.AddMinutes(-1),
                        Category = validCategory,
                        UserCourses =[
                            new() { Status = UserCourseStatus.Completed }
                        ]
                    }
            ];
            mappedRecords ??= courses.Select(c => new DashboardCourseRecord { });

            var courseRepo = new Mock<IRepository<Course, Guid>>();
            courseRepo.Setup(r => r.CountAsync(null))
                .ReturnsAsync(courses.Count);

            courseRepo.Setup(r => r.GetQueryAsync(
                It.IsAny<Expression<Func<Course, object>>>(),
                It.IsAny<Expression<Func<Course, object>>>())
            ).ReturnsAsync(courses.AsQueryable());

            courseRepo.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(courses.AsQueryable());

            _unitOfWorkMock.Setup(u => u.GetRepository<Course, Guid>())
                .Returns(courseRepo.Object);

            _mapperMock.Setup(m => m.Map<IEnumerable<DashboardCourseRecord>>(
                It.IsAny<IEnumerable<Course>>())
            ).Returns(mappedRecords);
        }

        [Fact]
        public void Constructor_Throws_WhenUnitOfWorkIsNull()
        {
            // Arrange
            IUnitOfWork? uow = null;
            var logger = Mock.Of<ILogger<DashboardService>>();
            var mapper = Mock.Of<IMapper>();

            // Act & Assert
            var ex = Assert.Throws<ArgumentNullException>(() =>
                new DashboardService(uow!, logger, mapper)
            );

            Assert.Equal("uow", ex.ParamName);
        }

        [Fact]
        public void Constructor_Throws_WhenLoggerIsNull()
        {
            // Arrange
            var uow = Mock.Of<IUnitOfWork>();
            ILogger<DashboardService>? logger = null;
            var mapper = Mock.Of<IMapper>();

            // Act & Assert
            var ex = Assert.Throws<ArgumentNullException>(() =>
                new DashboardService(uow, logger!, mapper)
            );

            Assert.Equal("logger", ex.ParamName);
        }

        [Fact]
        public async Task GetDashboard_CourseWithNullUserCourses_ReturnsZeroCounts()
        {
            var validCategory = new Category { Id = Guid.NewGuid(), Name = "Valid", IsDeleted = false };
            var courses = new List<Course>
                {
                    new()
                    {
                        Id = Guid.NewGuid(),
                        Title = "Null Course",
                        CreatedDate = DateTime.Now,
                        Category = validCategory,
                        UserCourses = null
                    }
                };

            var mapped = new List<DashboardCourseRecord> { new() { CategoryName = "Null Course" } };
            SetupRepositoriesWithCounts(0, 0, 0, 0, 0, 0);
            SetupTop5Courses(courses, mapped);

            var result = await _service.GetDashboard();
            var chart = result.Data!.Top5NewestCoursesChart.First();

            Assert.Equal(0, chart.TotalEnrolled);
            Assert.Equal(0, chart.CourseCompleted);
            Assert.Equal(0, chart.CourseInProgress);
        }

        [Fact]
        public async Task GetDashboard_CourseWithEmptyUserCourses_ReturnsZeroCounts()
        {
            var validCategory = new Category { Id = Guid.NewGuid(), Name = "Valid", IsDeleted = false };
            var courses = new List<Course>
                {
                    new()
                    {
                        Id = Guid.NewGuid(),
                        Title = "Empty Course",
                        CreatedDate = DateTime.Now,
                        Category = validCategory,
                        UserCourses = new List<UserCourse>()
                    }
                };

            var mapped = new List<DashboardCourseRecord> { new() { CategoryName = "Empty Course" } };
            SetupRepositoriesWithCounts(0, 0, 0, 0, 0, 0);
            SetupTop5Courses(courses, mapped);

            var result = await _service.GetDashboard();
            var chart = result.Data!.Top5NewestCoursesChart.First();

            Assert.Equal(0, chart.TotalEnrolled);
            Assert.Equal(0, chart.CourseCompleted);
            Assert.Equal(0, chart.CourseInProgress);
        }

        [Fact]
        public async Task GetDashboard_CourseWithOnlyInProgress_ReturnsCorrectCounts()
        {
            var validCategory = new Category { Id = Guid.NewGuid(), Name = "Valid", IsDeleted = false };
            var courses = new List<Course>
                {
                    new()
                    {
                        Id = Guid.NewGuid(),
                        Title = "Only InProgress",
                        CreatedDate = DateTime.Now,
                        Category = validCategory,
                        UserCourses = new List<UserCourse>
                        {
                            new() { Status = UserCourseStatus.InProgress },
                            new() { Status = UserCourseStatus.InProgress }
                        }
                    }
                };

            var mapped = new List<DashboardCourseRecord> { new() { CategoryName = "Only InProgress" } };
            SetupRepositoriesWithCounts(0, 0, 0, 0, 0, 0);
            SetupTop5Courses(courses, mapped);

            var result = await _service.GetDashboard();
            var chart = result.Data!.Top5NewestCoursesChart.First();

            Assert.Equal(2, chart.TotalEnrolled);
            Assert.Equal(0, chart.CourseCompleted);
            Assert.Equal(2, chart.CourseInProgress);
        }

        [Fact]
        public async Task GetDashboard_CourseLevelPie_ReturnsCorrectCounts()
        {
            // Arrange
            var validCategory = new Category { Id = Guid.NewGuid(), Name = "Valid", IsDeleted = false };
            var courses = new List<Course>
                {
                    new() { Id = Guid.NewGuid(), Title = "Beginner 1", Level = CourseLevel.Beginner, CreatedDate = DateTime.Now, Category = validCategory },
                    new() { Id = Guid.NewGuid(), Title = "Beginner 2", Level = CourseLevel.Beginner, CreatedDate = DateTime.Now, Category = validCategory },
                    new() { Id = Guid.NewGuid(), Title = "Intermediate 1", Level = CourseLevel.Intermediate, CreatedDate = DateTime.Now, Category = validCategory },
                    new() { Id = Guid.NewGuid(), Title = "Advanced 1", Level = CourseLevel.Advanced, CreatedDate = DateTime.Now, Category = validCategory }
                };

            // Use setup helpers for repository and mapping
            SetupRepositoriesWithCounts(
                users: 0,
                courses: courses.Count,
                enrollments: 0,
                quizzes: 0,
                lessons: 0,
                newEnrollments: 0
            );

            // Map each course to a DashboardCourseRecord for the top 5 list
            var mappedRecords = courses.Select(c => new DashboardCourseRecord
            {
                Id = c.Id,
                Title = c.Title,
                Level = c.Level
            });

            SetupTop5Courses(courses, mappedRecords);

            // Act
            var result = await _service.GetDashboard();

            // Assert
            Assert.NotNull(result.Data);
            var pie = result.Data!.CourseLevelPie.ToList();
            Assert.Equal(3, pie.Count); // 3 levels present

            Assert.Contains(pie, x => x.Level == CourseLevel.Beginner && x.CourseCount == 2);
            Assert.Contains(pie, x => x.Level == CourseLevel.Intermediate && x.CourseCount == 1);
            Assert.Contains(pie, x => x.Level == CourseLevel.Advanced && x.CourseCount == 1);
        }

        [Fact]
        public async Task GetDashboard_FiltersOutCoursesWithNullOrDeletedCategory()
        {
            // Arrange
            var validCategory = new Category { Id = Guid.NewGuid(), Name = "Valid", IsDeleted = false };
            var deletedCategory = new Category { Id = Guid.NewGuid(), Name = "Deleted", IsDeleted = true };

            var courses = new List<Course>
                {
                    new() { Id = Guid.NewGuid(), Title = "Valid Course", Category = validCategory, CreatedDate = DateTime.Now, UserCourses = new List<UserCourse>(), Level = CourseLevel.Beginner },
                    new() { Id = Guid.NewGuid(), Title = "No Category", Category = null, CreatedDate = DateTime.Now, UserCourses = new List<UserCourse>(), Level = CourseLevel.Intermediate },
                    new() { Id = Guid.NewGuid(), Title = "Deleted Category", Category = deletedCategory, CreatedDate = DateTime.Now, UserCourses = new List<UserCourse>(), Level = CourseLevel.Advanced }
                };

            SetupRepositoriesWithCounts(
                users: 0,
                courses: courses.Count,
                enrollments: 0,
                quizzes: 0,
                lessons: 0,
                newEnrollments: 0
            );

            // Setup for top 5 logic and pie chart logic
            var courseRepo = new Mock<IRepository<Course, Guid>>();
            courseRepo.Setup(r => r.CountAsync(null)).ReturnsAsync(courses.Count);
            courseRepo.Setup(r => r.GetQueryAsync(
                It.IsAny<Expression<Func<Course, object>>>(),
                It.IsAny<Expression<Func<Course, object>>>())).ReturnsAsync(courses.AsQueryable());
            courseRepo.Setup(r => r.GetQueryAsync()).ReturnsAsync(courses.AsQueryable());
            _unitOfWorkMock.Setup(u => u.GetRepository<Course, Guid>()).Returns(courseRepo.Object);

            // Map only the valid course
            var mappedRecords = courses
                .Where(c => c.Category != null && !c.Category.IsDeleted)
                .Select(c => new DashboardCourseRecord { Id = c.Id, Title = c.Title, Level = c.Level });

            _mapperMock.Setup(m => m.Map<IEnumerable<DashboardCourseRecord>>(It.IsAny<IEnumerable<Course>>()))
                .Returns(mappedRecords);

            // Act
            var result = await _service.GetDashboard();

            // Assert
            Assert.NotNull(result.Data);
            // Only the valid course should be present in the top 5 list
            Assert.Single(result.Data.Top5NewestCoursesList);
            Assert.Equal("Valid Course", result.Data.Top5NewestCoursesList.First().Title);
            // Only the valid course should be present in the chart
            Assert.Single(result.Data.Top5NewestCoursesChart);
            Assert.Equal("Valid Course", result.Data.Top5NewestCoursesChart.First().CourseTitle);
        }

        [Fact]
        public async Task GetDashboard_MonthlyUserCounts_EmptyWhenNoUsers()
        {
            // Arrange
            SetupRepositoriesWithCounts(0, 0, 0, 0, 0, 0);
            SetupTop5Courses(new List<Course>(), new List<DashboardCourseRecord>());

            // Setup userRepo to return no users
            var userRepo = new Mock<IRepository<DomainUser, Guid>>();
            userRepo.Setup(r => r.GetQueryAsync()).ReturnsAsync(new List<DomainUser>().AsQueryable());
            _unitOfWorkMock.Setup(u => u.GetRepository<DomainUser, Guid>()).Returns(userRepo.Object);

            // Act
            var result = await _service.GetDashboard();

            // Assert
            Assert.NotNull(result.Data);
            Assert.Empty(result.Data.MonthlyUserCounts);
        }
    }
}
