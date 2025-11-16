using AutoMapper;
using ELearningAPI.Application.DTOs.Course;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Services;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using System.Linq.Expressions;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.CourseServices
{
    public class CourseService_GetBySlugAsync_UnitTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
        private readonly Mock<IMapper> _mapperMock = new();
        private readonly Mock<ICurrentUserService> _currentUserServiceMock = new();
        private readonly Mock<ILogger<CourseService>> _loggerMock = new();
        private readonly Mock<ILinkedListService> _linkedListServiceMock = new();
        private readonly Mock<ICacheService> _cacheServiceMock = new();
        private readonly Mock<IRepository<Course, Guid>> _courseRepoMock = new();

        private readonly Guid _courseId = Guid.NewGuid();
        private readonly Guid _userId = Guid.NewGuid();

        private readonly CourseService _service;

        public CourseService_GetBySlugAsync_UnitTests()
        {
            _unitOfWorkMock.Setup(u => u.GetRepository<Course, Guid>())
                .Returns(_courseRepoMock.Object);

            _service = new CourseService(
                _loggerMock.Object,
                _unitOfWorkMock.Object,
                _mapperMock.Object,
                _currentUserServiceMock.Object,
                _linkedListServiceMock.Object,
                _cacheServiceMock.Object
            );
        }

        [Fact]
        public async Task GetBySlugAsync_AuthenticatedUser_ReturnsDetailedCourseWithProgress()
        {
            // Arrange
            var slug = "sample-course";
            var quizId = Guid.NewGuid();
            var lessonId = Guid.NewGuid();

            var course = new Course
            {
                Id = _courseId,
                Slug = slug,
                InstructorId = _userId,
                UserCourses = new List<UserCourse>
        {
            new()
            {
                UserId = _userId,
                CourseId = _courseId,
                CompletedLesson = 1 // Important for CourseHelper
            }
        },
                Sections = new List<Section>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Quiz = new Quiz
                {
                    Id = quizId,
                    Title = "Sample Quiz",
                    TimeLimit = 30,
                    UserQuizzes = new List<UserQuiz>
                    {
                        new() { UserId = _userId, QuizId = quizId, IsPassed = true }
                    }
                },
                Lessons = new List<Lesson>
                {
                    new()
                    {
                        Id = lessonId,
                        Title = "Lesson 1",
                        Slug = "lesson-1",
                        DurationInMinutes = 10,
                        UserLessonProgresses = new List<UserLessonProgress>
                        {
                            new() { UserId = _userId, LessonId = lessonId, IsCompleted = true }
                        }
                    }
                }
            }
        }
            };

            var courseDto = new CourseDetailDto
            {
                Id = _courseId,
                Slug = slug,
                InstructorId = _userId,
                IsEnrolled = true,
                LearningProgress = 100, // Expect 100% progress
                Sections = new List<CourseSectionDto>
        {
            new()
            {
                Id = course.Sections.First().Id,
                Name = "Section 1",
                Quiz = new CourseSectionQuizDto
                {
                    Id = quizId,
                    Title = "Sample Quiz",
                    TimeLimit = 30,
                    IsPassed = true
                },
                Lessons = new List<CourseSectionLessonDto>
                {
                    new()
                    {
                        Id = lessonId,
                        Title = "Lesson 1",
                        Slug = "lesson-1",
                        DurationInMinutes = 10,
                        IsCompleted = true
                    }
                }
            }
        }
            };

            _currentUserServiceMock.Setup(c => c.UserId).Returns(_userId);

            _courseRepoMock.Setup(r =>
                r.GetOneAsync(It.IsAny<Expression<Func<Course, bool>>>(), It.IsAny<string[]>()))
                .ReturnsAsync(course);

            _linkedListServiceMock.Setup(x => x
                .OrderByLinkedList(
                    It.IsAny<List<Section>>(),
                    It.IsAny<Func<Section, Guid>>(),
                    It.IsAny<Func<Section, Guid?>>(),
                    It.IsAny<Func<Section, Guid?>>()))
                .Returns(course.Sections.ToList());

            _linkedListServiceMock.Setup(x => x
                .OrderByLinkedList(
                    It.IsAny<List<Lesson>>(),
                    It.IsAny<Func<Lesson, Guid>>(),
                    It.IsAny<Func<Lesson, Guid?>>(),
                    It.IsAny<Func<Lesson, Guid?>>()))
                .Returns(course.Sections.SelectMany(s => s.Lessons).ToList());

            _mapperMock.Setup(m => m.Map<CourseDetailDto>(course)).Returns(courseDto);

            // Act
            var result = await _service.GetBySlugAsync(slug);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Course retrieved successfully", result.Message);

            var section = result.Data.Sections.First();
            var lesson = section.Lessons.First();

            Assert.True(result.Data.IsEnrolled);
            Assert.True(section.Quiz!.IsPassed);
            Assert.True(lesson.IsCompleted);
            Assert.Equal(100, result.Data.LearningProgress);
        }
        [Fact]
        public async Task GetBySlugAsync_CourseNotFound_ThrowsNotFoundException()
        {
            // Arrange
            var slug = "non-existent-slug";

            _courseRepoMock.Setup(r =>
                r.GetOneAsync(It.IsAny<Expression<Func<Course, bool>>>(), It.IsAny<string[]>()))
                .ReturnsAsync((Course)null);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<NotFoundException>(() => _service.GetBySlugAsync(slug));

            Assert.Equal("Course with slug non-existent-slug not found.", ex.Message);
        }

        [Fact]
        public async Task GetBySlugAsync_UnauthenticatedUser_ReturnsBasicCourseDetails()
        {
            // Arrange
            var slug = "public-course";

            var course = new Course
            {
                Id = _courseId,
                Slug = slug,
                Sections = new List<Section>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Section A",
                Lessons = new List<Lesson>
                {
                    new()
                    {
                        Id = Guid.NewGuid(),
                        Title = "Lesson A",
                        Slug = "lesson-a",
                        DurationInMinutes = 5
                    }
                }
            }
        }
            };

            var courseDto = new CourseDetailDto
            {
                Id = _courseId,
                Slug = slug,
                Sections = new List<CourseSectionDto>
        {
            new()
            {
                Id = course.Sections.First().Id,
                Name = "Section A",
                Quiz = null,
                Lessons = new List<CourseSectionLessonDto>
                {
                    new()
                    {
                        Id = course.Sections.First().Lessons.First().Id,
                        Title = "Lesson A",
                        Slug = "lesson-a",
                        DurationInMinutes = 5,
                        IsCompleted = false
                    }
                }
            }
        },
                IsEnrolled = false,
                LearningProgress = 0
            };

            _currentUserServiceMock.Setup(c => c.UserId).Returns((Guid?)null);

            _courseRepoMock.Setup(r =>
                r.GetOneAsync(It.IsAny<Expression<Func<Course, bool>>>(), It.IsAny<string[]>()))
                .ReturnsAsync(course);

            _linkedListServiceMock.Setup(x => x
            .OrderByLinkedList(
                course.Sections.ToList(),
                It.IsAny<Func<Section, Guid>>(),
                It.IsAny<Func<Section, Guid?>>(),
                It.IsAny<Func<Section, Guid?>>()))
            .Returns(course.Sections.ToList());

            _mapperMock.Setup(m => m.Map<CourseDetailDto>(course)).Returns(courseDto);

            // Act
            var result = await _service.GetBySlugAsync(slug);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.False(result.Data.IsEnrolled);
            Assert.Equal(0, result.Data.LearningProgress);
        }


    }
}
