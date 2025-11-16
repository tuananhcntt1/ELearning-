using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Services;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using System.Net;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.LessonServices;

public class LessonService_DeleteAsync_UnitTests
{
    private readonly Mock<ILogger<LessonService>> _mockLogger;
    private readonly Mock<IUnitOfWork> _mockUow;
    private readonly Mock<IRepository<Lesson, Guid>> _mockLessonRepo;
    private readonly Mock<IRepository<Section, Guid>> _mockSectionRepo;
    private readonly Mock<IRepository<Course, Guid>> _mockCourseRepo;
    private readonly Mock<ILinkedListService> _mockLinkedListService;
    private readonly LessonService _service;
    private readonly Mock<ICurrentUserService> _mockCurrentUserService;
    private readonly Mock<ICacheService> _mockCacheService;

    public LessonService_DeleteAsync_UnitTests()
    {
        _mockLogger = new Mock<ILogger<LessonService>>();
        _mockUow = new Mock<IUnitOfWork>();
        _mockLessonRepo = new Mock<IRepository<Lesson, Guid>>();
        _mockSectionRepo = new Mock<IRepository<Section, Guid>>();
        _mockCourseRepo = new Mock<IRepository<Course, Guid>>();
        _mockLinkedListService = new Mock<ILinkedListService>();
        _mockCurrentUserService = new Mock<ICurrentUserService>();
        _mockCacheService = new Mock<ICacheService>();


        _mockUow
            .Setup(u => u.GetRepository<Lesson, Guid>())
            .Returns(_mockLessonRepo.Object);
        _mockUow
            .Setup(u => u.GetRepository<Section, Guid>())
            .Returns(_mockSectionRepo.Object);
        _mockUow
            .Setup(u => u.GetRepository<Course, Guid>())
            .Returns(_mockCourseRepo.Object);

        _service = new LessonService(
            _mockLogger.Object,
            _mockUow.Object,
            /* mapper */            Mock.Of<AutoMapper.IMapper>(),
            _mockLinkedListService.Object,
            _mockCurrentUserService.Object,
            _mockCacheService.Object
        );
    }

