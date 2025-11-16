using AutoMapper;
using ELearningAPI.Application.Common.Cache;
using ELearningAPI.Application.DTOs.Category;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Services;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.CategoryServices;

public class CategoryService_GetByIdAsync_UnitTests
{
    private readonly Mock<IUnitOfWork> _mockUnitOfWork;
    private readonly Mock<IRepository<Category, Guid>> _mockRepo;
    private readonly Mock<IMapper> _mockMapper;
    private readonly Mock<ICurrentUserService> _mockCurrentUser;
    private readonly Mock<ICacheService> _mockCacheService;
    private readonly Mock<ILogger<CategoryService>> _mockLogger;
    private readonly CategoryService _service;

    public CategoryService_GetByIdAsync_UnitTests()
    {
        _mockUnitOfWork = new Mock<IUnitOfWork>();
        _mockRepo = new Mock<IRepository<Category, Guid>>();
        _mockMapper = new Mock<IMapper>();
        _mockCurrentUser = new Mock<ICurrentUserService>();
        _mockCacheService = new Mock<ICacheService>();
        _mockLogger = new Mock<ILogger<CategoryService>>();
        _mockUnitOfWork
            .Setup(u => u.GetRepository<Category, Guid>())
            .Returns(_mockRepo.Object);

        _service = new CategoryService(
            _mockUnitOfWork.Object,
            _mockMapper.Object,
            _mockCacheService.Object,
            _mockCurrentUser.Object,
            _mockLogger.Object
        );
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsDto_WhenCategoryExists()
    {
        // Arrange
        var categoryId = Guid.NewGuid();
        var existingCategory = new Category
        {
            Id = categoryId,
            Name = "Existing",
            Slug = "existing"
        };

        // Simulate repository returning the category
        _mockRepo
            .Setup(r => r.GetByIdAsync(categoryId))
            .ReturnsAsync(existingCategory);

        // Prepare a DTO for this category
        var categoryDto = new CategoryDto
        {
            Id = categoryId,
            Name = "Existing",
            Slug = "existing"
        };

        // Configure mapper to map Category to CategoryDto
        _mockMapper
            .Setup(m => m.Map<CategoryDto>(existingCategory))
            .Returns(categoryDto);

        // Simulate cache
        _mockCacheService
            .Setup(c => c.GetOrSetAsync(
                CacheKeys.CategoryById(categoryId),
                It.IsAny<Func<CancellationToken, Task<CategoryDto>>>(),
                It.Is<IEnumerable<string>>(tags => tags.SequenceEqual(new[] { CacheTags.Category })),
                default))
            .Returns((string key, Func<CancellationToken, Task<CategoryDto>> factory, IEnumerable<string> tags, CancellationToken token) =>
            {
                return factory(token);
            });


        // Act
        var response = await _service.GetByIdAsync(categoryId);

        // Assert
        Assert.True(response.IsSuccess);
        Assert.Equal(categoryDto, response.Data);

        // Verify GetByIdAsync was called once with the correct ID
        _mockRepo.Verify(r => r.GetByIdAsync(categoryId), Times.Once);

        // Verify mapper was invoked
        _mockMapper.Verify(m => m.Map<CategoryDto>(existingCategory), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_ThrowsNotFound_WhenCategoryDoesNotExist()
    {
        // Arrange
        var categoryId = Guid.NewGuid();

        // Simulate repository returning null
        _mockRepo
            .Setup(r => r.GetByIdAsync(categoryId))
            .ReturnsAsync((Category)null);

        // Simulate cache
        _mockCacheService
            .Setup(c => c.GetOrSetAsync(
                CacheKeys.CategoryById(categoryId),
                It.IsAny<Func<CancellationToken, Task<CategoryDto>>>(),
                It.Is<IEnumerable<string>>(tags => tags.SequenceEqual(new[] { CacheTags.Category })),
                default))
            .Returns((string key, Func<CancellationToken, Task<CategoryDto>> factory, IEnumerable<string> tags, CancellationToken token) =>
            {
                return factory(token);
            });

        // Act & Assert
        var exception = await Assert.ThrowsAsync<NotFoundException>(() => _service.GetByIdAsync(categoryId));
        Assert.Equal("Category not found.", exception.Message);

        // Verify that mapper was never invoked
        _mockMapper.Verify(m => m.Map<CategoryDto>(It.IsAny<Category>()), Times.Never);
    }
}
