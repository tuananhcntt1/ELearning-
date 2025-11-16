using AutoMapper;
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
    public class CourseService_EnrollCourseAsync_UnitTests
    {
        private readonly Mock<ILogger<CourseService>> _loggerMock = new();
        private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
        private readonly Mock<IMapper> _mapperMock = new();
        private readonly Mock<ICurrentUserService> _currentUserServiceMock = new();
        private readonly Mock<ILinkedListService> _linkedListServiceMock = new();

        private readonly Mock<IRepository<Course, Guid>> _courseRepoMock = new();
        private readonly Mock<IRepository<UserCourse, Guid>> _userCourseRepoMock = new();
        private readonly Mock<ICacheService> _cacheServiceMock = new();

        private readonly Guid _courseId = Guid.NewGuid();
        private readonly Guid _userId = Guid.NewGuid();

        private readonly CourseService _service;

        public CourseService_EnrollCourseAsync_UnitTests()
        {
            _unitOfWorkMock.Setup(u => u.GetRepository<Course, Guid>())
                .Returns(_courseRepoMock.Object);
            _unitOfWorkMock.Setup(u => u.GetRepository<UserCourse, Guid>())
                .Returns(_userCourseRepoMock.Object);

            _currentUserServiceMock.Setup(x => x.UserId).Returns(_userId);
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
        public async Task EnrollCourseAsync_WhenUserNotEnrolledAndCourseExists_ReturnSuccess()
        {
            // Arrange
            var course = new Course { Id = _courseId };
            _courseRepoMock.Setup(r => r.GetByIdAsync(_courseId))
                .ReturnsAsync(course);

            // Act
            var response = await _service.EnrollCourseAsync(_courseId);

            // Assert
            Assert.True(response.IsSuccess);
            Assert.Equal("Enrolled in course successfully", response.Message);
            _userCourseRepoMock.Verify(r => r.AddAsync(It.Is<UserCourse>(uc =>
                uc.UserId == _userId && uc.CourseId == _courseId)), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task EnrollCourseAsync_WhenUserNotAuthenticated_ReturnUnauthorizedException()
        {
            // Arrange
            _currentUserServiceMock.Setup(x => x.UserId).Returns((Guid?)null);

            // Act & Assert
            await Assert.ThrowsAsync<UnauthorizedException>(() => _service.EnrollCourseAsync(_courseId));
        }

        [Fact]
        public async Task EnrollCourseAsync_WhenCourseDoesNotExist_ReturnNotFoundException()
        {
            // Arrange
            _courseRepoMock.Setup(r => r.GetByIdAsync(_courseId))
                .ReturnsAsync((Course?)null);

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(() => _service.EnrollCourseAsync(_courseId));
        }

        [Fact]
        public async Task EnrollCourseAsync_WhenUserAlreadyEnrolled_ThrowsBadRequestException()
        {
            // Arrange
            _currentUserServiceMock.Setup(s => s.UserId).Returns(_userId);

            _courseRepoMock.Setup(r => r.GetByIdAsync(_courseId))
                .ReturnsAsync(new Course { Id = _courseId });

            _userCourseRepoMock.Setup(r =>
                r.GetOneAsync(It.IsAny<Expression<Func<UserCourse, bool>>>()))
                .ReturnsAsync(new UserCourse
                {
                    CourseId = _courseId,
                    UserId = _userId
                });

            // Act & Assert
            await Assert.ThrowsAsync<BadRequestException>(() => _service.EnrollCourseAsync(_courseId));
        }
    }
}
