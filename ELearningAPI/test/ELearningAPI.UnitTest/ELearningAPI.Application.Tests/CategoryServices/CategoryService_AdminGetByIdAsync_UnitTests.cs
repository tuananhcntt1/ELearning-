using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Application.Services;
using ELearningAPI.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using ELearningAPI.Application.DTOs.Category;
using ELearningAPI.Domain.Entities;
using FluentAssertions;
using ELearningAPI.Application.Exceptions;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.CategoryServices
{
    public class CategoryService_AdminGetByIdAsync_UnitTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly Mock<ICacheService> _cacheServiceMock;
        private readonly Mock<ICurrentUserService> _currentUserServiceMock;
        private readonly Mock<ILogger<CategoryService>> _loggerMock;

        private readonly CategoryService _categoryService;

        public CategoryService_AdminGetByIdAsync_UnitTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _mapperMock = new Mock<IMapper>();
            _cacheServiceMock = new Mock<ICacheService>();
            _currentUserServiceMock = new Mock<ICurrentUserService>();
            _loggerMock = new Mock<ILogger<CategoryService>>();

            _categoryService = new CategoryService(
                _unitOfWorkMock.Object,
                _mapperMock.Object,
                _cacheServiceMock.Object,
                _currentUserServiceMock.Object,
                _loggerMock.Object
            );
        }
        [Fact]
        public async Task AdminGetByIdAsync_WhenCategoryExists_ReturnsCategoryAdminDto()
        {
            // Arrange
            var categoryId = Guid.NewGuid();
            var createdBy = Guid.NewGuid();
            var modifiedBy = Guid.NewGuid();

            var category = new Category
            {
                Id = categoryId,
                Name = "Sample",
                CreatedBy = createdBy,
                LastModifiedBy = modifiedBy
            };

            var users = new List<DomainUser>
        {
            new DomainUser { Id = createdBy, FullName = "Creator" },
            new DomainUser { Id = modifiedBy, FullName = "Modifier" }
        };

            var dto = new CategoryAdminDto
            {
                Id = categoryId,
                CreatedByName = "Creator",
                LastModifiedByName = "Modifier"
            };

            _unitOfWorkMock.Setup(x => x.GetRepository<Category, Guid>().GetByIdAsync(categoryId))
                .ReturnsAsync(category);

            _unitOfWorkMock.Setup(x => x.GetRepository<DomainUser, Guid>().GetQueryAsync())
                .ReturnsAsync(users.AsQueryable());

            _mapperMock.Setup(m => m.Map<CategoryAdminDto>(category)).Returns(dto);

            _cacheServiceMock.Setup(x =>
                x.GetOrSetAsync(
                    It.IsAny<string>(),
                    It.IsAny<Func<CancellationToken, Task<CategoryAdminDto>>>(),
                    It.IsAny<IEnumerable<string>>(),
                    It.IsAny<CancellationToken>()
                )).Returns<string, Func<CancellationToken, Task<CategoryAdminDto>>, IEnumerable<string>, CancellationToken>(
                async (key, factory, tags, ct) => await factory(ct));

            // Act
            var result = await _categoryService.AdminGetByIdAsync(categoryId);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().NotBeNull();
            result.Data.Id.Should().Be(categoryId);
            result.Data.CreatedByName.Should().Be("Creator");
            result.Data.LastModifiedByName.Should().Be("Modifier");
        }
        [Fact]
        public async Task AdminGetByIdAsync_WhenCategoryNotFound_ReturnThrowsNotFoundException()
        {
            // Arrange
            var categoryId = Guid.NewGuid();

            _unitOfWorkMock.Setup(x => x.GetRepository<Category, Guid>().GetByIdAsync(categoryId))
                .ReturnsAsync((Category)null!);

            _cacheServiceMock.Setup(x =>
                x.GetOrSetAsync(
                    It.IsAny<string>(),
                    It.IsAny<Func<CancellationToken, Task<CategoryAdminDto>>>(),
                    It.IsAny<IEnumerable<string>>(),
                    It.IsAny<CancellationToken>()
                )).Returns<string, Func<CancellationToken, Task<CategoryAdminDto>>, IEnumerable<string>, CancellationToken>(
                async (key, factory, tags, ct) => await factory(ct));

            // Act
            Func<Task> act = async () => await _categoryService.AdminGetByIdAsync(categoryId);

            // Assert
            await act.Should().ThrowAsync<NotFoundException>()
                .WithMessage("Category not found.");
        }
        [Fact]
        public async Task AdminGetByIdAsync_WhenCachedValueExists_ReturnsFromCache()
        {
            // Arrange
            var categoryId = Guid.NewGuid();
            var cachedDto = new CategoryAdminDto
            {
                Id = categoryId,
                CreatedByName = "Cached User",
                LastModifiedByName = "Cached Mod"
            };

            _cacheServiceMock.Setup(x =>
                x.GetOrSetAsync(
                    It.IsAny<string>(),
                    It.IsAny<Func<CancellationToken, Task<CategoryAdminDto>>>(),
                    It.IsAny<IEnumerable<string>>(),
                    It.IsAny<CancellationToken>()
                )).ReturnsAsync(cachedDto);

            // Act
            var result = await _categoryService.AdminGetByIdAsync(categoryId);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().BeEquivalentTo(cachedDto);
        }
    }

}

