using AutoMapper;
using ELearningAPI.Application.DTOs.Lesson;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Services;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.LessonServices;

public class LessonService_UpdateAsync_UnitTests
{
    private readonly Mock<ILogger<LessonService>> _mockLogger;
    private readonly Mock<IUnitOfWork> _mockUow;
    private readonly Mock<IRepository<Lesson, Guid>> _mockRepo;
    private readonly Mock<IMapper> _mockMapper;
    private readonly Mock<ILinkedListService> _mockLinkedListService;
    private readonly LessonService _service;
    private readonly Mock<ICurrentUserService> _mockCurrentUserService;
    private readonly Mock<ICacheService> _mockCacheService;

    public LessonService_UpdateAsync_UnitTests()
    {
        _mockLogger = new Mock<ILogger<LessonService>>();
        _mockUow = new Mock<IUnitOfWork>();
        _mockRepo = new Mock<IRepository<Lesson, Guid>>();
        _mockMapper = new Mock<IMapper>();
        _mockLinkedListService = new Mock<ILinkedListService>();
        _mockCurrentUserService = new Mock<ICurrentUserService>();
        _mockCacheService = new Mock<ICacheService>();

        _mockUow
            .Setup(u => u.GetRepository<Lesson, Guid>())
            .Returns(_mockRepo.Object);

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
    public async Task UpdateAsync_IdMismatch_ThrowsBadRequestException()
    {
        // Arrange
        var dto = new UpdateLessonDto { Id = Guid.NewGuid() };
        var otherId = Guid.NewGuid();

        // Act & Assert
        var ex = await Assert.ThrowsAsync<BadRequestException>(
            () => _service.UpdateAsync(otherId, dto)
        );
        Assert.Contains("Lesson ID mismatch", ex.Message);
    }

    [Fact]
    public async Task UpdateAsync_LessonNotFound_ThrowsNotFoundException()
    {
        // Arrange
        var id = Guid.NewGuid();
        _mockRepo
            .Setup(r => r.GetByIdAsync(id))
            .ReturnsAsync((Lesson)null!);

        var dto = new UpdateLessonDto { Id = id };

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.UpdateAsync(id, dto)
        );
    }

    [Fact]
    public async Task UpdateAsync_WhenNotMoved_UpdatesAndReturnsSuccess()
    {
        // Arrange
        var id = Guid.NewGuid();
        var section = Guid.NewGuid();
        var prevId = Guid.NewGuid();
        var nextId = Guid.NewGuid();

        // existing lesson with the same pointers
        var existing = new Lesson
        {
            Id = id,
            SectionId = section,
            PreviousId = prevId,
            NextId = nextId
        };

        var dto = new UpdateLessonDto
        {
            Id = id,
            SectionId = section,
            Title = "New Title",
            PreviousId = prevId,
            NextId = nextId
        };

        _mockRepo.Setup(r => r.GetByIdAsync(id))
                 .ReturnsAsync(existing);
        _mockRepo.Setup(r => r.GetQueryAsync())
                 .ReturnsAsync(new[] { existing }.AsQueryable());
        _mockUow.Setup(u => u.BeginTransactionAsync()).Returns(Task.CompletedTask);
        _mockRepo.Setup(r => r.UpdateAsync(existing)).Returns(Task.CompletedTask);
        _mockUow.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        var expectedDto = new LessonDto { Id = id, Title = dto.Title };
        _mockMapper
            .Setup(m => m.Map(dto, existing))
            .Returns(existing);
        _mockMapper
            .Setup(m => m.Map<LessonDto>(existing))
            .Returns(expectedDto);

        // Act
        var response = await _service.UpdateAsync(id, dto);

        // Assert
        _mockLinkedListService.Verify(s =>
            s.RemoveFromLinkedListAsync(It.IsAny<Lesson>(), It.IsAny<List<Lesson>>()),
            Times.Never);
        _mockLinkedListService.Verify(s =>
            s.InsertIntoLinkedListAsync(It.IsAny<Lesson>(), It.IsAny<List<Lesson>>()),
            Times.Never);

        _mockRepo.Verify(r =>
            r.UpdateAsync(It.Is<Lesson>(l => l == existing)),
            Times.Once);
        _mockUow.Verify(u => u.SaveChangesAsync(), Times.Once);
        _mockUow.Verify(u => u.CommitTransactionAsync(), Times.Never);

        Assert.True(response.IsSuccess);
        Assert.Equal("Lesson updated successfully.", response.Message);
        Assert.Equal(expectedDto, response.Data);
    }

