using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Application.Common.Cache;
using ELearningAPI.Application.DTOs.Tag;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Domain.Entities;
using FluentAssertions;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.TagServices
{
    public class TagService_GetBySlugAsync_UnitTests : TagService_Base_UnitTests
    {
        [Fact]
        public async Task GetBySlugAsync_CacheHit_ReturnsCachedTag()
        {
            // Arrange
            var slug = "cached-tag";
            var cachedDto = new TagDto { Id = Guid.NewGuid(), Slug = slug };

            _mockCacheService
                .Setup(cs => cs.GetOrSetAsync(
                    CacheKeys.TagBySlug(slug),
                    It.IsAny<Func<CancellationToken, Task<TagDto>>>(),
                    It.IsAny<IEnumerable<string>>(),
                    It.IsAny<CancellationToken>()
                ))
                .ReturnsAsync(cachedDto);

            // Act
            var result = await _tagService.GetBySlugAsync(slug);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().BeEquivalentTo(cachedDto);
            _tagRepositoryMock.Verify(r => r.GetOneAsync(It.IsAny<Expression<Func<Tag, bool>>>()), Times.Never);
            _mapperMock.Verify(m => m.Map<TagDto>(It.IsAny<Tag>()), Times.Never);
        }

        [Fact]
        public async Task GetBySlugAsync_CacheMiss_TagFound_ReturnsMappedTag()
        {
            // Arrange
            var slug = "new-tag";
            var tag = new Tag { Id = Guid.NewGuid(), Slug = slug };
            var tagDto = new TagDto { Id = tag.Id, Slug = slug };

            _tagRepositoryMock
                .Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<Tag, bool>>>()))
                .ReturnsAsync(tag);

            _mapperMock
                .Setup(m => m.Map<TagDto>(tag))
                .Returns(tagDto);

            _mockCacheService
                .Setup(cs => cs.GetOrSetAsync(
                    CacheKeys.TagBySlug(slug),
                    It.IsAny<Func<CancellationToken, Task<TagDto>>>(),
                    It.IsAny<IEnumerable<string>>(),
                    It.IsAny<CancellationToken>()
                ))
                .Returns<string, Func<CancellationToken, Task<TagDto>>, IEnumerable<string>, CancellationToken>(
                    (key, factory, tags, ct) => factory(ct)
                );

            // Act
            var result = await _tagService.GetBySlugAsync(slug);

            // Assert
            result.Data.Should().BeEquivalentTo(tagDto);
            _tagRepositoryMock.Verify(r => r.GetOneAsync(It.IsAny<Expression<Func<Tag, bool>>>()), Times.Once);
            _mapperMock.Verify(m => m.Map<TagDto>(tag), Times.Once);
        }

        [Fact]
        public async Task GetBySlugAsync_CacheMiss_TagNotFound_ThrowsNotFoundException()
        {
            // Arrange
            var slug = "missing-tag";

            _tagRepositoryMock
                .Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<Tag, bool>>>()))
                .ReturnsAsync((Tag)null);

            _mockCacheService
                .Setup(cs => cs.GetOrSetAsync(
                    CacheKeys.TagBySlug(slug),
                    It.IsAny<Func<CancellationToken, Task<TagDto>>>(),
                    It.IsAny<IEnumerable<string>>(),
                    It.IsAny<CancellationToken>()
                ))
                .Returns<string, Func<CancellationToken, Task<TagDto>>, IEnumerable<string>, CancellationToken>(
                    (key, factory, tags, ct) => factory(ct)
                );

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(() => _tagService.GetBySlugAsync(slug));
            _tagRepositoryMock.Verify(r => r.GetOneAsync(It.IsAny<Expression<Func<Tag, bool>>>()), Times.Once);
            _mapperMock.Verify(m => m.Map<TagDto>(It.IsAny<Tag>()), Times.Never);
        }

    }
}
