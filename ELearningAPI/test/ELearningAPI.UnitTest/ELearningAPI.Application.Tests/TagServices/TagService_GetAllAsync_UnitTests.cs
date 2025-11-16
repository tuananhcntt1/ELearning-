using AutoMapper;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Application.Services;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Moq;
using ELearningAPI.Application.DTOs.Tag;
using ELearningAPI.Application.Common.Cache;
using ELearningAPI.Application.DTOs.Category;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.TagServices
{
    public class TagService_GetAllAsync_UnitTests : TagService_Base_UnitTests
    {

        public TagService_GetAllAsync_UnitTests()
        {
        }
        [Fact]
        public async Task GetAllAsync_ReturnsAllTags()
        {
            var tags = new List<Tag> { new Tag { Id = Guid.NewGuid(), Name = "Test" } };
            var tagDtos = new List<TagDto> { new TagDto { Name = "Test" } };

            _mockCacheService
                .Setup(c => c.GetOrSetAsync(
                    CacheKeys.AllTags,
                    It.IsAny<Func<CancellationToken, Task<IEnumerable<TagDto>>>>(),
                    It.Is<IEnumerable<string>>(tags => tags.SequenceEqual(new[] { CacheTags.Tag })),
                    default))
                .Returns((string key, Func<CancellationToken, Task<IEnumerable<TagDto>>> factory, IEnumerable<string> tags, CancellationToken token) =>
                {
                    return factory(token);
                });

            _tagRepositoryMock.Setup(r => r.GetQueryAsync()).ReturnsAsync(tags.AsQueryable());
            _mapperMock.Setup(m => m.Map<IEnumerable<TagDto>>(tags)).Returns(tagDtos);

            var result = await _tagService.GetAllAsync();

            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Single(result.Data);
            Assert.Equal("Test", result.Data.First().Name);
        }
    }
}