    [Fact]
    public async Task UpdateAsync_WhenMovedToTail_UpdatesTailAndLesson()
    {
        // Arrange
        var id = Guid.NewGuid();
        var section = Guid.NewGuid();
        var originalPrev = Guid.NewGuid();
        var otherLessonId = Guid.NewGuid();

        // existing lesson initially at some non‐tail position
        var existing = new Lesson
        {
            Id = id,
            SectionId = section,
            PreviousId = originalPrev,   // will get cleared by mapper
            NextId = null
        };
        // sibling is the only other non‐deleted lesson
        var sibling = new Lesson
        {
            Id = otherLessonId,
            SectionId = section,
            NextId = null            // current tail
        };

        var dto = new UpdateLessonDto
        {
            Id = id,
            SectionId = section,
            Title = "Moved Lesson",
            PreviousId = null,           // we want a pure tail move
            NextId = null
        };

        // 1) repo.GetByIdAsync → existing
        _mockRepo.Setup(r => r.GetByIdAsync(id))
                 .ReturnsAsync(existing);

        // 2) repo.GetQueryAsync → [existing, sibling]
        _mockRepo.Setup(r => r.GetQueryAsync())
                 .ReturnsAsync(new[] { existing, sibling }.AsQueryable());

        _mockUow.Setup(u => u.BeginTransactionAsync()).Returns(Task.CompletedTask);

        // 3) RemoveFromLinkedListAsync does nothing here (no matched PreviousId in list)
        _mockLinkedListService
            .Setup(s => s.RemoveFromLinkedListAsync(existing, It.IsAny<List<Lesson>>()))
            .Returns(Task.CompletedTask);

        // 4) **Correct mapper stub**: apply dto pointers to existing
        _mockMapper
            .Setup(m => m.Map(dto, existing))
            .Returns(() =>
            {
                existing.PreviousId = dto.PreviousId; // null
                existing.NextId = dto.NextId;     // null
                return existing;
            });

        // 5) stub UpdateAsync on sibling & existing
        _mockRepo.Setup(r => r.UpdateAsync(It.Is<Lesson>(l => l.Id == otherLessonId)))
                 .Returns(Task.CompletedTask);
        _mockRepo.Setup(r => r.UpdateAsync(existing))
                 .Returns(Task.CompletedTask);

        _mockUow.Setup(u => u.CommitTransactionAsync()).Returns(Task.CompletedTask);

        // and mapping back to DTO
        var mappedDto = new LessonDto { Id = id, Title = dto.Title };
        _mockMapper.Setup(m => m.Map<LessonDto>(existing)).Returns(mappedDto);

        // Act
        var response = await _service.UpdateAsync(id, dto);

        // Assert
        // 1) sibling.NextId was set to existing.Id
        _mockRepo.Verify(r => r.UpdateAsync(
            It.Is<Lesson>(l => l.Id == otherLessonId && l.NextId == id)
        ), Times.Once);

        // 2) then existing itself is updated
        _mockRepo.Verify(r => r.UpdateAsync(
            It.Is<Lesson>(l => l == existing)
        ), Times.Once);

        _mockUow.Verify(u => u.CommitTransactionAsync(), Times.Once);

        Assert.True(response.IsSuccess);
        Assert.Equal(mappedDto, response.Data);
    }

