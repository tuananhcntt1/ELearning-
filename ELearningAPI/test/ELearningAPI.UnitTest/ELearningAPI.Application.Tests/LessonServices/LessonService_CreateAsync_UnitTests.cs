using AutoMapper;
using ELearningAPI.Application.DTOs.Lesson;
using ELearningAPI.Application.Services;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using System.Net;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.LessonServices;

public class LessonService_CreateAsync_UnitTests
{
    private readonly Mock<ILogger<LessonService>> _mockLogger;
    private readonly Mock<IUnitOfWork> _mockUow;
    private readonly Mock<IRepository<Lesson, Guid>> _mockLessonRepo;
    private readonly Mock<IRepository<Section, Guid>> _mockSectionRepo;
    private readonly Mock<IRepository<Course, Guid>> _mockCourseRepo;
    private readonly Mock<IMapper> _mockMapper;
    private readonly Mock<ILinkedListService> _mockLinkedListService;
    private readonly LessonService _service;
    private readonly Mock<ICurrentUserService> _mockCurrentUserService;
    private readonly Mock<ICacheService> _mockCacheService;

    public LessonService_CreateAsync_UnitTests()
    {
        _mockLogger = new Mock<ILogger<LessonService>>();
        _mockUow = new Mock<IUnitOfWork>();
        _mockLessonRepo = new Mock<IRepository<Lesson, Guid>>();
        _mockSectionRepo = new Mock<IRepository<Section, Guid>>();
        _mockCourseRepo = new Mock<IRepository<Course, Guid>>();
        _mockMapper = new Mock<IMapper>();
        _mockLinkedListService = new Mock<ILinkedListService>();
        _mockCurrentUserService = new Mock<ICurrentUserService>();
        _mockCacheService = new Mock<ICacheService>();

        // Setup UoW to return our lesson repository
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
            _mockMapper.Object,
            _mockLinkedListService.Object,
            _mockCurrentUserService.Object,
            _mockCacheService.Object
        );
    }

    [Fact]
    public async Task CreateAsync_NoExistingLessons_AddsAsFirstLesson()
    {
        // Arrange
        var sectionId = Guid.NewGuid();
        var dto = new CreateLessonDto
        {
            SectionId = sectionId,
            Title = "New Lesson",
            Description = "Desc",
            VideoUrl = "url",
            Content = "content",
            PreviousId = null,
            NextId = null,
            DurationInMinutes = 10
        };

        // Prepare a fresh Lesson instance from mapper
        var newLesson = new Lesson
        {
            SectionId = dto.SectionId,
            Title = dto.Title,
            Description = dto.Description,
            VideoUrl = dto.VideoUrl,
            Content = dto.Content,
            PreviousId = dto.PreviousId,
            NextId = dto.NextId,
            DurationInMinutes = dto.DurationInMinutes
        };
        _mockMapper
            .Setup(m => m.Map<Lesson>(dto))
            .Returns(newLesson);

        // No existing lessons in this section
        _mockLessonRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(Enumerable.Empty<Lesson>().AsQueryable());

        // All transactional methods succeed
        _mockUow.Setup(u => u.BeginTransactionAsync()).Returns(Task.CompletedTask);
        _mockLessonRepo.Setup(r => r.AddAsync(It.IsAny<Lesson>())).Returns(Task.CompletedTask);
        _mockUow.Setup(u => u.CommitTransactionAsync()).Returns(Task.CompletedTask);

        // Map back to DTO
        _mockMapper
            .Setup(m => m.Map<LessonDto>(It.IsAny<Lesson>()))
            .Returns((Lesson l) => new LessonDto
            {
                Id = l.Id,
                SectionId = l.SectionId,
                Title = l.Title,
                Slug = l.Slug,
                PreviousId = l.PreviousId,
                NextId = l.NextId
            });

        _mockSectionRepo.Setup(r => r.GetOneAsync(s => s.Id.Equals(dto.SectionId), s => s.Course))
            .ReturnsAsync(new Section { Id = sectionId, Course = new Course { Id = Guid.NewGuid() } });
        _mockCourseRepo.Setup(r => r.UpdateAsync(It.IsAny<Course>()))
            .Returns(Task.CompletedTask);

        // Act
        var response = await _service.CreateAsync(dto);

        // Assert: no UpdateAsync on existing lessons
        _mockLessonRepo.Verify(r => r.UpdateAsync(It.IsAny<Lesson>()), Times.Never);

        // Assert: AddAsync called exactly once with the new lesson
        _mockLessonRepo.Verify(r => r.AddAsync(
            It.Is<Lesson>(l =>
                l.SectionId == sectionId &&
                l.Title == dto.Title &&
                l.PreviousId == null &&
                l.NextId == null &&
                l.Id != Guid.Empty &&
                !string.IsNullOrWhiteSpace(l.Slug)
            )
        ), Times.Once);

        // Assert: commit called
        _mockUow.Verify(u => u.CommitTransactionAsync(), Times.Once);

        // Assert: response
        Assert.True(response.IsSuccess);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(dto.Title, response.Data.Title);
        Assert.Equal(sectionId, response.Data.SectionId);
        Assert.Null(response.Data.PreviousId);
        Assert.Null(response.Data.NextId);
    }

    [Fact]
    public async Task CreateAsync_WithExistingLastLesson_AppendsToTail()
    {
        // Arrange
        var sectionId = Guid.NewGuid();
        var existingLessonId = Guid.NewGuid();
        var dto = new CreateLessonDto
        {
            SectionId = sectionId,
            Title = "Append Lesson",
            PreviousId = null,
            NextId = null
        };

        var newLesson = new Lesson
        {
            SectionId = sectionId,
            Title = dto.Title,
            PreviousId = null,
            NextId = null
        };
        _mockMapper.Setup(m => m.Map<Lesson>(dto)).Returns(newLesson);

        // One existing lesson, as the current tail (NextId == null)
        var existingLesson = new Lesson
        {
            Id = existingLessonId,
            SectionId = sectionId,
            NextId = null
        };
        _mockLessonRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { existingLesson }.AsQueryable());

        _mockUow.Setup(u => u.BeginTransactionAsync()).Returns(Task.CompletedTask);
        _mockLessonRepo.Setup(r => r.UpdateAsync(It.IsAny<Lesson>())).Returns(Task.CompletedTask);
        _mockLessonRepo.Setup(r => r.AddAsync(It.IsAny<Lesson>())).Returns(Task.CompletedTask);
        _mockUow.Setup(u => u.CommitTransactionAsync()).Returns(Task.CompletedTask);

        _mockMapper
            .Setup(m => m.Map<LessonDto>(It.IsAny<Lesson>()))
            .Returns((Lesson l) => new LessonDto
            {
                Id = l.Id,
                SectionId = l.SectionId,
                Title = l.Title,
                PreviousId = l.PreviousId,
                NextId = l.NextId
            });

        _mockSectionRepo.Setup(r => r.GetOneAsync(s => s.Id.Equals(dto.SectionId), s => s.Course))
            .ReturnsAsync(new Section { Id = sectionId, Course = new Course { Id = Guid.NewGuid() } });
        _mockCourseRepo.Setup(r => r.UpdateAsync(It.IsAny<Course>()))
            .Returns(Task.CompletedTask);

        // Act
        var response = await _service.CreateAsync(dto);

        // Assert: should update the existing tail's NextId
        _mockLessonRepo.Verify(r => r.UpdateAsync(
            It.Is<Lesson>(l =>
                l.Id == existingLessonId &&
                l.NextId == newLesson.Id
            )
        ), Times.Once);

        // Assert: newLesson.PreviousId was set
        Assert.Equal(existingLessonId, newLesson.PreviousId);

        // Assert: AddAsync called for newLesson
        _mockLessonRepo.Verify(r => r.AddAsync(
            It.Is<Lesson>(l => l.Id == newLesson.Id)
        ), Times.Once);

        // Assert: commit called
        _mockUow.Verify(u => u.CommitTransactionAsync(), Times.Once);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(existingLessonId, response.Data.PreviousId);
    }

    [Fact]
    public async Task CreateAsync_WithLinkedDto_UsesLinkedListService()
    {
        // Arrange
        var sectionId = Guid.NewGuid();
        var prevId = Guid.NewGuid();
        var nextId = Guid.NewGuid();

        var dto = new CreateLessonDto
        {
            SectionId = sectionId,
            Title = "Linked Insert",
            PreviousId = prevId,
            NextId = nextId
        };

        var newLesson = new Lesson
        {
            SectionId = sectionId,
            Title = dto.Title,
            PreviousId = prevId,
            NextId = nextId
        };
        _mockMapper.Setup(m => m.Map<Lesson>(dto)).Returns(newLesson);

        _mockSectionRepo.Setup(r => r.GetOneAsync(s => s.Id.Equals(dto.SectionId), s => s.Course))
            .ReturnsAsync(new Section { Id = sectionId, Course = new Course { Id = Guid.NewGuid() } });
        _mockCourseRepo.Setup(r => r.UpdateAsync(It.IsAny<Course>()))
            .Returns(Task.CompletedTask);

        // Simulate two adjacent lessons in the section
        var lessons = new[]
        {
                new Lesson { Id = prevId, SectionId = sectionId, NextId = nextId },
                new Lesson { Id = nextId, SectionId = sectionId, PreviousId = prevId }
            }.AsQueryable();
        _mockLessonRepo.Setup(r => r.GetQueryAsync()).ReturnsAsync(lessons);

        _mockUow.Setup(u => u.BeginTransactionAsync()).Returns(Task.CompletedTask);
        _mockLinkedListService.Setup(s => s.InsertIntoLinkedListAsync(newLesson, lessons.ToList()))
                               .Returns(Task.CompletedTask);
        _mockLessonRepo.Setup(r => r.AddAsync(newLesson)).Returns(Task.CompletedTask);
        _mockUow.Setup(u => u.CommitTransactionAsync()).Returns(Task.CompletedTask);
        _mockMapper.Setup(m => m.Map<LessonDto>(newLesson))
                   .Returns(new LessonDto { Id = newLesson.Id, SectionId = sectionId, Title = newLesson.Title });

        // Act
        var response = await _service.CreateAsync(dto);

        // Assert: InsertIntoLinkedListAsync was invoked
        _mockLinkedListService.Verify(s =>
            s.InsertIntoLinkedListAsync(
                It.Is<Lesson>(l => l == newLesson),
                It.Is<List<Lesson>>(list => list.Count == 2)
            ), Times.Once);

        // Assert: AddAsync still called
        _mockLessonRepo.Verify(r => r.AddAsync(newLesson), Times.Once);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task CreateAsync_WhenAddAsyncThrows_RollsBackAndRethrows()
    {
        // Arrange
        var sectionId = Guid.NewGuid();
        var dto = new CreateLessonDto { SectionId = sectionId, Title = "Thrower" };
        var newLesson = new Lesson { SectionId = sectionId, Title = dto.Title };
        _mockMapper.Setup(m => m.Map<Lesson>(dto)).Returns(newLesson);

        _mockLessonRepo.Setup(r => r.GetQueryAsync())
            .ReturnsAsync(Enumerable.Empty<Lesson>().AsQueryable());
        _mockUow.Setup(u => u.BeginTransactionAsync()).Returns(Task.CompletedTask);

        // Simulate AddAsync throwing
        _mockLessonRepo.Setup(r => r.AddAsync(It.IsAny<Lesson>()))
                       .ThrowsAsync(new InvalidOperationException("DB error"));

        _mockUow.Setup(u => u.RollbackTransactionAsync()).Returns(Task.CompletedTask);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.CreateAsync(dto)
        );

        // Verify rollback called, commit never called
        _mockUow.Verify(u => u.RollbackTransactionAsync(), Times.Once);
        _mockUow.Verify(u => u.CommitTransactionAsync(), Times.Never);
    }
}
