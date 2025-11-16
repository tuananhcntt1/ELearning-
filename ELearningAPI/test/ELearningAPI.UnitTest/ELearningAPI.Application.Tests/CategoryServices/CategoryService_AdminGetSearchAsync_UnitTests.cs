using AutoMapper;
using ELearningAPI.Application.DTOs.Category;
using ELearningAPI.Application.Services;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using ELearningAPI.Domain.Interfaces.Repositories;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.CategoryServices
{
    public class CategoryService_AdminGetSearchAsync_UnitTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
        private readonly Mock<IMapper> _mapperMock = new();
        private readonly Mock<ICurrentUserService> _currentUserServiceMock = new();
        private readonly Mock<ILogger<CategoryService>> _loggerMock = new();
        private readonly Mock<ICacheService> _cacheServiceMock = new();
        private readonly Mock<IRepository<DomainUser, Guid>> _userRepoMock = new();
        private readonly Mock<IAdminRepository<Category, Guid>> _adminRepoMock = new();

        private readonly CategoryService _service;

        public CategoryService_AdminGetSearchAsync_UnitTests()
        {
            _unitOfWorkMock.Setup(u => u.GetRepository<DomainUser, Guid>())
                .Returns(_userRepoMock.Object);
            _unitOfWorkMock.Setup(u => u.GetAdminRepository<Category, Guid>())
                .Returns(_adminRepoMock.Object);

            _service = new CategoryService(
                _unitOfWorkMock.Object,
                _mapperMock.Object,
                _cacheServiceMock.Object,
                _currentUserServiceMock.Object,
                _loggerMock.Object
            );
        }

        private List<Category> GetMockCategories()
        {
            var user1 = Guid.NewGuid();
            var user2 = Guid.NewGuid();
            var user3 = Guid.NewGuid();

            return new List<Category>
                {
                    new Category
                    {
                        Id = Guid.NewGuid(),
                        Name = "Mathematics",
                        Slug = "mathematics",
                        CreatedBy = user1,
                        LastModifiedBy = user2
                    },
                    new Category
                    {
                        Id = Guid.NewGuid(),
                        Name = "Physics",
                        Slug = "physics",
                        CreatedBy = user2,
                        LastModifiedBy = user3
                    },
                    new Category
                    {
                        Id = Guid.NewGuid(),
                        Name = "Math for Kids",
                        Slug = "math-for-kids",
                        CreatedBy = user3,
                        LastModifiedBy = Guid.Empty
                    }
                };
        }

        private List<DomainUser> GetMockUsers(List<Category> categories)
        {
            var userIds = categories.Select(c => c.CreatedBy)
                .Union(categories.Where(c => c.LastModifiedBy != Guid.Empty).Select(c => c.LastModifiedBy))
                .Distinct()
                .ToList();

            return userIds.Select((id, idx) => new DomainUser { Id = id, FullName = $"User{idx + 1}" }).ToList();
        }

        [Fact]
        public async Task AdminGetSearchAsync_MultipleRecordsExist_ReturnsAllCategories()
        {
            // Arrange
            var categories = GetMockCategories();
            var users = GetMockUsers(categories);

            _adminRepoMock.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(categories.AsQueryable());

            _userRepoMock.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(users.AsQueryable());

            foreach (var category in categories)
            {
                _mapperMock.Setup(m => m.Map<CategoryAdminDto>(category))
                    .Returns(new CategoryAdminDto
                    {
                        Id = category.Id,
                        Name = category.Name,
                        CreatedBy = category.CreatedBy,
                        LastModifiedBy = category.LastModifiedBy
                    });
            }

            var search = new CategorySearchDto { CurrentPage = 1, PageSize = 10 };

            // Act
            var result = await _service.AdminGetSearchAsync(search);

            // Assert
            result.Data!.Items.Should().HaveCount(3);
            result.Data.Items.Select(x => x.Name).Should().Contain("Mathematics");
            result.Data.Items.Select(x => x.Name).Should().Contain("Physics");
            result.Data.Items.Select(x => x.Name).Should().Contain("Math for Kids");
        }

        [Fact]
        public async Task AdminGetSearchAsync_WithSearchTerm_FiltersCorrectly()
        {
            // Arrange
            var categories = GetMockCategories();
            var users = GetMockUsers(categories);

            _adminRepoMock.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(categories.AsQueryable());

            _userRepoMock.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(users.AsQueryable());

            foreach (var category in categories)
            {
                _mapperMock.Setup(m => m.Map<CategoryAdminDto>(category))
                    .Returns(new CategoryAdminDto
                    {
                        Id = category.Id,
                        Name = category.Name,
                        CreatedBy = category.CreatedBy,
                        LastModifiedBy = category.LastModifiedBy
                    });
            }

            var search = new CategorySearchDto { SearchTerm = "Math", CurrentPage = 1, PageSize = 10 };

            // Act
            var result = await _service.AdminGetSearchAsync(search);

            // Assert
            result.Data!.Items.Should().HaveCount(2);
            result.Data.Items.Should().OnlyContain(x => x.Name.Contains("Math"));
            result.Data.Items.Select(x => x.Name).Should().BeEquivalentTo(new[] { "Mathematics", "Math for Kids" });
        }

        [Fact]
        public async Task AdminGetSearchAsync_PaginationSecondPage_ReturnsRemainingCategories()
        {
            // Arrange
            var categories = GetMockCategories();
            var users = GetMockUsers(categories);

            _adminRepoMock.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(categories.AsQueryable());

            _userRepoMock.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(users.AsQueryable());

            foreach (var category in categories)
            {
                _mapperMock.Setup(m => m.Map<CategoryAdminDto>(category))
                    .Returns(new CategoryAdminDto
                    {
                        Id = category.Id,
                        Name = category.Name,
                        CreatedBy = category.CreatedBy,
                        LastModifiedBy = category.LastModifiedBy
                    });
            }

            var search = new CategorySearchDto { CurrentPage = 2, PageSize = 2 };

            // Act
            var result = await _service.AdminGetSearchAsync(search);

            // Assert
            result.Data!.Items.Count.Should().Be(1); // Only 3 categories, so page 2 has 1 left
        }

        [Fact]
        public async Task AdminGetSearchAsync_UserNotFound_ReturnsEmptyNames()
        {
            // Arrange
            var categories = GetMockCategories();

            _adminRepoMock.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(categories.AsQueryable());

            _userRepoMock.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(new List<DomainUser>().AsQueryable());

            foreach (var category in categories)
            {
                _mapperMock.Setup(m => m.Map<CategoryAdminDto>(category))
                    .Returns(new CategoryAdminDto
                    {
                        Id = category.Id,
                        Name = category.Name,
                        CreatedBy = category.CreatedBy,
                        LastModifiedBy = category.LastModifiedBy
                    });
            }

            var search = new CategorySearchDto { CurrentPage = 1, PageSize = 10 };

            // Act
            var result = await _service.AdminGetSearchAsync(search);

            // Assert
            foreach (var dto in result.Data!.Items)
            {
                dto.CreatedByName.Should().BeEmpty();
                dto.LastModifiedByName.Should().BeNullOrEmpty();
            }
        }

        [Fact]
        public async Task AdminGetSearchAsync_WithIsDeleted_ReturnsSoftDeletedCorrectly()
        {
            // Arrange
            var deletedAt = DateTime.UtcNow;
            var userId = Guid.NewGuid();
            var category = new Category
            {
                Id = Guid.NewGuid(),
                Name = "Deleted Category",
                Slug = "deleted-category",
                CreatedBy = userId,
                IsDeleted = true,
                DeletedAt = deletedAt
            };

            _adminRepoMock.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(new List<Category> { category }.AsQueryable());

            _userRepoMock.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(new List<DomainUser> { new() { Id = userId, FullName = "Alice" } }.AsQueryable());

            _mapperMock.Setup(m => m.Map<CategoryAdminDto>(category))
                .Returns(new CategoryAdminDto
                {
                    Id = category.Id,
                    Name = category.Name,
                    IsDeleted = category.IsDeleted,
                    DeletedAt = category.DeletedAt,
                    CreatedBy = category.CreatedBy
                });

            var search = new CategorySearchDto { CurrentPage = 1, PageSize = 10 };

            // Act
            var result = await _service.AdminGetSearchAsync(search);

            // Assert
            result.Data!.Items.Should().HaveCount(1);
            var dto = result.Data.Items.First();
            dto.IsDeleted.Should().BeTrue();
            dto.DeletedAt.Should().BeCloseTo(deletedAt, TimeSpan.FromSeconds(1));
            dto.CreatedByName.Should().Be("Alice");
        }

        [Fact]
        public async Task AdminGetSearchAsync_NoCategoriesExist_ReturnsEmptyList()
        {
            // Arrange
            _adminRepoMock.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(new List<Category>().AsQueryable());

            _userRepoMock.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(new List<DomainUser>().AsQueryable());

            var search = new CategorySearchDto { CurrentPage = 1, PageSize = 10 };

            // Act
            var result = await _service.AdminGetSearchAsync(search);

            // Assert
            result.Data!.Items.Should().BeEmpty();
        }

        [Fact]
        public async Task AdminGetSearchAsync_OrderByNameAscending_ReturnsCategoriesInAscendingOrder()
        {
            // Arrange
            var categories = GetMockCategories();
            var users = GetMockUsers(categories);

            _adminRepoMock.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(categories.AsQueryable());

            _userRepoMock.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(users.AsQueryable());

            foreach (var category in categories)
            {
                _mapperMock.Setup(m => m.Map<CategoryAdminDto>(category))
                    .Returns(new CategoryAdminDto
                    {
                        Id = category.Id,
                        Name = category.Name,
                        CreatedBy = category.CreatedBy,
                        LastModifiedBy = category.LastModifiedBy
                    });
            }

            var search = new CategorySearchDto
            {
                OrderBy = "Name",
                IsDescending = false,
                CurrentPage = 1,
                PageSize = 10
            };

            // Act
            var result = await _service.AdminGetSearchAsync(search);

            // Assert
            var ordered = result.Data!.Items.Select(x => x.Name).ToList();
            ordered.Should().BeInAscendingOrder();
        }

        [Fact]
        public async Task AdminGetSearchAsync_OrderByNameDescending_ReturnsCategoriesInDescendingOrder()
        {
            // Arrange
            var categories = GetMockCategories();
            var users = GetMockUsers(categories);

            _adminRepoMock.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(categories.AsQueryable());

            _userRepoMock.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(users.AsQueryable());

            foreach (var category in categories)
            {
                _mapperMock.Setup(m => m.Map<CategoryAdminDto>(category))
                    .Returns(new CategoryAdminDto
                    {
                        Id = category.Id,
                        Name = category.Name,
                        CreatedBy = category.CreatedBy,
                        LastModifiedBy = category.LastModifiedBy
                    });
            }

            var search = new CategorySearchDto
            {
                OrderBy = "Name",
                IsDescending = true,
                CurrentPage = 1,
                PageSize = 10
            };

            // Act
            var result = await _service.AdminGetSearchAsync(search);

            // Assert
            var ordered = result.Data!.Items.Select(x => x.Name).ToList();
            ordered.Should().BeInDescendingOrder();
        }

    }
}
