using AutoMapper;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Application.Services;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Moq;
using ELearningAPI.Application.Exceptions;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.TagServices
{
    public class TagService_DeleteAsync_UnitTests : TagService_Base_UnitTests
    {

        public TagService_DeleteAsync_UnitTests()
        {
        }
        [Fact]
        public async Task DeleteAsync_ValidId_ReturnSuccess()
        {
            var id = Guid.NewGuid();
            var tag = new Tag { Id = id };

            _tagRepositoryMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(tag);
            _tagRepositoryMock.Setup(r => r.DeleteAsync(tag)).Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).Returns(Task.FromResult<int>(1));

            var result = await _tagService.DeleteAsync(id);

            Assert.True(result.IsSuccess);
            Assert.Equal("Tag deleted successfully.", result.Message);
        }

        [Fact]
        public async Task DeleteAsync_TagNotFound_ThrowsNotFoundException()
        {
            var id = Guid.NewGuid();
            _tagRepositoryMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync((Tag)null);

            var exception = await Assert.ThrowsAsync<NotFoundException>(() => _tagService.DeleteAsync(id));
            Assert.Equal("Tag not found.", exception.Message);
        }
    }
}
