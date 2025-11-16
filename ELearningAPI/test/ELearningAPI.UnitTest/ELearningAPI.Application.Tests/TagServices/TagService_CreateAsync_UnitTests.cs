using AutoMapper;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Application.Services;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Moq;
using ELearningAPI.Application.DTOs.Tag;
using System.Net;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.TagServices
{
    public class TagService_CreateAsync_UnitTests : TagService_Base_UnitTests
    {

        public TagService_CreateAsync_UnitTests()
        {

        }
        [Fact]
        public async Task CreateAsync_ValidDto_ReturnsCreatedId()
        {
            var dto = new CreateTagDto { Name = "C#" };
            var tag = new Tag { Id = Guid.NewGuid(), Name = "C#", Slug = "c" };

            _mapperMock.Setup(m => m.Map<Tag>(dto)).Returns(tag);
            _tagRepositoryMock.Setup(r => r.AddAsync(tag)).Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).Returns(Task.FromResult<int>(1));

            var result = await _tagService.CreateAsync(dto);

            Assert.True(result.IsSuccess);
            Assert.Equal(tag.Id, result.Data);
            Assert.Equal(HttpStatusCode.Created, result.StatusCode);
        }
    }
}
