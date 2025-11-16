using ELearningAPI.Application.Common;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Services;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Enums;
using ELearningAPI.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using System.Linq.Expressions;
using System.Net;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.LessonServices;

public class LessonService_MarkLessonAsCompleted_UnitTests
{
    private readonly Mock<ILogger<LessonService>> _mockLogger;
    private readonly Mock<IUnitOfWork> _mockUow;
    private readonly Mock<IRepository<Lesson, Guid>> _mockRepo;
    private readonly Mock<ICurrentUserService> _mockCurrentUserService;
    private readonly LessonService _service;
    private readonly Mock<ICacheService> _mockCacheService;

    public LessonService_MarkLessonAsCompleted_UnitTests()
    {
        _mockLogger = new Mock<ILogger<LessonService>>();
        _mockUow = new Mock<IUnitOfWork>();
        _mockRepo = new Mock<IRepository<Lesson, Guid>>();
        _mockCurrentUserService = new Mock<ICurrentUserService>();
        _mockCacheService = new Mock<ICacheService>();

        _mockUow
            .Setup(u => u.GetRepository<Lesson, Guid>())
            .Returns(_mockRepo.Object);

        // We don’t need mapper or linkedListService for this method
        _service = new LessonService(
            _mockLogger.Object,
            _mockUow.Object,
            Mock.Of<AutoMapper.IMapper>(),
            Mock.Of<ILinkedListService>(),
            _mockCurrentUserService.Object,
            _mockCacheService.Object
        );
    }

    [Fact]
    public async Task MarkLessonAsCompleted_NoCurrentUser_ThrowsUnauthorized()
    {
        // Arrange
        _mockCurrentUserService
            .Setup(c => c.UserId)
            .Returns((Guid?)null);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedException>(
            () => _service.MarkLessonAsCompleted(Guid.NewGuid())
        );
    }

    [Fact]
    public async Task MarkLessonAsCompleted_LessonNotFound_ThrowsNotFound()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _mockCurrentUserService.Setup(c => c.UserId).Returns(userId);

