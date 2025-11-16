using AutoMapper;
using ELearningAPI.Application.DTOs.Category;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Services;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.CategoryServices;

public class CategoryService_UpdateAsync_UnitTests
{
    private readonly Mock<IUnitOfWork> _mockUnitOfWork;
    private readonly Mock<IRepository<Category, Guid>> _mockRepo;
    private readonly Mock<IMapper> _mockMapper;
    private readonly Mock<ICacheService> _mockCacheService;
    private readonly Mock<ICurrentUserService> _mockCurrentUser;
    private readonly Mock<ILogger<CategoryService>> _mockLogger;
    private readonly CategoryService _service;

    public CategoryService_UpdateAsync_UnitTests()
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
    public async Task UpdateAsync_Success_WhenNameUnchanged()
    {
        // Arrange
        var categoryId = Guid.NewGuid();
        var existingCategory = new Category
        {
            Id = categoryId,
            Name = "Original Name",
            Slug = "original-name-1234567890",
            LastModifiedBy = Guid.NewGuid(),
            LastModified = DateTime.UtcNow.AddDays(-1)
        };

        var dto = new UpdateCategoryDto
        {
            Name = "Original Name"
        };

        _mockRepo
            .Setup(r => r.GetByIdAsync(categoryId))
            .ReturnsAsync(existingCategory);

        var userId = Guid.NewGuid();
        _mockCurrentUser.Setup(c => c.UserId).Returns(userId);

        Category capturedCategory = null;
        _mockRepo
            .Setup(r => r.UpdateAsync(It.IsAny<Category>()))
            .Callback<Category>(c => capturedCategory = c)
            .Returns(Task.CompletedTask);

        _mockUnitOfWork
            .Setup(u => u.SaveChangesAsync())
            .ReturnsAsync(1);

        // Act
        var response = await _service.UpdateAsync(categoryId, dto);

        // Assert
        Assert.True(response.IsSuccess);
        Assert.Equal("Category updated successfully.", response.Message);
        Assert.Equal("original-name-1234567890", capturedCategory.Slug);
        Assert.Equal(userId, capturedCategory.LastModifiedBy);
        Assert.NotEqual(default(DateTime), capturedCategory.LastModified);

        _mockRepo.Verify(r => r.GetByIdAsync(categoryId), Times.Once);
        _mockRepo.Verify(r => r.UpdateAsync(It.IsAny<Category>()), Times.Once);
        _mockUnitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_Success_WhenNameChanged()
    {
        // Arrange
        var categoryId = Guid.NewGuid();
        var existingCategory = new Category
        {
            Id = categoryId,
            Name = "Old Name",
            Slug = "old-name-1234567890"
        };

        var dto = new UpdateCategoryDto
        {
            Name = "New Name"
        };

        _mockRepo
            .Setup(r => r.GetByIdAsync(categoryId))
            .ReturnsAsync(existingCategory);

        var userId = Guid.NewGuid();
        _mockCurrentUser.Setup(c => c.UserId).Returns(userId);

        Category capturedCategory = null;
        _mockRepo
            .Setup(r => r.UpdateAsync(It.IsAny<Category>()))
            .Callback<Category>(c => capturedCategory = c)
            .Returns(Task.CompletedTask);

        _mockUnitOfWork
            .Setup(u => u.SaveChangesAsync())
            .ReturnsAsync(1);

        // Act
        var response = await _service.UpdateAsync(categoryId, dto);

        // Assert
        Assert.True(response.IsSuccess);
        Assert.Equal("Category updated successfully.", response.Message);
        Assert.StartsWith("new-name-", capturedCategory.Slug);
        Assert.Matches(@"^new-name-[a-zA-Z0-9]+$", capturedCategory.Slug);
        Assert.Equal(userId, capturedCategory.LastModifiedBy);
        Assert.NotEqual(default(DateTime), capturedCategory.LastModified);

        _mockRepo.Verify(r => r.GetByIdAsync(categoryId), Times.Once);
        _mockRepo.Verify(r => r.UpdateAsync(It.IsAny<Category>()), Times.Once);
        _mockUnitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ThrowsNotFound_WhenCategoryDoesNotExist()
    {
        // Arrange
        var categoryId = Guid.NewGuid();
        var dto = new UpdateCategoryDto { Name = "Any Name" };

        _mockRepo
            .Setup(r => r.GetByIdAsync(categoryId))
            .ReturnsAsync((Category)null);

        var userId = Guid.NewGuid();
        _mockCurrentUser.Setup(c => c.UserId).Returns(userId);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<NotFoundException>(() => _service.UpdateAsync(categoryId, dto));
        Assert.Equal("Category not found.", exception.Message);

        _mockRepo.Verify(r => r.GetByIdAsync(categoryId), Times.Once);
        _mockRepo.Verify(r => r.UpdateAsync(It.IsAny<Category>()), Times.Never);
        _mockUnitOfWork.Verify(u => u.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ThrowsUnauthorized_WhenUserNotAuthenticated()
    {
        // Arrange
        var categoryId = Guid.NewGuid();
        var dto = new UpdateCategoryDto { Name = "Any Name" };

        _mockCurrentUser.Setup(c => c.UserId).Returns((Guid?)null);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<UnauthorizedException>(() => _service.UpdateAsync(categoryId, dto));
        Assert.Equal("User is not authenticated", exception.Message);

        _mockRepo.Verify(r => r.GetByIdAsync(It.IsAny<Guid>()), Times.Never);
        _mockRepo.Verify(r => r.UpdateAsync(It.IsAny<Category>()), Times.Never);
        _mockUnitOfWork.Verify(u => u.SaveChangesAsync(), Times.Never);
    }
}