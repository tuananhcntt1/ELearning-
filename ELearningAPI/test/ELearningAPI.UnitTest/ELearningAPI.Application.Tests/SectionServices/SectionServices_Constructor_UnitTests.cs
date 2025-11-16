using AutoMapper;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Application.Services;
using ELearningAPI.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.SectionServices
{
    public class SectionServices_Constructor_UnitTests
    {
        private readonly Mock<ILogger<SectionService>> _loggerMock = new();
        private readonly Mock<IUnitOfWork> _uowMock = new();
        private readonly Mock<IMapper> _mapperMock = new();
        private readonly Mock<ILinkedListService> _linkedListServiceMock = new();
        private readonly Mock<ICacheService> _cacheServiceMock = new();

        [Fact]
        public void Constructor_WithValidDependencies_DoesNotThrow()
        {
            // Act
            var service = new SectionService(
                _loggerMock.Object,
                _uowMock.Object,
                _mapperMock.Object,
                _linkedListServiceMock.Object,
                _cacheServiceMock.Object
            );

            // Assert
            Assert.NotNull(service);
        }

        [Fact]
        public void Constructor_NullLogger_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new SectionService(
                    null!,
                    _uowMock.Object,
                    _mapperMock.Object,
                    _linkedListServiceMock.Object,
                    _cacheServiceMock.Object
                )
            );
        }

        [Fact]
        public void Constructor_NullUnitOfWork_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new SectionService(
                    _loggerMock.Object,
                    null!,
                    _mapperMock.Object,
                    _linkedListServiceMock.Object,
                    _cacheServiceMock.Object
                )
            );
        }

        [Fact]
        public void Constructor_NullMapper_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new SectionService(
                    _loggerMock.Object,
                    _uowMock.Object,
                    null!,
                    _linkedListServiceMock.Object,
                    _cacheServiceMock.Object
                )
            );
        }

        [Fact]
        public void Constructor_NullLinkedListService_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new SectionService(
                    _loggerMock.Object,
                    _uowMock.Object,
                    _mapperMock.Object,
                    null!,
                    _cacheServiceMock.Object
                )
            );
        }

        [Fact]
        public void Constructor_NullCacheService_DoesNotThrow() // Optional: only if it's nullable
        {
            var service = new SectionService(
                _loggerMock.Object,
                _uowMock.Object,
                _mapperMock.Object,
                _linkedListServiceMock.Object,
                null!
            );

            Assert.NotNull(service);
        }
    }
}
