using ELearningAPI.Application.Services;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.LinkedListServices;

public class LinkedListService_InsertIntoLinkedListAsync_UnitTests
{
    private readonly Mock<IUnitOfWork> _mockUow;
    private readonly Mock<IRepository<Lesson, Guid>> _mockRepo;
    private readonly LinkedListService _service;

    public LinkedListService_InsertIntoLinkedListAsync_UnitTests()
    {
        _mockUow = new Mock<IUnitOfWork>();
        _mockRepo = new Mock<IRepository<Lesson, Guid>>();
        _mockUow
            .Setup(u => u.GetRepository<Lesson, Guid>())
            .Returns(_mockRepo.Object);
        _service = new LinkedListService(_mockUow.Object);
    }

    [Fact]
    public async Task InsertIntoLinkedListAsync_WhenBetweenTwoLessons_UpdatesBothNeighbors()
    {
        var idA = Guid.NewGuid();
        var idB = Guid.NewGuid();
        var idC = Guid.NewGuid();

        var lessonA = new Lesson { Id = idA, NextId = idC };
        var lessonC = new Lesson { Id = idC, PreviousId = idA };
        var newLesson = new Lesson { Id = idB, PreviousId = idA, NextId = idC };
        var existing = new List<Lesson> { lessonA, lessonC };

        await _service.InsertIntoLinkedListAsync(newLesson, existing);

        _mockRepo.Verify(r => r.UpdateAsync(It.Is<Lesson>(l => l.Id == idA && l.NextId == idB)), Times.Once);
        _mockRepo.Verify(r => r.UpdateAsync(It.Is<Lesson>(l => l.Id == idC && l.PreviousId == idB)), Times.Once);
    }

    [Fact]
    public async Task InsertIntoLinkedListAsync_WhenAtHead_UpdatesNextOnly()
    {
        var idB = Guid.NewGuid();
        var idC = Guid.NewGuid();

        var lessonC = new Lesson { Id = idC };
        var newLesson = new Lesson { Id = idB, PreviousId = null, NextId = idC };
        var existing = new List<Lesson> { lessonC };

        await _service.InsertIntoLinkedListAsync(newLesson, existing);

        _mockRepo.Verify(r => r.UpdateAsync(It.Is<Lesson>(l => l.Id == idC && l.PreviousId == idB)), Times.Once);
        _mockRepo.Verify(r => r.UpdateAsync(It.Is<Lesson>(l => l.Id != idC)), Times.Never);
    }

    [Fact]
    public async Task InsertIntoLinkedListAsync_WhenAtTail_UpdatesPreviousOnly()
    {
        var idA = Guid.NewGuid();
        var idB = Guid.NewGuid();

        var lessonA = new Lesson { Id = idA };
        var newLesson = new Lesson { Id = idB, PreviousId = idA, NextId = null };
        var existing = new List<Lesson> { lessonA };

        await _service.InsertIntoLinkedListAsync(newLesson, existing);

        _mockRepo.Verify(r => r.UpdateAsync(It.Is<Lesson>(l => l.Id == idA && l.NextId == idB)), Times.Once);
        _mockRepo.Verify(r => r.UpdateAsync(It.Is<Lesson>(l => l.Id != idA)), Times.Never);
    }

    [Fact]
    public async Task InsertIntoLinkedListAsync_WhenNoNeighbors_DoesNotCallUpdateAsync()
    {
        var idB = Guid.NewGuid();
        var newLesson = new Lesson { Id = idB, PreviousId = null, NextId = null };
        var existing = new List<Lesson>();

        await _service.InsertIntoLinkedListAsync(newLesson, existing);

        _mockRepo.Verify(r => r.UpdateAsync(It.IsAny<Lesson>()), Times.Never);
    }

    [Fact]
    public async Task InsertIntoLinkedListAsync_WhenPreviousNotFound_ShouldNotThrow()
    {
        var idB = Guid.NewGuid();
        var missingPrevId = Guid.NewGuid();
        var lessonC = new Lesson { Id = Guid.NewGuid() };

        var newLesson = new Lesson { Id = idB, PreviousId = missingPrevId, NextId = null };
        var existing = new List<Lesson> { lessonC };

        await _service.InsertIntoLinkedListAsync(newLesson, existing);

        _mockRepo.Verify(r => r.UpdateAsync(It.IsAny<Lesson>()), Times.Never);
    }

    [Fact]
    public async Task InsertIntoLinkedListAsync_WhenNextNotFound_ShouldNotThrow()
    {
        var idB = Guid.NewGuid();
        var missingNextId = Guid.NewGuid();
        var lessonA = new Lesson { Id = Guid.NewGuid() };

        var newLesson = new Lesson { Id = idB, PreviousId = null, NextId = missingNextId };
        var existing = new List<Lesson> { lessonA };

        await _service.InsertIntoLinkedListAsync(newLesson, existing);

        _mockRepo.Verify(r => r.UpdateAsync(It.IsAny<Lesson>()), Times.Never);
    }

    [Fact]
    public async Task InsertIntoLinkedListAsync_WhenDuplicateIdsInList_ShouldUpdateFirstMatch()
    {
        var idA = Guid.NewGuid();
        var idB = Guid.NewGuid();

        var duplicate = new Lesson { Id = idA };
        var newLesson = new Lesson { Id = idB, PreviousId = idA };
        var duplicate2 = new Lesson { Id = idA }; // will be ignored by List.Find after the first

        var existing = new List<Lesson> { duplicate, duplicate2 };

        await _service.InsertIntoLinkedListAsync(newLesson, existing);

        _mockRepo.Verify(r => r.UpdateAsync(It.Is<Lesson>(l => l.Id == idA && l.NextId == idB)), Times.Once);
    }

}