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
    public class LessonMaterialService_GetByIdAsync_UnitTests : LessonMaterialService_Base_UnitTests
    {
        public LessonMaterialService_GetByIdAsync_UnitTests() { }

        [Fact]
        public async Task GetByIdAsync_WhenExists_ReturnLessonMaterial()
        {
            // Arrange
            var id = Guid.NewGuid();
            var material = new LessonMaterial { Id = id, FileUrl = "Test PDF" };
            var dto = new LessonMaterialDto { Id = id, FileUrl = "Test PDF" };

            _materialRepoMock
              .Setup(r => r.GetByIdAsync(id))
              .ReturnsAsync(material);

            _mapperMock
                .Setup(m => m.Map<LessonMaterialDto>(material))
                .Returns(dto);

            // Act
            var response = await _service.GetByIdAsync(id);

            // Assert
            Assert.NotNull(response);
            Assert.True(response.IsSuccess);
            Assert.Equal("Lesson material retrieved successfully.", response.Message);
            Assert.Equal(dto.Id, response.Data.Id);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldThrowNotFoundException_WhenMaterialDoesNotExist()
        {
            // Arrange
            var id = Guid.NewGuid();

            _materialRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync((LessonMaterial?)null);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<NotFoundException>(() => _service.GetByIdAsync(id));

            Assert.Equal("Lesson material not found.", exception.Message);
        }
    }
}