    [Fact]
    public async Task UpdateAsync_WhenMovedWithPointers_UsesLinkedListService()
    {
        // Arrange
        var id = Guid.NewGuid();
        var section = Guid.NewGuid();
        var prevId = Guid.NewGuid();
        var nextId = Guid.NewGuid();

        // existing lesson initially unlinked
        var existing = new Lesson
        {
            Id = id,
            SectionId = section,
            PreviousId = null,
            NextId = null
        };
        var dto = new UpdateLessonDto
        {
            Id = id,
            SectionId = section,
            Title = "Insert Between",
            PreviousId = prevId,
            NextId = nextId
        };

        _mockRepo.Setup(r => r.GetByIdAsync(id))
                 .ReturnsAsync(existing);

        // simulate whatever lessons exist in that section
        var lessonsInSection = new List<Lesson> {
        new Lesson { Id = prevId, SectionId = section, NextId     = nextId },
        new Lesson { Id = nextId, SectionId = section, PreviousId = prevId }
    }.AsQueryable();
        _mockRepo.Setup(r => r.GetQueryAsync())
                 .ReturnsAsync(lessonsInSection);

        _mockUow.Setup(u => u.BeginTransactionAsync()).Returns(Task.CompletedTask);
        _mockLinkedListService
            .Setup(s => s.RemoveFromLinkedListAsync(existing, It.IsAny<List<Lesson>>()))
            .Returns(Task.CompletedTask);

        _mockMapper
          .Setup(m => m.Map(dto, existing))
          .Callback<UpdateLessonDto, Lesson>((src, dest) => {
              dest.PreviousId = src.PreviousId;
              dest.NextId = src.NextId;
          })
          .Returns(existing);

        _mockLinkedListService
            .Setup(s => s.InsertIntoLinkedListAsync(existing, It.IsAny<List<Lesson>>()))
            .Returns(Task.CompletedTask);

        _mockRepo.Setup(r => r.UpdateAsync(existing)).Returns(Task.CompletedTask);
        _mockUow.Setup(u => u.CommitTransactionAsync()).Returns(Task.CompletedTask);
        var mappedDto = new LessonDto { Id = id, Title = dto.Title };
        _mockMapper.Setup(m => m.Map<LessonDto>(existing)).Returns(mappedDto);

        // Act
        var response = await _service.UpdateAsync(id, dto);

        // Assert
        _mockLinkedListService.Verify(s =>
            s.RemoveFromLinkedListAsync(existing, It.IsAny<List<Lesson>>()), Times.Once);
        _mockLinkedListService.Verify(s =>
            s.InsertIntoLinkedListAsync(existing, It.IsAny<List<Lesson>>()), Times.Once);

        _mockRepo.Verify(r => r.UpdateAsync(existing), Times.Once);
        _mockUow.Verify(u => u.CommitTransactionAsync(), Times.Once);

        Assert.True(response.IsSuccess);
        Assert.Equal(mappedDto, response.Data);
    }

    [Fact]
    public async Task UpdateAsync_WhenUpdateThrows_RollsBackAndRethrows()
    {
        // Arrange
        var sectionId = Guid.NewGuid();
        var id = Guid.NewGuid();

        // existing lesson in DB
        var existing = new Lesson
        {
            Id = id,
            SectionId = sectionId,
            // we don't care about PreviousId/NextId here
        };

        // DTO must have Id, SectionId and a non‐empty Title
        var dto = new UpdateLessonDto
        {
            Id = id,
            SectionId = sectionId,
            Title = "Some Valid Title",
            // leave PreviousId/NextId both null so it goes through the "not moved" branch
        };

        // 1) GetByIdAsync returns our existing entity
        _mockRepo
          .Setup(r => r.GetByIdAsync(id))
          .ReturnsAsync(existing);

        // 2) GetQueryAsync returns at least the existing entity
        _mockRepo
          .Setup(r => r.GetQueryAsync())
          .ReturnsAsync(new[] { existing }.AsQueryable());

        // 3) BeginTransaction succeeds
        _mockUow
          .Setup(u => u.BeginTransactionAsync())
          .Returns(Task.CompletedTask);

        // 4) Stub mapper.Map(dto, existing) to actually write Title into the entity
        _mockMapper
          .Setup(m => m.Map(dto, existing))
          .Callback<UpdateLessonDto, Lesson>((src, dest) => {
              dest.Title = src.Title;
          })
          .Returns(existing);

        // 5) Now simulate a failure in UpdateAsync
        _mockRepo
          .Setup(r => r.UpdateAsync(It.IsAny<Lesson>()))
          .ThrowsAsync(new InvalidOperationException("DB error"));

        // 6) Rollback should be called
        _mockUow
          .Setup(u => u.RollbackTransactionAsync())
          .Returns(Task.CompletedTask);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.UpdateAsync(id, dto)
        );

        // Verify rollback was invoked, and no commit
        _mockUow.Verify(u => u.RollbackTransactionAsync(), Times.Once);
        _mockUow.Verify(u => u.CommitTransactionAsync(), Times.Never);
    }
}
