using System.Linq.Expressions;
using AutoMapper;
using ELearningAPI.Application.DTOs.Category;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Services;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.CategoryServices
{
    public class CategoryService_GetBySlugAsync_UnitTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
        private readonly Mock<IMapper> _mapperMock = new();
        private readonly Mock<ICacheService> _cacheServiceMock = new();
        private readonly Mock<ICurrentUserService> _currentUserServiceMock = new();
        private readonly Mock<ILogger<CategoryService>> _loggerMock = new();

        private readonly CategoryService _service;

        public CategoryService_GetBySlugAsync_UnitTests()
        {
            _service = new CategoryService(
                _unitOfWorkMock.Object,
                _mapperMock.Object,
                _cacheServiceMock.Object,
                _currentUserServiceMock.Object,
                _loggerMock.Object
            );
        }

        [Fact]
        public async Task GetBySlugAsync_CategoryExists_ReturnsCategoryDto()
        {
            // Arrange
            var slug = "backend-development";
            var category = new Category { Id = Guid.NewGuid(), Slug = slug };
            var categoryDto = new CategoryDto { Id = category.Id, Slug = slug };

            var repoMock = new Mock<IRepository<Category, Guid>>();
            repoMock.Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<Category, bool>>>()))
                    .ReturnsAsync(category);

            _unitOfWorkMock.Setup(u => u.GetRepository<Category, Guid>())
                           .Returns(repoMock.Object);

            _mapperMock.Setup(m => m.Map<CategoryDto>(category))
                       .Returns(categoryDto);

            _cacheServiceMock
             .Setup(c => c.GetOrSetAsync<CategoryDto>(
                 It.IsAny<string>(),
                 It.IsAny<Func<CancellationToken, Task<CategoryDto>>>(),
                 It.IsAny<IEnumerable<string>>(),
                 It.IsAny<CancellationToken>()))
             .Returns<string, Func<CancellationToken, Task<CategoryDto>>, IEnumerable<string>, CancellationToken>(
                 async (key, factory, tags, ct) => await factory(ct));

            // Act
            var result = await _service.GetBySlugAsync(slug);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Equal(slug, result.Data!.Slug);
        }

        [Fact]
        public async Task GetBySlugAsync_CategoryNotFound_ThrowsNotFoundException()
        {
            // Arrange
            var slug = "not-found";

            var repoMock = new Mock<IRepository<Category, Guid>>();
            repoMock.Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<Category, bool>>>()))
                    .ReturnsAsync((Category)null!);

            _unitOfWorkMock.Setup(u => u.GetRepository<Category, Guid>())
                           .Returns(repoMock.Object);
            _cacheServiceMock
                .Setup(c => c.GetOrSetAsync<CategoryDto>(
                    It.IsAny<string>(),
                    It.IsAny<Func<CancellationToken, Task<CategoryDto>>>(),
                    It.IsAny<IEnumerable<string>>(),
                    It.IsAny<CancellationToken>()))
                .Returns<string, Func<CancellationToken, Task<CategoryDto>>, IEnumerable<string>, CancellationToken>(
                    async (key, factory, tags, ct) => await factory(ct));

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(() => _service.GetBySlugAsync(slug));
        }

        [Fact]
        public async Task GetBySlugAsync_ReturnsFromCache_WhenAvailable()
        {
            // Arrange
            var slug = "cached-category";
            var cachedDto = new CategoryDto { Id = Guid.NewGuid(), Slug = slug };
            _cacheServiceMock
                .Setup(c => c.GetOrSetAsync<CategoryDto>(
                    It.IsAny<string>(),
                    It.IsAny<Func<CancellationToken, Task<CategoryDto>>>(),
                    It.IsAny<IEnumerable<string>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(cachedDto);

            // Act
            var result = await _service.GetBySlugAsync(slug);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Equal(slug, result.Data!.Slug);

            // Ensure DB call was skipped
            _unitOfWorkMock.Verify(u => u.GetRepository<Category, Guid>(), Times.Never);
        }
    }
}
