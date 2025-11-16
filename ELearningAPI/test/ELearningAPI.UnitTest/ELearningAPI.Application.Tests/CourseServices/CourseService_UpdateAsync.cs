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

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.CourseServices;

public class CourseService_UpdateAsync
{
    private readonly Mock<ILogger<CourseService>> _loggerMock = new();
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly Mock<IMapper> _mapperMock = new();
    private readonly Mock<ICurrentUserService> _currentUserServiceMock = new();
    private readonly Mock<ILinkedListService> _linkedListServiceMock = new();
    private readonly Mock<ICacheService> _cacheServiceMock = new();

    private readonly CourseService _courseService;

    public CourseService_UpdateAsync()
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
    public async Task UpdateAsync_IdNotFound_BadRequestException()
    {
        //Arrange
        var id = Guid.NewGuid();
        var dto = new UpdateCourseDto { Id = Guid.NewGuid() };

        //Act & Assert
        var exception = await Assert.ThrowsAsync<BadRequestException>(
            () => _courseService.UpdateAsync(id, dto)
        );

        Assert.Equal("Course ID in the URL does not match the ID in the DTO.", exception.Message);
    }

    [Fact]
    public async Task UpdateAsync_NullUserId_UnauthorizedException()
    {
        //Arrage
        var id = Guid.NewGuid();
        var dto = new UpdateCourseDto { Id = id };

        _currentUserServiceMock.Setup(s => s.UserId).Returns((Guid?)null);

        //Act & Assert
        var exception = await Assert.ThrowsAsync<UnauthorizedException>(
            () => _courseService.UpdateAsync(id, dto));

        Assert.Equal("User is not authenticated", exception.Message);
    }

    [Fact]
    public async Task UpdateAsync_CourseNotExist_NotFoundException()
    {
        // Arrange
        var id = Guid.NewGuid();
        var dto = new UpdateCourseDto { Id = id };

        _currentUserServiceMock.Setup(s => s.UserId).Returns(Guid.NewGuid());
        _unitOfWorkMock
            .Setup(u => u.GetRepository<Course, Guid>().GetByIdAsync(id, It.IsAny<Expression<Func<Course, object>>[]>()))
            .ReturnsAsync((Course?)null);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<NotFoundException>(() =>
            _courseService.UpdateAsync(id, dto));

        Assert.Equal($"Course with ID {id} not found.", exception.Message);
    }

    [Fact]
    public async Task UpdateAsync_NotInstructor_ForbiddenException()
    {
        // Arrange
        var id = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var differentInstructorId = Guid.NewGuid();

        var dto = new UpdateCourseDto { Id = id };

        var existingCourse = new Course { Id = id, InstructorId = differentInstructorId };

        _currentUserServiceMock.Setup(s => s.UserId).Returns(userId);
        _unitOfWorkMock
            .Setup(u => u.GetRepository<Course, Guid>().GetByIdAsync(id, It.IsAny<Expression<Func<Course, object>>[]>()))
            .ReturnsAsync(existingCourse);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ForbiddenException>(() =>
            _courseService.UpdateAsync(id, dto));

        Assert.Equal("You don't have permission for this action", exception.Message);
    }

    [Fact]
    public async Task UpdateAsync_WithValidInput_UpdateCourseSuccessfully()
    {
        // Arrange
        var id = Guid.NewGuid();
        var userId = Guid.NewGuid();

        var dto = new UpdateCourseDto
        {
            Id = id,
            Title = "Updated Title",
            TagIds = new HashSet<Guid> { Guid.NewGuid() }
        };

        var tag = new Tag { Id = dto.TagIds.First(), Name = "Tag1" };

        var existingCourse = new Course
        {
            Id = id,
            InstructorId = userId,
            Title = "Old Title",
            Tags = new List<Tag> { tag }
        };

        _currentUserServiceMock.Setup(s => s.UserId).Returns(userId);

        _unitOfWorkMock
            .Setup(u => u.GetRepository<Course, Guid>().GetByIdAsync(id, It.IsAny<Expression<Func<Course, object>>[]>()))
            .ReturnsAsync(existingCourse);

        var tagRepoMock = new Mock<IRepository<Tag, Guid>>();
        tagRepoMock.Setup(r => r.GetQueryAsync()).ReturnsAsync(new List<Tag> { tag }.AsQueryable());
        _unitOfWorkMock.Setup(u => u.GetRepository<Tag, Guid>()).Returns(tagRepoMock.Object);

        _mapperMock.Setup(m => m.Map(dto, existingCourse)).Returns(existingCourse);
        _mapperMock.Setup(m => m.Map<CourseDto>(existingCourse)).Returns(new CourseDto { Id = id, Title = dto.Title });

        _unitOfWorkMock.Setup(u => u.GetRepository<Course, Guid>().UpdateAsync(existingCourse)).Returns(Task.CompletedTask);

        // Act
        var result = await _courseService.UpdateAsync(id, dto);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("Course updated successfully.", result.Message);
        Assert.Equal(dto.Title, result.Data?.Title);

        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

}
