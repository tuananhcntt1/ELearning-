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

public class LessonService_GetBySectionIdAsync_UnitTests
{
    private readonly Mock<IUnitOfWork> _mockUow;
    private readonly Mock<IRepository<Lesson, Guid>> _mockRepo;
    private readonly Mock<IMapper> _mockMapper;
    private readonly LessonService _service;
    private readonly Mock<ICurrentUserService> _mockCurrentUserService;
    private readonly Mock<ILinkedListService> _mockLinkedListService;
    protected readonly Mock<ICacheService> _mockCacheService;

    public LessonService_GetBySectionIdAsync_UnitTests()
    {
        _mockUow = new Mock<IUnitOfWork>();
        _mockRepo = new Mock<IRepository<Lesson, Guid>>();
        _mockMapper = new Mock<IMapper>();
        _mockCurrentUserService = new Mock<ICurrentUserService>();
        _mockLinkedListService = new Mock<ILinkedListService>();
        _mockCacheService = new Mock<ICacheService>();


        // UnitOfWork returns our lesson repo
        _mockUow.Setup(u => u.GetRepository<Lesson, Guid>())
                .Returns(_mockRepo.Object);

        _service = new LessonService(
            new Mock<ILogger<LessonService>>().Object,
            _mockUow.Object,
            _mockMapper.Object,
            _mockLinkedListService.Object,
            _mockCurrentUserService.Object,
            _mockCacheService.Object
        );
    }

    [Fact]
    public async Task GetBySectionIdAsync_NoLessons_ReturnsEmptyList()
    {
        // Arrange
        var sectionId = Guid.NewGuid();

        // Repo returns empty query
        _mockRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(Enumerable.Empty<Lesson>().AsQueryable());

        // Mapper should never be called, but set up to be safe
        _mockMapper
            .Setup(m => m.Map<IEnumerable<LessonDto>>(It.IsAny<IEnumerable<Lesson>>()))
            .Returns((IEnumerable<Lesson> src) => src.Select(l => new LessonDto { Id = l.Id }));

        // Act
        var response = await _service.GetBySectionIdAsync(sectionId);

        // Assert
        Assert.True(response.IsSuccess);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Empty(response.Data);
    }

    [Fact]
    public async Task GetBySectionIdAsync_WithLessons_ReturnsMappedDtos()
    {
        // Arrange
        var sectionId = Guid.NewGuid();
        var lessons = new[]
        {
                new Lesson { Id = Guid.NewGuid(), SectionId = sectionId, Title = "L1" },
                new Lesson { Id = Guid.NewGuid(), SectionId = sectionId, Title = "L2" },
                // Also include a lesson from a different section to verify filtering
                new Lesson { Id = Guid.NewGuid(), SectionId = Guid.NewGuid(), Title = "Other" }
            }.AsQueryable();

        _mockRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(lessons);

        _mockLinkedListService.Setup(x => x
            .OrderByLinkedList(
                It.IsAny<IEnumerable<Lesson>>(),
                It.IsAny<Func<Lesson, Guid>>(),
                It.IsAny<Func<Lesson, Guid?>>(),
                It.IsAny<Func<Lesson, Guid?>>()))
            .Returns(lessons
                .Where(l => l.SectionId == sectionId)
                .ToList());

        // Map only the two matching lessons
        _mockMapper
            .Setup(m => m.Map<IEnumerable<LessonDto>>(
                It.Is<IEnumerable<Lesson>>(src =>
                    src.All(l => l.SectionId == sectionId))))
            .Returns((IEnumerable<Lesson> src) =>
                src.Select(l => new LessonDto
                {
                    Id = l.Id,
                    SectionId = l.SectionId,
                    Title = l.Title
                }));

        // Act
        var response = await _service.GetBySectionIdAsync(sectionId);

        // Assert
        Assert.True(response.IsSuccess);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var data = response.Data.ToList();
        Assert.Equal(2, data.Count);
        Assert.All(data, dto => Assert.Equal(sectionId, dto.SectionId));
        Assert.Contains(data, dto => dto.Title == "L1");
        Assert.Contains(data, dto => dto.Title == "L2");
    }

    [Fact]
    public async Task GetBySectionIdAsync_MapperThrows_PropagatesException()
    {
        // Arrange
        var sectionId = Guid.NewGuid();
        var lessons = new[] { new Lesson { Id = Guid.NewGuid(), SectionId = sectionId } }
                      .AsQueryable();

        _mockRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(lessons);

        _mockMapper
            .Setup(m => m.Map<IEnumerable<LessonDto>>(It.IsAny<IEnumerable<Lesson>>()))
            .Throws<AutoMapperMappingException>();

        // Act & Assert
        await Assert.ThrowsAsync<AutoMapperMappingException>(
            () => _service.GetBySectionIdAsync(sectionId)
        );
    }
}