        _mockRepo
            .Setup(r => r.GetOneAsync(
                It.IsAny<Expression<Func<Lesson, bool>>>(),
                It.IsAny<string[]>()
            ))
            .ReturnsAsync((Lesson)null!);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.MarkLessonAsCompleted(Guid.NewGuid())
        );
    }

    [Fact]
    public async Task MarkLessonAsCompleted_UserNotEnrolled_ThrowsBadRequest()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _mockCurrentUserService.Setup(c => c.UserId).Returns(userId);

        // Prepare a lesson with no UserCourse for this user
        var lesson = new Lesson
        {
            Id = Guid.NewGuid(),
            Section = new Section
            {
                Course = new Course
                {
                    UserCourses = new List<UserCourse>()  // empty
                }
            },
            UserLessonProgresses = new List<UserLessonProgress>()
        };

        _mockRepo
            .Setup(r => r.GetOneAsync(
                It.IsAny<Expression<Func<Lesson, bool>>>(),
                It.IsAny<string[]>()
            ))
            .ReturnsAsync(lesson);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<BadRequestException>(
            () => _service.MarkLessonAsCompleted(lesson.Id)
        );
        Assert.Contains("not enrolled", ex.Message);
    }

    [Fact]
    public async Task MarkLessonAsCompleted_AlreadyCompleted_ThrowsBadRequest()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _mockCurrentUserService.Setup(c => c.UserId).Returns(userId);

        var userCourse = new UserCourse { UserId = userId, CompletedLesson = 0 };
        var existingProgress = new UserLessonProgress
        {
            UserId = userId,
            IsCompleted = true
        };

        var lesson = new Lesson
        {
            Id = Guid.NewGuid(),
            Section = new Section
            {
                Course = new Course
                {
                    UserCourses = new List<UserCourse> { userCourse }
                }
            },
            UserLessonProgresses = new List<UserLessonProgress>
                {
                    existingProgress
                }
        };

        _mockRepo
            .Setup(r => r.GetOneAsync(
                It.IsAny<Expression<Func<Lesson, bool>>>(),
                It.IsAny<string[]>()
            ))
            .ReturnsAsync(lesson);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<BadRequestException>(
            () => _service.MarkLessonAsCompleted(lesson.Id)
        );
        Assert.Contains("already marked", ex.Message);
    }

    [Fact]
    public async Task MarkLessonAsCompleted_Valid_CreatesProgressAndReturnsUpdated()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _mockCurrentUserService.Setup(c => c.UserId).Returns(userId);

        // Setup a course with one existing UserCourse
        var userCourse = new UserCourse { UserId = userId, CompletedLesson = 0 };
        var course = new Course
        {
            Sections = new List<Section>(),
            UserCourses = new List<UserCourse> { userCourse }
        };
        var section = new Section { Course = course };
        var lesson = new Lesson
        {
            Id = Guid.NewGuid(),
            Section = section,
            UserLessonProgresses = new List<UserLessonProgress>()
        };

        course.Sections.Add(section);

        _mockRepo
            .Setup(r => r.GetOneAsync(
                It.IsAny<Expression<Func<Lesson, bool>>>(),
                It.IsAny<string[]>()
            ))
            .ReturnsAsync(lesson);

        // Stub UpdateAsync and SaveChangesAsync
        _mockUow
            .Setup(u => u.GetRepository<Lesson, Guid>())
            .Returns(_mockRepo.Object);
        _mockRepo
            .Setup(r => r.UpdateAsync(lesson))
            .Returns(Task.CompletedTask);
        _mockUow
            .Setup(u => u.SaveChangesAsync())
            .ReturnsAsync(1);

        // Act
        var response = await _service.MarkLessonAsCompleted(lesson.Id);

        // Assert
        // A new UserLessonProgress has been added
        Assert.Single(lesson.UserLessonProgresses);
        var progress = lesson.UserLessonProgresses.First();
        Assert.Equal(userId, progress.UserId);
        Assert.True(progress.IsCompleted);

        // UserCourse.CompletedLesson was incremented
        Assert.Equal(1, userCourse.CompletedLesson);

        // Repository.UpdateAsync and SaveChangesAsync were called
        _mockRepo.Verify(r => r.UpdateAsync(lesson), Times.Once);
        _mockUow.Verify(u => u.SaveChangesAsync(), Times.Once);

        // The returned Data matches CourseHelper’s calculation
        var expectedProgress = CourseHelper.GetUserCourseProgressAsync(course, _mockCurrentUserService.Object);
        Assert.True(response.IsSuccess);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(expectedProgress, response.Data);
        Assert.Equal("Lesson marked as completed.", response.Message);
    }

    [Fact]
    public async Task MarkLessonAsCompleted_LastLesson_SetsCourseCompletedStatus()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _mockCurrentUserService.Setup(c => c.UserId).Returns(userId);

        var userCourse = new UserCourse
        {
            UserId = userId,
            CompletedLesson = 0,
            Status = UserCourseStatus.InProgress,
            CompletedAt = default
        };
        var course = new Course
        {
            Sections = new List<Section>(),
            UserCourses = new List<UserCourse> { userCourse }
        };

        var lesson = new Lesson
        {
            Id = Guid.NewGuid(),
            UserLessonProgresses = new List<UserLessonProgress>()
        };
        var section = new Section
        {
            Course = course,
            Lessons = new List<Lesson> { lesson }
        };
        lesson.Section = section;
        course.Sections.Add(section);

        _mockRepo
            .Setup(r => r.GetOneAsync(
                It.IsAny<Expression<Func<Lesson, bool>>>(),
                It.IsAny<string[]>()
            ))
            .ReturnsAsync(lesson);
        _mockRepo
            .Setup(r => r.UpdateAsync(lesson))
            .Returns(Task.CompletedTask);
        _mockUow
            .Setup(u => u.SaveChangesAsync())
            .ReturnsAsync(1);

        // Act
        var response = await _service.MarkLessonAsCompleted(lesson.Id);

        // Assert
        Assert.Equal(1, userCourse.CompletedLesson);

        Assert.Equal(UserCourseStatus.Completed, userCourse.Status);
        Assert.NotEqual(default(DateTime), userCourse.CompletedAt);

        Assert.True(response.IsSuccess);
        Assert.Equal((int)100, response.Data);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("Lesson marked as completed.", response.Message);
    }
}