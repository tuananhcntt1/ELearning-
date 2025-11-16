using ELearningAPI.Application.Services;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.LinkedListServices;

public class LinkedListService_RemoveFromLinkedListAsync_UnitTests
{
    private readonly Mock<IUnitOfWork> _mockUow;
    private readonly Mock<IRepository<Lesson, Guid>> _mockRepo;
    private readonly LinkedListService _service;

    public LinkedListService_RemoveFromLinkedListAsync_UnitTests()
    {
        _mockUow = new Mock<IUnitOfWork>();
        _mockRepo = new Mock<IRepository<Lesson, Guid>>();
        _mockUow
            .Setup(u => u.GetRepository<Lesson, Guid>())
            .Returns(_mockRepo.Object);
        _service = new LinkedListService(_mockUow.Object);
    }

    [Fact]
    public async Task RemoveFromLinkedListAsync_WhenBetweenTwoLessons_UpdatesBothNeighbors()
    {
        var idA = Guid.NewGuid();
        var idB = Guid.NewGuid();
        var idC = Guid.NewGuid();

        var lessonA = new Lesson { Id = idA, NextId = idB };
        var lessonB = new Lesson { Id = idB, PreviousId = idA, NextId = idC };
        var lessonC = new Lesson { Id = idC, PreviousId = idB };

        var existing = new List<Lesson> { lessonA, lessonB, lessonC };

        await _service.RemoveFromLinkedListAsync(lessonB, existing);

        _mockRepo.Verify(r => r.UpdateAsync(It.Is<Lesson>(l => l.Id == idA && l.NextId == idC)), Times.Once);
        _mockRepo.Verify(r => r.UpdateAsync(It.Is<Lesson>(l => l.Id == idC && l.PreviousId == idA)), Times.Once);
    }

    [Fact]
    public async Task RemoveFromLinkedListAsync_WhenAtHead_UpdatesNextNeighborOnly()
    {
        var idB = Guid.NewGuid();
        var idC = Guid.NewGuid();

        var lessonB = new Lesson { Id = idB, PreviousId = null, NextId = idC };
        var lessonC = new Lesson { Id = idC, PreviousId = idB };

        var existing = new List<Lesson> { lessonB, lessonC };

        await _service.RemoveFromLinkedListAsync(lessonB, existing);

        _mockRepo.Verify(r => r.UpdateAsync(It.Is<Lesson>(l => l.Id == idC && l.PreviousId == null)), Times.Once);
        _mockRepo.Verify(r => r.UpdateAsync(It.Is<Lesson>(l => l.Id != idC)), Times.Never);
    }

    [Fact]
    public async Task RemoveFromLinkedListAsync_WhenAtTail_UpdatesPreviousNeighborOnly()
    {
        var idA = Guid.NewGuid();
        var idB = Guid.NewGuid();

        var lessonA = new Lesson { Id = idA, NextId = idB };
        var lessonB = new Lesson { Id = idB, PreviousId = idA, NextId = null };

        var existing = new List<Lesson> { lessonA, lessonB };

        await _service.RemoveFromLinkedListAsync(lessonB, existing);

        _mockRepo.Verify(r => r.UpdateAsync(It.Is<Lesson>(l => l.Id == idA && l.NextId == null)), Times.Once);
        _mockRepo.Verify(r => r.UpdateAsync(It.Is<Lesson>(l => l.Id != idA)), Times.Never);
    }

    [Fact]
    public async Task RemoveFromLinkedListAsync_WhenNoNeighbors_DoesNotCallUpdateAsync()
    {
        var idB = Guid.NewGuid();
        var lessonB = new Lesson { Id = idB, PreviousId = null, NextId = null };
        var existing = new List<Lesson> { lessonB };

        await _service.RemoveFromLinkedListAsync(lessonB, existing);

        _mockRepo.Verify(r => r.UpdateAsync(It.IsAny<Lesson>()), Times.Never);
    }

    [Fact]
    public async Task RemoveFromLinkedListAsync_WhenPreviousNotFound_ShouldNotThrow()
    {
        var idB = Guid.NewGuid();
        var missingPrevId = Guid.NewGuid();
        var lessonC = new Lesson { Id = Guid.NewGuid() };

        var lessonB = new Lesson { Id = idB, PreviousId = missingPrevId, NextId = lessonC.Id };
        var existing = new List<Lesson> { lessonC };

        await _service.RemoveFromLinkedListAsync(lessonB, existing);

        _mockRepo.Verify(r => r.UpdateAsync(It.Is<Lesson>(l => l.Id == lessonC.Id && l.PreviousId == lessonB.PreviousId)), Times.Once);
    }

    [Fact]
    public async Task RemoveFromLinkedListAsync_WhenNextNotFound_ShouldNotThrow()
    {
        var idB = Guid.NewGuid();
        var missingNextId = Guid.NewGuid();
        var lessonA = new Lesson { Id = Guid.NewGuid() };

        var lessonB = new Lesson { Id = idB, PreviousId = lessonA.Id, NextId = missingNextId };
        var existing = new List<Lesson> { lessonA };

        await _service.RemoveFromLinkedListAsync(lessonB, existing);

        _mockRepo.Verify(r => r.UpdateAsync(It.Is<Lesson>(l => l.Id == lessonA.Id && l.NextId == lessonB.NextId)), Times.Once);
    }

    [Fact]
    public async Task RemoveFromLinkedListAsync_WithDuplicateIds_ShouldUpdateFirstMatchOnly()
    {
        var idX = Guid.NewGuid();
        var lessonX1 = new Lesson { Id = idX };
        var lessonX2 = new Lesson { Id = idX }; // duplicate

        var lessonB = new Lesson { Id = Guid.NewGuid(), PreviousId = idX, NextId = idX };
        var existing = new List<Lesson> { lessonX1, lessonX2 };

        await _service.RemoveFromLinkedListAsync(lessonB, existing);

        _mockRepo.Verify(r => r.UpdateAsync(It.Is<Lesson>(l => l.Id == idX)), Times.Exactly(2)); // one for Prev, one for Next
    }
}
