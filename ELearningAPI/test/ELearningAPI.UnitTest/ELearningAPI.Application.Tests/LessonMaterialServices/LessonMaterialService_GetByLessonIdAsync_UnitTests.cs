using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Application.DTOs.LessonMaterial;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.LessonMaterialServices
{
    public class LessonMaterialService_GetByLessonIdAsync_UnitTests : LessonMaterialService_Base_UnitTests
    {
        public LessonMaterialService_GetByLessonIdAsync_UnitTests() { }

        [Fact]
        public async Task GetByLessonIdAsync_ShouldReturnSuccessResponse_WhenLessonExists()
        {
            // Arrange
            var lessonId = Guid.NewGuid();

            var lesson = new Lesson { Id = lessonId };
            var materials = new List<LessonMaterial>
            {
                new LessonMaterial { Id = Guid.NewGuid(), LessonId = lessonId, Title = "Material 1" },
                new LessonMaterial { Id = Guid.NewGuid(), LessonId = lessonId, Title = "Material 2" }
            }.AsQueryable();

            var materialDtos = new List<LessonMaterialDto>
            {
                new LessonMaterialDto { Id = materials.ElementAt(0).Id, Title = "Material 1" },
                new LessonMaterialDto { Id = materials.ElementAt(1).Id, Title = "Material 2" }
            };

            var lessonRepoMock = new Mock<IRepository<Lesson, Guid>>();
            var materialRepoMock = new Mock<IRepository<LessonMaterial, Guid>>();

            _unitOfWorkMock.Setup(u => u.GetRepository<Lesson, Guid>())
                           .Returns(lessonRepoMock.Object);
            lessonRepoMock.Setup(r => r.GetByIdAsync(lessonId)).ReturnsAsync(lesson);

            _unitOfWorkMock.Setup(u => u.GetRepository<LessonMaterial, Guid>())
                           .Returns(materialRepoMock.Object);
            materialRepoMock.Setup(r => r.GetQueryAsync()).ReturnsAsync(materials);

            _mapperMock.Setup(m => m.Map<IEnumerable<LessonMaterialDto>>(It.IsAny<IEnumerable<LessonMaterial>>()))
                       .Returns(materialDtos);

            // Act
            var result = await _service.GetByLessonIdAsync(lessonId);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Materials retrieved successfully.", result.Message);
            Assert.Equal(2, result.Data.Count());
        }

        [Fact]
        public async Task GetByLessonIdAsync_ShouldThrowNotFoundException_WhenLessonDoesNotExist()
        {
            // Arrange
            var lessonId = Guid.NewGuid();

            var lessonRepoMock = new Mock<IRepository<Lesson, Guid>>();
            _unitOfWorkMock.Setup(u => u.GetRepository<Lesson, Guid>())
                           .Returns(lessonRepoMock.Object);

            lessonRepoMock.Setup(r => r.GetByIdAsync(lessonId))
                          .ReturnsAsync((Lesson?)null);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<NotFoundException>(() => _service.GetByLessonIdAsync(lessonId));
            Assert.Equal("Lesson not found.", ex.Message);

            lessonRepoMock.Verify(r => r.GetByIdAsync(lessonId), Times.Once);
            _unitOfWorkMock.Verify(u => u.GetRepository<LessonMaterial, Guid>(), Times.Never);
            _mapperMock.Verify(m => m.Map<IEnumerable<LessonMaterialDto>>(It.IsAny<IEnumerable<LessonMaterial>>()), Times.Never);
        }
    }
}
