using AutoMapper;
using ELearningAPI.Application.Common.Cache;
using ELearningAPI.Application.DTOs.Category;
using ELearningAPI.Application.Services;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.CategoryServices;

public class CategoryService_GetAllAsync_UnitTests
{
    private readonly Mock<IUnitOfWork> _mockUnitOfWork;
    private readonly Mock<IRepository<Category, Guid>> _mockRepo;
    private readonly Mock<IMapper> _mockMapper;
    private readonly Mock<ICurrentUserService> _mockCurrentUser;
    private readonly Mock<ICacheService> _mockCacheService;
    private readonly Mock<ILogger<CategoryService>> _mockLogger;
    private readonly CategoryService _service;

    public CategoryService_GetAllAsync_UnitTests()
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
    public async Task GetAllAsync_ReturnsAllDtos()
    {
        // Arrange
        var categories = new List<Category>
            {
                new Category { Id = Guid.NewGuid(), Name = "Cat1", Slug = "cat1" },
                new Category { Id = Guid.NewGuid(), Name = "Cat2", Slug = "cat2" }
            };

        // Simulate repository returning an IQueryable<Category>
        _mockRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(categories.AsQueryable());

        // Prepare corresponding DTOs
        var categoryDtos = new List<CategoryDto>
            {
                new CategoryDto { Id = categories[0].Id, Name = "Cat1", Slug = "cat1" },
                new CategoryDto { Id = categories[1].Id, Name = "Cat2", Slug = "cat2" }
            };

        // Configure mapper to map IEnumerable<Category> to IEnumerable<CategoryDto>
        _mockMapper
            .Setup(m => m.Map<IEnumerable<CategoryDto>>(It.IsAny<IEnumerable<Category>>()))
            .Returns(categoryDtos);

        // Simulate cache
        _mockCacheService
            .Setup(c => c.GetOrSetAsync(
                CacheKeys.AllCategories,
                It.IsAny<Func<CancellationToken, Task<IEnumerable<CategoryDto>>>>(),
                It.Is<IEnumerable<string>>(tags => tags.SequenceEqual(new[] { CacheTags.Category })),
                default))
            .Returns((string key, Func<CancellationToken, Task<IEnumerable<CategoryDto>>> factory, IEnumerable<string> tags, CancellationToken token) =>
            {
                return factory(token);
            });

        // Act
        var response = await _service.GetAllAsync();

        // Assert
        Assert.True(response.IsSuccess);
        Assert.NotNull(response.Data);
        Assert.Equal(2, response.Data.Count());
        Assert.Equal(categoryDtos, response.Data);

        // Verify GetQueryAsync was called once
        _mockRepo.Verify(r => r.GetQueryAsync(), Times.Once);

        // Verify mapper was invoked
        _mockMapper.Verify(m => m.Map<IEnumerable<CategoryDto>>(It.IsAny<IEnumerable<Category>>()), Times.Once);
    }
}
