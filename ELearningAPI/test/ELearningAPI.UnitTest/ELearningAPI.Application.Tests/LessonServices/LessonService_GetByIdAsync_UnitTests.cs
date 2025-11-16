using AutoMapper;
using ELearningAPI.Application.DTOs.Lesson;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Services;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using System.Linq.Expressions;
using System.Net;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.LessonServices;

public class LessonService_GetByIdAsync_UnitTests
{
    private readonly Mock<IUnitOfWork> _mockUow;
    private readonly Mock<IRepository<Lesson, Guid>> _mockRepo;
    private readonly Mock<IRepository<UserLessonProgress, Guid>> _mockUserLessonProgressRepo;
    private readonly Mock<IMapper> _mockMapper;
    private readonly Mock<ICurrentUserService> _mockCurrentUserService;
    private readonly LessonService _service;
    private readonly Mock<ICacheService> _mockCacheService;

    public LessonService_GetByIdAsync_UnitTests()
    {
        _mockUow = new Mock<IUnitOfWork>();
        _mockRepo = new Mock<IRepository<Lesson, Guid>>();
        _mockUserLessonProgressRepo = new Mock<IRepository<UserLessonProgress, Guid>>();
        _mockMapper = new Mock<IMapper>();
        _mockCurrentUserService = new Mock<ICurrentUserService>();
        _mockCacheService = new Mock<ICacheService>();

        _mockUow.Setup(u => u.GetRepository<Lesson, Guid>())
            .Returns(_mockRepo.Object);
        _mockUow.Setup(u => u.GetRepository<UserLessonProgress, Guid>())
            .Returns(_mockUserLessonProgressRepo.Object);

        _mockUserLessonProgressRepo
            .Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<UserLessonProgress, bool>>>()))
            .ReturnsAsync((UserLessonProgress)null);

        _mockCurrentUserService
            .SetupGet(c => c.UserId)
            .Returns(Guid.Empty);

        _service = new LessonService(
            new Mock<ILogger<LessonService>>().Object,
            _mockUow.Object,
            _mockMapper.Object,
            new Mock<ILinkedListService>().Object,
            _mockCurrentUserService.Object,
            _mockCacheService.Object
        );
    }

    [Fact]
    public async Task GetByIdAsync_LessonNotFound_ThrowsNotFoundException()
    {
        // Arrange
        var id = Guid.NewGuid();
        _mockRepo
            .Setup(r => r.GetByIdAsync(
                id,
                It.IsAny<Expression<Func<Lesson, object>>[]>()
            ))
            .ReturnsAsync((Lesson)null);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _service.GetByIdAsync(id));
    }

    [Fact]
    public async Task GetByIdAsync_LessonFound_ReturnsLessonDto()
    {
        // Arrange
        var id = Guid.NewGuid();
        var sectionId = Guid.NewGuid();

        var lesson = new Lesson
        {
            Id = id,
            SectionId = sectionId,
            Title = "Test Lesson",
            Slug = "test-lesson",
            LessonMaterials = new List<LessonMaterial>()
        };

        _mockRepo
            .Setup(r => r.GetByIdAsync(
                id,
                It.IsAny<Expression<Func<Lesson, object>>[]>()
            ))
            .ReturnsAsync(lesson);

        var expectedDto = new LessonDto
        {
            Id = id,
            SectionId = sectionId,
            Title = "Test Lesson",
            Slug = "test-lesson"
        };

        _mockMapper
            .Setup(m => m.Map<LessonDto>(lesson))
            .Returns(expectedDto);

        // Act
        var response = await _service.GetByIdAsync(id);

        // Assert
        Assert.True(response.IsSuccess);
        Assert.Equal(expectedDto, response.Data);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}