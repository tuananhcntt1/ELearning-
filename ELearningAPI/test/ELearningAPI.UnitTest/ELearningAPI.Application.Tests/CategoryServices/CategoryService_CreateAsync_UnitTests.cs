using System.Linq.Expressions;
using AutoMapper;
using ELearningAPI.Application.DTOs.Category;
using ELearningAPI.Application.Services;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.CategoryServices;

public class CategoryService_CreateAsync_UnitTests
{
    private readonly Mock<IUnitOfWork> _mockUnitOfWork;
    private readonly Mock<IRepository<Category, Guid>> _mockRepo;
    private readonly Mock<IMapper> _mockMapper;
    private readonly Mock<ICurrentUserService> _mockCurrentUser;
    private readonly Mock<ICacheService> _mockCacheService;
    private readonly Mock<ILogger<CategoryService>> _mockLogger;
    private readonly CategoryService _service;

    public CategoryService_CreateAsync_UnitTests()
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
    public async Task CreateAsync_Success()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _mockCurrentUser.Setup(c => c.UserId).Returns(userId);

        var dto = new CreateCategoryDto { Name = "My Test Category" };

        var newCategory = new Category
        {
            Id = Guid.NewGuid(),
            Name = dto.Name
        };

        _mockMapper
            .Setup(m => m.Map<Category>(It.IsAny<CreateCategoryDto>()))
            .Returns(newCategory);

        _mockRepo
            .Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<Category, bool>>>()
            ))
            .ReturnsAsync((Category)null);

        Category capturedCategory = null;
        _mockRepo
            .Setup(r => r.AddAsync(It.IsAny<Category>()))
            .Callback<Category>(c => capturedCategory = c)
            .Returns(Task.CompletedTask);

        _mockUnitOfWork
            .Setup(u => u.SaveChangesAsync())
            .ReturnsAsync(1);

        // Act
        var response = await _service.CreateAsync(dto);

        // Assert
        Assert.True(response.IsSuccess);
        Assert.Equal(newCategory.Id, response.Data);
        Assert.Equal("Category created successfully.", response.Message);

        _mockRepo.Verify(r => r.GetOneAsync(It.IsAny<Expression<Func<Category, bool>>>()), Times.Once);
        _mockRepo.Verify(r => r.AddAsync(It.IsAny<Category>()), Times.Once);

        Assert.NotNull(capturedCategory);
        Assert.False(string.IsNullOrEmpty(capturedCategory.Slug));

        _mockUnitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
    }
}
