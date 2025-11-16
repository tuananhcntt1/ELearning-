using ELearningAPI.Application.Services;
using ELearningAPI.Domain.Interfaces;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.LinkedListServices
{
    public class LinkedListService_OrderByLinkedList_UnitTests
    {
        private readonly LinkedListService _service;

        public LinkedListService_OrderByLinkedList_UnitTests()
        {
            var mockUow = new Mock<IUnitOfWork>(); // not used for this method
            _service = new LinkedListService(mockUow.Object);
        }

        [Fact]
        public void OrderByLinkedList_ShouldOrderCorrectly()
        {
            var id1 = Guid.NewGuid();
            var id2 = Guid.NewGuid();
            var id3 = Guid.NewGuid();

            var e1 = new Dummy { Id = id1, PreviousId = null, NextId = id2 };
            var e2 = new Dummy { Id = id2, PreviousId = id1, NextId = id3 };
            var e3 = new Dummy { Id = id3, PreviousId = id2, NextId = null };

            var unordered = new List<Dummy> { e3, e1, e2 };

            var result = _service.OrderByLinkedList(
                unordered,
                x => x.Id,
                x => x.PreviousId,
                x => x.NextId);

            Assert.Equal(new[] { id1, id2, id3 }, result.Select(r => r.Id));
        }

        [Fact]
        public void OrderByLinkedList_ShouldReturnOriginalIfNoHead()
        {
            var id1 = Guid.NewGuid();
            var id2 = Guid.NewGuid();

            var e1 = new Dummy { Id = id1, PreviousId = id2 };
            var e2 = new Dummy { Id = id2, PreviousId = id1 };

            var input = new List<Dummy> { e1, e2 };

            var result = _service.OrderByLinkedList(
                input,
                x => x.Id,
                x => x.PreviousId,
                x => x.NextId);

            Assert.Equal(input, result); // fallback to original order
        }

        [Fact]
        public void OrderByLinkedList_ShouldStopIfNextIsMissing()
        {
            var id1 = Guid.NewGuid();
            var id2 = Guid.NewGuid(); // will be missing

            var e1 = new Dummy { Id = id1, PreviousId = null, NextId = id2 };

            var result = _service.OrderByLinkedList(
                new List<Dummy> { e1 },
                x => x.Id,
                x => x.PreviousId,
                x => x.NextId);

            Assert.Single(result);
            Assert.Equal(id1, result[0].Id);
        }

        [Fact]
        public void OrderByLinkedList_ShouldHandleEmptyList()
        {
            var result = _service.OrderByLinkedList<Dummy>(
                Enumerable.Empty<Dummy>(),
                x => x.Id,
                x => x.PreviousId,
                x => x.NextId);

            Assert.Empty(result);
        }

        [Fact]
        public void OrderByLinkedList_ShouldThrowIfDuplicateIds()
        {
            var id = Guid.NewGuid();

            var e1 = new Dummy { Id = id, PreviousId = null, NextId = null };
            var e2 = new Dummy { Id = id, PreviousId = null, NextId = null };

            var input = new List<Dummy> { e1, e2 };

            Assert.Throws<ArgumentException>(() => _service.OrderByLinkedList(
                input,
                x => x.Id,
                x => x.PreviousId,
                x => x.NextId));
        }
    }
    public class Dummy : ILinkedList
    {
        public Guid Id { get; set; }
        public Guid? PreviousId { get; set; }
        public Guid? NextId { get; set; }
    }
}
