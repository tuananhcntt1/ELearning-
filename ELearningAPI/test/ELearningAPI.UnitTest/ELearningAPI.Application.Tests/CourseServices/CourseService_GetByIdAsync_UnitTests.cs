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
    public class CourseService_GetByIdAsync_UnitTests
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

        public CourseService_GetByIdAsync_UnitTests()
        {
            _unitOfWorkMock.Setup(u => u.GetRepository<Course, Guid>())
                .Returns(_courseRepoMock.Object);
            _linkedListServiceMock.Setup(x => x.OrderByLinkedList(It.IsAny<IEnumerable<UserCourse>>(), It.IsAny<Func<UserCourse, Guid>>(), It.IsAny<Func<UserCourse, Guid?>>(), It.IsAny<Func<UserCourse, Guid?>>()))
                .Returns((IEnumerable<UserCourse> items, Func<UserCourse, Guid> getId, Func<UserCourse, Guid?> getPrev, Func<UserCourse, Guid?> getNext) => items.ToList());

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
        public async Task GetByIdAsync_WhenUserIsAuthenticatedAndEnrolled_ReturnCourseWithIsEnrolledTrue()
        {
            // Arrange
            var course = new Course
            {
                Id = _courseId,
                UserCourses = new List<UserCourse> { new() { UserId = _userId } },
                Sections = new List<Section>(),
            };
            var courseDto = new CourseDto { Id = _courseId };

            var courseDetailDto = new CourseDetailDto
            {
                Id = _courseId,
                IsEnrolled = false, // will be updated in logic
                Sections = new List<CourseSectionDto>()
            };

            _currentUserServiceMock.Setup(c => c.UserId).Returns(_userId);

            _courseRepoMock.Setup(r =>
                    r.GetOneAsync(It.IsAny<Expression<Func<Course, bool>>>(), It.IsAny<string[]>()))
                .ReturnsAsync(course);

            _mapperMock.Setup(m => m.Map<CourseDetailDto>(It.IsAny<Course>()))
                .Returns(courseDetailDto);

            // Act
            var result = await _service.GetByIdAsync(_courseId);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(_courseId, result.Data?.Id);
            Assert.True(result.Data?.IsEnrolled);
        }

        [Fact]
        public async Task GetByIdAsync_WhenUserIsAuthenticatedAndNotEnrolled_ReturnCourseWithIsEnrolledFalse()
        {
            // Arrange
            var course = new Course
            {
                Id = _courseId,
                UserCourses = new List<UserCourse>(), // No enrollment
                Sections = new List<Section>()
            };

            var courseDetailDto = new CourseDetailDto
            {
                Id = _courseId,
                IsEnrolled = true, // Initially true, will be overwritten by service logic
                Sections = new List<CourseSectionDto>()
            };

            _currentUserServiceMock.Setup(c => c.UserId).Returns(_userId);

            _courseRepoMock.Setup(r =>
                    r.GetOneAsync(It.IsAny<Expression<Func<Course, bool>>>(), It.IsAny<string[]>()))
                .ReturnsAsync(course);

            _mapperMock.Setup(m => m.Map<CourseDetailDto>(It.IsAny<Course>()))
                .Returns(courseDetailDto);

            // Act
            var result = await _service.GetByIdAsync(_courseId);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(_courseId, result.Data?.Id);
            Assert.False(result.Data?.IsEnrolled);
        }

        [Fact]
        public async Task GetByIdAsync_WhenUserIsNotAuthenticated_ReturnCourseWithoutIsEnrolledCheck()
        {
            // Arrange
            var course = new Course
            {
                Id = _courseId,
                UserCourses = new List<UserCourse>(), // Ignored in this case
                Sections = new List<Section>()
            };

            var courseDetailDto = new CourseDetailDto
            {
                Id = _courseId,
                IsEnrolled = false, // Set to true initially, should be left untouched by logic
                Sections = new List<CourseSectionDto>()
            };

            _currentUserServiceMock.Setup(c => c.UserId).Returns((Guid?)null);

            _courseRepoMock.Setup(r =>
                    r.GetOneAsync(It.IsAny<Expression<Func<Course, bool>>>(), It.IsAny<string[]>()))
                .ReturnsAsync(course);

            _mapperMock.Setup(m => m.Map<CourseDetailDto>(It.IsAny<Course>()))
                .Returns(courseDetailDto);

            // Act
            var result = await _service.GetByIdAsync(_courseId);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(_courseId, result.Data?.Id);
            Assert.False(result.Data?.IsEnrolled); // Because no logic updates it when UserId is null
        }

        [Fact]
        public async Task GetByIdAsync_WhenCourseDoesNotExist_ReturnNotFoundException()
        {
            // Arrange
            _currentUserServiceMock.Setup(c => c.UserId).Returns(_userId);
            _courseRepoMock.Setup(r => r.GetByIdAsync(
                _courseId,
                It.IsAny<Expression<Func<Course, object>>[]>()))
                .ReturnsAsync((Course?)null);

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(() => _service.GetByIdAsync(_courseId));
        }
    }
}
