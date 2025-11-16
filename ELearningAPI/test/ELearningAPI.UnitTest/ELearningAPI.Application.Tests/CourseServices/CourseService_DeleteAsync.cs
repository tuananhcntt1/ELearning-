using AutoMapper;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Services;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.CourseServices;

public class CourseService_DeleteAsync
{
    private readonly Mock<ILogger<CourseService>> _loggerMock = new();
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly Mock<IMapper> _mapperMock = new();
    private readonly Mock<ICurrentUserService> _currentUserServiceMock = new();
    private readonly Mock<ILinkedListService> _linkedListServiceMock = new();
    private readonly Mock<ICacheService> _cacheServiceMock = new();

    private readonly CourseService _courseService;

    public CourseService_DeleteAsync()
    {
        _courseService = new CourseService(
            _loggerMock.Object,
            _unitOfWorkMock.Object,
            _mapperMock.Object,
            _currentUserServiceMock.Object,
            _linkedListServiceMock.Object,
            _cacheServiceMock.Object
        );
    }

    [Fact]
    public async Task DeleteAsync_WithValidCourse_DeleteSuccessfully()
    {
        // Arrange
        var courseId = Guid.NewGuid();
        var course = new Course { Id = courseId, Title = "Test Course" };

        var courseRepoMock = new Mock<IRepository<Course, Guid>>();
        courseRepoMock.Setup(r => r.GetByIdAsync(courseId)).ReturnsAsync(course);
        courseRepoMock.Setup(r => r.DeleteAsync(course)).Returns(Task.CompletedTask);

        _unitOfWorkMock.Setup(u => u.GetRepository<Course, Guid>()).Returns(courseRepoMock.Object);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        // Act
        var result = await _courseService.DeleteAsync(courseId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("Course deleted successfully.", result.Message);

        courseRepoMock.Verify(r => r.DeleteAsync(course), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_CourseDoesNotExist_NotFoundException()
    {
        // Arrange
        var courseId = Guid.NewGuid();

        _unitOfWorkMock
            .Setup(u => u.GetRepository<Course, Guid>().GetByIdAsync(courseId))
            .ReturnsAsync((Course?)null);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<NotFoundException>(() =>
            _courseService.DeleteAsync(courseId));

        Assert.Equal($"Course with ID {courseId} not found.", exception.Message);

        _unitOfWorkMock.Verify(u => u.GetRepository<Course, Guid>().DeleteAsync(It.IsAny<Course>()), Times.Never);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Never);
    }

}
