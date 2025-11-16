using ELearningAPI.Infrastructure.Services;
using ELearningAPI.UnitTest.Helpers;
using Microsoft.Extensions.Logging;
using Moq;
using ZiggyCreatures.Caching.Fusion;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.FusionCacheServices
{
    public class FusionCacheService_UnitTests
    {
        private readonly Mock<IFusionCache> _cacheMock = new();
        private readonly Mock<ILogger<FusionCacheService>> _loggerMock = new();
        private readonly FusionCacheService _service;

        public FusionCacheService_UnitTests()
        {
            _service = new FusionCacheService(_cacheMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task SetAsync_Should_Call_SetAsync_On_Cache_With_Correct_Parameters()
        {
            // Arrange
            var key = "test-key";
            var value = "test-value";
            var tags = new[] { "tag1", "tag2" };
            var token = CancellationToken.None;

            // Act
            await _service.SetAsync(key, value, tags, token);

            // Assert
            _cacheMock.Verify(c => c.SetAsync(
                key,
                value,
                It.IsAny<FusionCacheEntryOptions?>(),
                tags,
                token
            ), Times.Once);

            _loggerMock.VerifyLog(LogLevel.Debug, Times.Exactly(2));
        }

        [Fact]
        public async Task SetAsync_Should_Log_And_Rethrow_On_Exception()
        {
            // Arrange
            var key = "fail-key";
            var value = "fail-value";
            var exception = new InvalidOperationException("Failure!");
            _cacheMock
                .Setup(c => c.SetAsync(
                    It.IsAny<string>(),
                    It.IsAny<object?>(),
                    It.IsAny<FusionCacheEntryOptions?>(),
                    It.IsAny<IEnumerable<string>?>(),
                    It.IsAny<CancellationToken>()
                ))
                .ThrowsAsync(exception);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.SetAsync(key, value)
            );

            Assert.Equal("Failure!", ex.Message);

            _loggerMock.VerifyLog(LogLevel.Error, Times.Once());
        }
    }
}
