using ELearningAPI.Application.Contract.Cloudinary.Delete;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.LessonMaterialServices
{
    public class LessonMaterialService_DeleteAsync_UnitTests : LessonMaterialService_Base_UnitTests
    {
        public LessonMaterialService_DeleteAsync_UnitTests() { }

        [Fact]
        public async Task DeleteAsync_ShouldReturnSuccessResponse_WhenDeletionIsSuccessful()
        {
            // Arrange
            var id = Guid.NewGuid();
            var material = new LessonMaterial
            {
                Id = id,
                Description = "file_to_delete"
            };

            var repoMock = new Mock<IRepository<LessonMaterial, Guid>>();
            _unitOfWorkMock.Setup(u => u.GetRepository<LessonMaterial, Guid>())
                           .Returns(repoMock.Object);

            repoMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(material);
            repoMock.Setup(r => r.DeleteAsync(material)).Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            _cloudinaryServiceMock
                .Setup(c => c.DeleteFileAsync("file_to_delete", "Raw"))
                .ReturnsAsync(new DeleteResult { Result = "ok" });

            // Act
            var result = await _service.DeleteAsync(id);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Lesson material deleted successfully.", result.Message);

            _cloudinaryServiceMock.Verify(c =>
                c.DeleteFileAsync("file_to_delete", "Raw"), Times.Once);

            repoMock.Verify(r => r.DeleteAsync(material), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ShouldThrowNotFoundException_WhenMaterialNotFound()
        {
            // Arrange
            var id = Guid.NewGuid();

            var repoMock = new Mock<IRepository<LessonMaterial, Guid>>();
            _unitOfWorkMock.Setup(u => u.GetRepository<LessonMaterial, Guid>())
                           .Returns(repoMock.Object);

            repoMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync((LessonMaterial?)null);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<NotFoundException>(() => _service.DeleteAsync(id));
            Assert.Equal("Lesson material not found.", exception.Message);

            _cloudinaryServiceMock.Verify(c => c.DeleteFileAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
            repoMock.Verify(r => r.DeleteAsync(It.IsAny<LessonMaterial>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Never);
        }
    }
}
