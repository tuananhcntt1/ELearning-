using AutoMapper;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Application.Services;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Moq;
using ELearningAPI.Application.DTOs.Tag;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Common.Cache;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.TagServices
{
    public class TagService_GetByIdAsync_UnitTests : TagService_Base_UnitTests
    {

        public TagService_GetByIdAsync_UnitTests()
        {
        }
        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsTag()
        {
            var tagId = Guid.NewGuid();
            var tag = new Tag { Id = tagId, Name = "C#" };
            var tagDto = new TagDto { Name = "C#" };

            _mockCacheService
                .Setup(c => c.GetOrSetAsync(
                    CacheKeys.TagById(tagId),
                    It.IsAny<Func<CancellationToken, Task<TagDto>>>(),
                    It.Is<IEnumerable<string>>(tags => tags.SequenceEqual(new[] { CacheTags.Tag })),
                    default))
                .Returns((string key, Func<CancellationToken, Task<TagDto>> factory, IEnumerable<string> tags, CancellationToken token) =>
                {
                    return factory(token);
                });

            _tagRepositoryMock.Setup(r => r.GetByIdAsync(tagId)).ReturnsAsync(tag);
            _mapperMock.Setup(m => m.Map<TagDto>(tag)).Returns(tagDto);

            var result = await _tagService.GetByIdAsync(tagId);

            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Equal("C#", result.Data.Name);
        }

        [Fact]
        public async Task GetByIdAsync_NotFound_ThrowsNotFoundException()
        {
            var tagId = Guid.NewGuid();
            _mockCacheService
                .Setup(c => c.GetOrSetAsync<TagDto>(
                    CacheKeys.TagById(tagId),
                    It.IsAny<Func<CancellationToken, Task<TagDto>>>(),
                    It.Is<IEnumerable<string>>(tags => tags.SequenceEqual(new[] { CacheTags.Tag })),
                    default))
                .Returns((string key, Func<CancellationToken, Task<TagDto>> factory, IEnumerable<string> tags, CancellationToken token) =>
                {
                    return factory(token);
                });

            _tagRepositoryMock.Setup(r => r.GetByIdAsync(tagId)).ReturnsAsync((Tag)null);

            var exception = await Assert.ThrowsAsync<NotFoundException>(() => _tagService.GetByIdAsync(tagId));
            Assert.Equal("Tag not found.", exception.Message);
        }

    }
}
