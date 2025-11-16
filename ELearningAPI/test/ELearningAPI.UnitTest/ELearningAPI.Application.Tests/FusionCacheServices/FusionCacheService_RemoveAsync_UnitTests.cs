using ELearningAPI.Infrastructure.Services;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Newtonsoft.Json.Linq;
using ZiggyCreatures.Caching.Fusion;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.FusionCacheServices
{
    public class FusionCacheService_RemoveAsync_UnitTests
    {
        private readonly Mock<ILogger<FusionCacheService>> _loggerMock = new();
        private readonly Mock<IFusionCache> _mockFusionCache = new();
        private readonly FusionCacheService _service;

        public FusionCacheService_RemoveAsync_UnitTests()
        {
            _service = new FusionCacheService(
                _mockFusionCache.Object,
                _loggerMock.Object
             );
        }

        [Fact]
        public async Task RemoveAsync_WithValidKey_RemovesFromCache()
        {
            // Arrange
            var cacheKey = "test-key";

            _mockFusionCache
                .Setup(c => c.RemoveAsync(
                    cacheKey,
                    It.IsAny<FusionCacheEntryOptions>(),
                    It.IsAny<CancellationToken>()))
                .Returns(ValueTask.CompletedTask);

            // Act
            await _service.RemoveAsync(cacheKey);

            // Assert
            _mockFusionCache.Verify(c => c.RemoveAsync(
                cacheKey,
                It.IsAny<FusionCacheEntryOptions>(),
                It.IsAny<CancellationToken>()
             ));
        }

        [Fact]
        public async Task RemoveAsync_WhenExceptionOccurs_ThrowsException()
        {
            // Arrange
            var cacheKey = "test-key";
            var expectedException = new InvalidOperationException("Cache error");

            _mockFusionCache
                .Setup(c => c.RemoveAsync(
                    cacheKey,
                    It.IsAny<FusionCacheEntryOptions>(),
                    It.IsAny<CancellationToken>()
                 ))
                .ThrowsAsync(expectedException);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.RemoveAsync(cacheKey));
            exception.Should().Be(expectedException);
        }
    }
}
