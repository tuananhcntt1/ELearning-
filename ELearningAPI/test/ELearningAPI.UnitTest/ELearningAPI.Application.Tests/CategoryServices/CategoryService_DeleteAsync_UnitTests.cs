using AutoMapper;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Services;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.CategoryServices;

public class CategoryService_DeleteAsync_UnitTests
{
    private readonly Mock<IUnitOfWork> _mockUnitOfWork;
    private readonly Mock<IRepository<Category, Guid>> _mockRepo;
    private readonly Mock<IMapper> _mockMapper;
    private readonly Mock<ICacheService> _mockCacheService;
    private readonly Mock<ICurrentUserService> _mockCurrentUser;
    private readonly Mock<ILogger<CategoryService>> _mockLogger;
    private readonly CategoryService _service;

    public CategoryService_DeleteAsync_UnitTests()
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
    public async Task DeleteAsync_Success()
    {
        // Arrange
        var categoryId = Guid.NewGuid();
        var existingCategory = new Category
        {
            Id = categoryId,
            Name = "Category To Delete",
            Slug = "category-to-delete"
        };

        // Simulate repository returning a valid category for the given ID
        _mockRepo
            .Setup(r => r.GetByIdAsync(categoryId))
            .ReturnsAsync(existingCategory);

        // Capture the category passed into DeleteAsync
        Category capturedCategory = null;
        _mockRepo
            .Setup(r => r.DeleteAsync(It.IsAny<Category>()))
            .Callback<Category>(c => capturedCategory = c)
            .Returns(Task.CompletedTask);

        // Simulate SaveChangesAsync completing successfully
        _mockUnitOfWork
            .Setup(u => u.SaveChangesAsync())
            .ReturnsAsync(1);

        // Act
        var response = await _service.DeleteAsync(categoryId);

        // Assert
        Assert.True(response.IsSuccess);
        Assert.Equal("Category deleted successfully.", response.Message);

        // Verify GetByIdAsync was called once with the correct ID
        _mockRepo.Verify(
            r => r.GetByIdAsync(categoryId),
            Times.Once
        );

        // Verify DeleteAsync was called once with the retrieved category
        _mockRepo.Verify(r => r.DeleteAsync(It.IsAny<Category>()), Times.Once);
        Assert.NotNull(capturedCategory);
        Assert.Equal(existingCategory.Id, capturedCategory.Id);

        // Verify SaveChangesAsync was called once on the unit of work
        _mockUnitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ThrowsNotFound_WhenCategoryDoesNotExist()
    {
        // Arrange
        var categoryId = Guid.NewGuid();

        // Simulate repository returning null for GetByIdAsync
        _mockRepo
            .Setup(r => r.GetByIdAsync(categoryId))
            .ReturnsAsync((Category)null);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<NotFoundException>(() => _service.DeleteAsync(categoryId));
        Assert.Equal("Category not found.", exception.Message);

        // Verify that DeleteAsync and SaveChangesAsync were never called
        _mockRepo.Verify(r => r.DeleteAsync(It.IsAny<Category>()), Times.Never);
        _mockUnitOfWork.Verify(u => u.SaveChangesAsync(), Times.Never);
    }
}
