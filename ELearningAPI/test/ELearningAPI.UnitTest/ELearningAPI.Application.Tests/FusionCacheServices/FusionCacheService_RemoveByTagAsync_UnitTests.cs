using ELearningAPI.Infrastructure.Services;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using ZiggyCreatures.Caching.Fusion;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.FusionCacheServices
{
    public class FusionCacheService_RemoveByTagAsync_UnitTests
    {
        private readonly Mock<ILogger<FusionCacheService>> _loggerMock = new();
        private readonly Mock<IFusionCache> _mockFusionCache = new();
        private readonly FusionCacheService _service;

        public FusionCacheService_RemoveByTagAsync_UnitTests()
        {
            _service = new FusionCacheService(
                _mockFusionCache.Object,
                _loggerMock.Object
             );
        }

        [Fact]
        public async Task RemoveByTag_WithValidTag_RemovesFromCache()
        {
            // Arrange
            var tag = "test-tag";

            _mockFusionCache
                .Setup(c => c.RemoveByTagAsync(
                    tag,
                    It.IsAny<FusionCacheEntryOptions>(),
                    It.IsAny<CancellationToken>()
                 ))
                .Returns(ValueTask.CompletedTask);

            // Act
            await _service.RemoveByTag(tag);

            // Assert
            _mockFusionCache.Verify(c => c.RemoveByTagAsync(
                tag,
                It.IsAny<FusionCacheEntryOptions>(),
                It.IsAny<CancellationToken>()
             ));
        }

        [Fact]
        public async Task RemoveByTag_WhenExceptionOccurs_ThrowsException()
        {
            // Arrange
            var tag = "test-tag";
            var expectedException = new InvalidOperationException("Cache error");

            _mockFusionCache
                .Setup(c => c.RemoveByTagAsync(
                    tag,
                    It.IsAny<FusionCacheEntryOptions>(),
                    It.IsAny<CancellationToken>()
                 ))
                .ThrowsAsync(expectedException);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.RemoveByTag(tag));
            exception.Should().Be(expectedException);
        }
    }
}
