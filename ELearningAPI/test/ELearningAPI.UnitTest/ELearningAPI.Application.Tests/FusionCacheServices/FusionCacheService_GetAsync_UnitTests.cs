using Microsoft.Extensions.Logging;
using Moq;
using ELearningAPI.Infrastructure.Services;
using ZiggyCreatures.Caching.Fusion;
using ELearningAPI.Application.DTOs.Category;
using ELearningAPI.Application.Common.Cache;
using FluentAssertions;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.FusionCacheServices
{
    public class FusionCacheService_GetAsync_UnitTests
    {
        private readonly Mock<ILogger<FusionCacheService>> _loggerMock = new();
        private readonly Mock<IFusionCache> _mockFusionCache = new();
        private readonly FusionCacheService _service;

        public FusionCacheService_GetAsync_UnitTests()
        {
            _service = new FusionCacheService(
                _mockFusionCache.Object,
                _loggerMock.Object
             );
        }

        [Fact]
        public async Task GetAsync_WhenKeyExists_ReturnsData()
        {
            // Arrange
            var categoryId = Guid.NewGuid();
            var cacheKey = CacheKeys.CategoryById(categoryId);
            var category = new CategoryDto
            {
                Id = categoryId,
                Name = "Test Category",
                Slug = "test-category",
                CreatedDate = DateTime.UtcNow,
                CreatedBy = Guid.NewGuid(),
                LastModified = DateTime.UtcNow,
                LastModifiedBy = Guid.NewGuid()
            };

            _mockFusionCache
                .Setup(c => c.GetOrDefaultAsync<CategoryDto>(
                    cacheKey,
                    It.IsAny<CategoryDto>(),
                    It.IsAny<FusionCacheEntryOptions>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(category);

            // Act
            var result = await _service.GetAsync<CategoryDto>(cacheKey);

            // Assert
            result.Should().Be(category);
            _mockFusionCache.Verify(c => c.GetOrDefaultAsync<CategoryDto>(
                cacheKey,
                It.IsAny<CategoryDto>(),
                It.IsAny<FusionCacheEntryOptions>(),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GetAsync_WhenKeyNotExists_ReturnsNull()
        {
            // Arrange
            var categoryId = Guid.NewGuid();
            var cacheKey = CacheKeys.CategoryById(categoryId);

            _mockFusionCache
                .Setup(c => c.GetOrDefaultAsync<CategoryDto>(
                    cacheKey,
                    It.IsAny<CategoryDto>(),
                    It.IsAny<FusionCacheEntryOptions>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(() => null);

            // Act
            var result = await _service.GetAsync<CategoryDto>(cacheKey);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task GetAsync_WhenExceptionOccurs_ThrowsException()
        {
            // Arrange
            var cacheKey = "test-key";
            var expectedException = new InvalidOperationException("Cache error");

            _mockFusionCache
                .Setup(c => c.GetOrDefaultAsync<string>(
                    cacheKey,
                    It.IsAny<string>(),
                    It.IsAny<FusionCacheEntryOptions>(),
                    It.IsAny<CancellationToken>()))
                .ThrowsAsync(expectedException);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.GetAsync<string>(cacheKey));
            exception.Should().Be(expectedException);
        }
    }
}
