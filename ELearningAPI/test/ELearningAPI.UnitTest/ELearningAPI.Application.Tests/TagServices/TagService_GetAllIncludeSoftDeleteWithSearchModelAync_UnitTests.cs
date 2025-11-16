using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Application.DTOs.Tag;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using ELearningAPI.Domain.Interfaces.Repositories;
using FluentAssertions;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.TagServices
{
    public class TagService_GetAllIncludeSoftDeleteWithSearchModelAync_UnitTests : TagService_Base_UnitTests
    {
        private Mock<IRepository<DomainUser, Guid>> _userRepoMock = new();
        private Mock<IAdminRepository<Tag, Guid>> _adminRepoMock = new();

        public TagService_GetAllIncludeSoftDeleteWithSearchModelAync_UnitTests()
        {
            _userRepoMock = new Mock<IRepository<DomainUser, Guid>>();
            _adminRepoMock = new Mock<IAdminRepository<Tag, Guid>>();

            _unitOfWorkMock.Setup(u => u.GetRepository<DomainUser, Guid>())
                .Returns(_userRepoMock.Object);

            _unitOfWorkMock.Setup(u => u.GetAdminRepository<Tag, Guid>())
                .Returns(_adminRepoMock.Object);
        }

        [Fact]
        public async Task GetAll_NoSearchTerm_ReturnsAllTags()
        {
            // Arrange
            var createdBy = Guid.NewGuid();
            var tag = new Tag
            {
                Id = Guid.NewGuid(),
                Name = "Tag A",
                CreatedBy = createdBy
            };

            _adminRepoMock.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(new List<Tag> { tag }.AsQueryable());

            _userRepoMock.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(new List<DomainUser> { new() { Id = createdBy, FullName = "Alice" } }.AsQueryable());

            _mapperMock.Setup(m => m.Map<TagAdminDto>(tag))
                .Returns(new TagAdminDto { Id = tag.Id, Name = tag.Name });

            var search = new TagSearchDto { CurrentPage = 1, PageSize = 10 };

            // Act
            var result = await _tagService.AdminGetSearchAsync(search);

            // Assert
            result.Data.Items.Should().HaveCount(1);
            result.Data.Items[0].Name.Should().Be("Tag A");
            result.Data.Items[0].CreatedByName.Should().Be("Alice");
        }

        [Fact]
        public async Task GetAll_WithSearchTerm_FiltersCorrectly()
        {
            // Arrange
            var tag = new Tag { Id = Guid.NewGuid(), Name = "Tag B", CreatedBy = Guid.NewGuid() };
            var tagQuery = new List<Tag> { tag }.AsQueryable();

            _adminRepoMock.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(tagQuery);

            _userRepoMock.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(new List<DomainUser>().AsQueryable());

            _mapperMock.Setup(m => m.Map<TagAdminDto>(tag))
                .Returns(new TagAdminDto { Id = tag.Id, Name = tag.Name });

            var search = new TagSearchDto { SearchTerm = "Tag", CurrentPage = 1, PageSize = 10 };

            // Act
            var result = await _tagService.AdminGetSearchAsync(search);

            // Assert
            result.Data.Items.Should().ContainSingle();
            result.Data.Items[0].Name.Should().Contain("Tag");
        }

        [Fact]
        public async Task GetAll_ResolvesBothCreatedAndModifiedBy()
        {
            // Arrange
            var createdBy = Guid.NewGuid();
            var modifiedBy = Guid.NewGuid();
            var tag = new Tag
            {
                Id = Guid.NewGuid(),
                Name = "Tag C",
                CreatedBy = createdBy,
                LastModifiedBy = modifiedBy
            };

            _adminRepoMock.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(new List<Tag> { tag }.AsQueryable());

            _userRepoMock.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(new List<DomainUser>
                {
                    new() { Id = createdBy, FullName = "Alice" },
                    new() { Id = modifiedBy, FullName = "Bob" }
                }.AsQueryable());

            _mapperMock.Setup(m => m.Map<TagAdminDto>(tag))
                .Returns(new TagAdminDto { Id = tag.Id, Name = tag.Name });

            var search = new TagSearchDto { CurrentPage = 1, PageSize = 10 };

            // Act
            var result = await _tagService.AdminGetSearchAsync(search);

            // Assert
            result.Data.Items.Should().ContainSingle();
            result.Data.Items[0].CreatedByName.Should().Be("Alice");
            result.Data.Items[0].LastModifiedByName.Should().Be("Bob");
        }

        [Fact]
        public async Task GetAll_UserNotFound_ReturnsEmptyNames()
        {
            // Arrange
            var tag = new Tag
            {
                Id = Guid.NewGuid(),
                Name = "Tag D",
                CreatedBy = Guid.NewGuid(),
                LastModifiedBy = Guid.NewGuid()
            };

            _adminRepoMock.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(new List<Tag> { tag }.AsQueryable());

            _userRepoMock.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(new List<DomainUser>().AsQueryable());

            _mapperMock.Setup(m => m.Map<TagAdminDto>(tag))
                .Returns(new TagAdminDto { Id = tag.Id, Name = tag.Name });

            var search = new TagSearchDto { CurrentPage = 1, PageSize = 10 };

            // Act
            var result = await _tagService.AdminGetSearchAsync(search);

            // Assert
            var dto = result.Data.Items[0];
            dto.CreatedByName.Should().BeEmpty();
            dto.LastModifiedByName.Should().BeNull();
        }

        [Fact]
        public async Task GetAll_WithIsDeleted_ReturnsSoftDeletedCorrectly()
        {
            // Arrange
            var deletedAt = DateTime.UtcNow;
            var tag = new Tag
            {
                Id = Guid.NewGuid(),
                Name = "Deleted Tag",
                CreatedBy = Guid.NewGuid(),
                IsDeleted = true,
                DeletedAt = deletedAt
            };

            _adminRepoMock.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(new List<Tag> { tag }.AsQueryable());

            _userRepoMock.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(new List<DomainUser> { new() { Id = tag.CreatedBy, FullName = "X" } }.AsQueryable());

            _mapperMock.Setup(m => m.Map<TagAdminDto>(tag))
                .Returns(new TagAdminDto
                {
                    Id = tag.Id,
                    Name = tag.Name,
                    IsDeleted = tag.IsDeleted,
                    DeletedAt = tag.DeletedAt
                });

            var search = new TagSearchDto { CurrentPage = 1, PageSize = 10 };

            // Act
            var result = await _tagService.AdminGetSearchAsync(search);

            // Assert
            result.Data.Items.Should().HaveCount(1);
            var dto = result.Data.Items.First();
            dto.IsDeleted.Should().BeTrue();
            dto.DeletedAt.Should().BeCloseTo(deletedAt, TimeSpan.FromSeconds(1));
        }

        [Fact]
        public async Task GetAll_ReturnsTagAdminDto_WithIsDeletedSet()
        {
            // Arrange
            var deletedAt = new DateTime(2024, 12, 1);
            var tagId = Guid.NewGuid();
            var tag = new Tag
            {
                Id = tagId,
                Name = "Deleted Tag",
                CreatedBy = Guid.NewGuid(),
                IsDeleted = true,
                DeletedAt = deletedAt
            };

            var tagAdminDto = new TagAdminDto
            {
                Id = tag.Id,
                Name = tag.Name,
                Slug = "deleted-tag",
                CreatedBy = tag.CreatedBy,
                IsDeleted = tag.IsDeleted,
                DeletedAt = tag.DeletedAt,
                CreatedByName = "Alice",
                LastModifiedByName = null
            };

            var tagQuery = new List<Tag> { tag }.AsQueryable();
            var userQuery = new List<DomainUser>
                {
                    new DomainUser { Id = tag.CreatedBy, FullName = "Alice" }
                }.AsQueryable();

            var tagRepoMock = new Mock<IAdminRepository<Tag, Guid>>();
            tagRepoMock.Setup(r => r.GetQueryAsync()).ReturnsAsync(tagQuery);

            _unitOfWorkMock.Setup(u => u.GetAdminRepository<Tag, Guid>())
                .Returns(tagRepoMock.Object);

            _unitOfWorkMock.Setup(u => u.GetRepository<DomainUser, Guid>().GetQueryAsync())
                .ReturnsAsync(userQuery);

            _mapperMock.Setup(m => m.Map<TagAdminDto>(It.IsAny<Tag>()))
                .Returns(tagAdminDto);

            var search = new TagSearchDto { CurrentPage = 1, PageSize = 10 };

            // Act
            var result = await _tagService.AdminGetSearchAsync(search);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().NotBeNull();
            result.Data.Items.Count.Should().Be(1);

            var returned = result.Data.Items[0];
            returned.Id.Should().Be(tagId);
            returned.IsDeleted.Should().BeTrue();
            returned.DeletedAt.Should().Be(deletedAt);
            returned.CreatedByName.Should().Be("Alice");
        }
    }
}
