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

public class LessonService_GetBySlugAsync_UnitTests
{
    private readonly Mock<IUnitOfWork> _mockUow;
    private readonly Mock<IRepository<Lesson, Guid>> _mockRepo;
    private readonly Mock<IRepository<UserLessonProgress, Guid>> _mockUserLessonProgressRepo;
    private readonly Mock<IMapper> _mockMapper;
    private readonly Mock<ICurrentUserService> _mockCurrentUserService;
    private readonly LessonService _service;
    private readonly Mock<ICacheService> _mockCacheService;

    public LessonService_GetBySlugAsync_UnitTests()
    {
        _mockUow = new Mock<IUnitOfWork>();
        _mockRepo = new Mock<IRepository<Lesson, Guid>>();
        _mockUserLessonProgressRepo = new Mock<IRepository<UserLessonProgress, Guid>>();
        _mockMapper = new Mock<IMapper>();
        _mockCurrentUserService = new Mock<ICurrentUserService>();
        _mockCacheService = new Mock<ICacheService>();

        // Repository setups
        _mockUow.Setup(u => u.GetRepository<Lesson, Guid>())
            .Returns(_mockRepo.Object);
        _mockUow.Setup(u => u.GetRepository<UserLessonProgress, Guid>())
            .Returns(_mockUserLessonProgressRepo.Object);

        // Simulate no progress for any user
        _mockUserLessonProgressRepo
            .Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<UserLessonProgress, bool>>>()))
            .ReturnsAsync((UserLessonProgress)null);

        // Default user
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
    public async Task GetBySlugAsync_LessonNotFound_ThrowsNotFoundException()
    {
        // Arrange
        var slug = "non-existent-slug";
        _mockRepo
            .Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<Lesson, bool>>>()))
            .ReturnsAsync((Lesson)null!);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<NotFoundException>(
            () => _service.GetBySlugAsync(slug)
        );
        Assert.Contains(slug, ex.Message);
    }

    [Fact]
    public async Task GetBySlugAsync_LessonFound_ReturnsLessonDto()
    {
        // Arrange
        var slug = "existing-slug";
        var lessonId = Guid.NewGuid();
        var sectionId = Guid.NewGuid();

        var lesson = new Lesson
        {
            Id = lessonId,
            Slug = slug,
            SectionId = sectionId,
            Title = "Test Lesson",
            LessonMaterials = new System.Collections.Generic.List<LessonMaterial>()
        };
        _mockRepo
            .Setup(r => r.GetOneAsync(
                It.Is<Expression<Func<Lesson, bool>>>(expr => true)))
            .ReturnsAsync(lesson);

        var expectedDto = new LessonDto
        {
            Id = lessonId,
            Slug = slug,
            SectionId = sectionId,
            Title = "Test Lesson"
        };
        _mockMapper
            .Setup(m => m.Map<LessonDto>(lesson))
            .Returns(expectedDto);

        // Act
        var response = await _service.GetBySlugAsync(slug);

        // Assert
        Assert.True(response.IsSuccess);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(expectedDto, response.Data);
    }
}