    [Fact]
    public async Task DeleteAsync_LessonNotFound_ThrowsNotFoundException()
    {
        // Arrange
        var id = Guid.NewGuid();
        _mockLessonRepo
            .Setup(r => r.GetByIdAsync(id))
            .ReturnsAsync((Lesson)null!);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _service.DeleteAsync(id));
    }

    [Fact]
    public async Task DeleteAsync_NoLinkedPointers_DeletesAndCommits()
    {
        // Arrange
        var id = Guid.NewGuid();
        var sectionId = Guid.NewGuid();
        var lesson = new Lesson
        {
            Id = id,
            SectionId = sectionId,
            PreviousId = null,
            NextId = null,
            IsDeleted = false
        };

        // Stub GetByIdAsync
        _mockLessonRepo
            .Setup(r => r.GetByIdAsync(id))
            .ReturnsAsync(lesson);

        // Even though DeleteAsync fetches GetQueryAsync, pointers are null so
        // linked-list service will be called but it should just see no pointers.
        _mockLessonRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { lesson }.AsQueryable());

        _mockUow.Setup(u => u.BeginTransactionAsync()).Returns(Task.CompletedTask);
        _mockLessonRepo.Setup(r => r.DeleteAsync(lesson)).Returns(Task.CompletedTask);

        _mockSectionRepo.Setup(r => r.GetOneAsync(s => s.Id.Equals(sectionId), s => s.Course))
            .ReturnsAsync(new Section { Id = sectionId, Course = new Course { Id = Guid.NewGuid() } });
        _mockCourseRepo.Setup(r => r.UpdateAsync(It.IsAny<Course>()))
            .Returns(Task.CompletedTask);
        _mockUow.Setup(u => u.CommitTransactionAsync()).Returns(Task.CompletedTask);

        // Act
        var response = await _service.DeleteAsync(id);

        // Assert
        // RemoveFromLinkedListAsync is always called, but since both IDs null,
        // it should perform zero updates internally.
        _mockLinkedListService.Verify(s =>
            s.RemoveFromLinkedListAsync(It.IsAny<Lesson>(), It.IsAny<List<Lesson>>()),
            Times.Once);

        // Soft-delete via UpdateAsync
        _mockLessonRepo.Verify(r =>
            r.DeleteAsync(lesson),
            Times.Once);

        // Commit only
        _mockUow.Verify(u => u.CommitTransactionAsync(), Times.Once);
        _mockUow.Verify(u => u.RollbackTransactionAsync(), Times.Never);

        // Response
        Assert.True(response.IsSuccess);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Lesson deleted successfully.", response.Message);
    }

    [Fact]
    public async Task DeleteAsync_WithLinkedPointers_CallsRemoveAndDeletes()
    {
        // Arrange
        var id = Guid.NewGuid();
        var sectionId = Guid.NewGuid();
        var prevId = Guid.NewGuid();
        var nextId = Guid.NewGuid();

        var lesson = new Lesson
        {
            Id = id,
            SectionId = sectionId,
            PreviousId = prevId,
            NextId = nextId,
            IsDeleted = false
        };

        var neighborPrev = new Lesson { Id = prevId, SectionId = sectionId, NextId = id };
        var neighborNext = new Lesson { Id = nextId, SectionId = sectionId, PreviousId = id };

        _mockLessonRepo
            .Setup(r => r.GetByIdAsync(id))
            .ReturnsAsync(lesson);

        _mockLessonRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { neighborPrev, lesson, neighborNext }.AsQueryable());

        _mockUow.Setup(u => u.BeginTransactionAsync()).Returns(Task.CompletedTask);
        _mockLinkedListService
            .Setup(s => s.RemoveFromLinkedListAsync(lesson, It.IsAny<List<Lesson>>()))
            .Returns(Task.CompletedTask);
        _mockLessonRepo.Setup(r => r.DeleteAsync(lesson)).Returns(Task.CompletedTask);
        _mockSectionRepo.Setup(r => r.GetOneAsync(s => s.Id.Equals(sectionId), s => s.Course))
            .ReturnsAsync(new Section { Id = sectionId, Course = new Course { Id = Guid.NewGuid() } });
        _mockCourseRepo.Setup(r => r.UpdateAsync(It.IsAny<Course>()))
            .Returns(Task.CompletedTask);
        _mockUow.Setup(u => u.CommitTransactionAsync()).Returns(Task.CompletedTask);

        // Act
        var response = await _service.DeleteAsync(id);

        // Assert
        // Ensure linked-list removal is invoked with correct list
        _mockLinkedListService.Verify(s =>
            s.RemoveFromLinkedListAsync(
              It.Is<Lesson>(l => l == lesson),
              It.Is<List<Lesson>>(list =>
                  list.Contains(neighborPrev) && list.Contains(neighborNext)
              )
            ),
            Times.Once);

        // Soft-delete
        _mockLessonRepo.Verify(r =>
            r.DeleteAsync(lesson),
            Times.Once);

        _mockUow.Verify(u => u.CommitTransactionAsync(), Times.Once);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task DeleteAsync_UpdateThrows_RollsBackAndRethrows()
    {
        // Arrange
        var id = Guid.NewGuid();
        var sectionId = Guid.NewGuid();
        var lesson = new Lesson
        {
            Id = id,
            SectionId = sectionId,
            IsDeleted = false
        };

        _mockLessonRepo
            .Setup(r => r.GetByIdAsync(id))
            .ReturnsAsync(lesson);

        _mockLessonRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { lesson }.AsQueryable());

        _mockUow.Setup(u => u.BeginTransactionAsync()).Returns(Task.CompletedTask);

        // Simulate failure during UpdateAsync
        _mockLessonRepo
            .Setup(r => r.DeleteAsync(It.IsAny<Lesson>()))
            .ThrowsAsync(new InvalidOperationException("DB error"));

        _mockUow.Setup(u => u.RollbackTransactionAsync()).Returns(Task.CompletedTask);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.DeleteAsync(id));

        // Must rollback
        _mockUow.Verify(u => u.RollbackTransactionAsync(), Times.Once);
        _mockUow.Verify(u => u.CommitTransactionAsync(), Times.Never);
    }
}