using AutoMapper;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Application.Services;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Moq;
using ELearningAPI.Application.DTOs.Tag;
using ELearningAPI.Application.Exceptions;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.TagServices
{
    public class TagService_UpdateAsync_UnitTests : TagService_Base_UnitTests
    {

        public TagService_UpdateAsync_UnitTests()
        {
        }
        [Fact]
        public async Task UpdateAsync_ValidUpdate_ReturnSuccess()
        {
            var id = Guid.NewGuid();
            var tag = new Tag { Id = id, Name = "Old" };
            var dto = new UpdateTagDto { Id = id, Name = "New" };

            _tagRepositoryMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(tag);
            _mapperMock.Setup(m => m.Map(dto, tag));
            _tagRepositoryMock.Setup(r => r.UpdateAsync(tag)).Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).Returns(Task.FromResult<int>(1));

            var result = await _tagService.UpdateAsync(id, dto);

            Assert.True(result.IsSuccess);
            Assert.Equal("Tag updated successfully.", result.Message);
        }

        [Fact]
        public async Task UpdateAsync_TagNotFound_ThrowsNotFoundException()
        {
            var id = Guid.NewGuid();
            var dto = new UpdateTagDto { Id = id, Name = "Test" };

            _tagRepositoryMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync((Tag)null);

            var exception = await Assert.ThrowsAsync<NotFoundException>(() => _tagService.UpdateAsync(id, dto));
            Assert.Equal("Tag not found.", exception.Message);
        }
    }
}
