using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Application.DTOs.LessonMaterial;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.LessonMaterialServices
{
    public class LessonMaterialService_GetAllAsync_UnitTests : LessonMaterialService_Base_UnitTests
    {
        public LessonMaterialService_GetAllAsync_UnitTests() { }

        [Fact]
        public async Task GetAllAsync_ShouldReturnSuccessResponse_WithListOfLessonMaterialDtos()
        {
            // Arrange
            var materials = new List<LessonMaterial>
            {
                new LessonMaterial { Id = Guid.NewGuid(), Title = "Material 1" },
                new LessonMaterial { Id = Guid.NewGuid(), Title = "Material 2" }
            }.AsQueryable();

            var dtos = new List<LessonMaterialDto>
            {
                new LessonMaterialDto { Id = materials.ElementAt(0).Id, Title = "Material 1" },
                new LessonMaterialDto { Id = materials.ElementAt(1).Id, Title = "Material 2" }
            };

            var repoMock = new Mock<IRepository<LessonMaterial, Guid>>();
            _unitOfWorkMock
                .Setup(u => u.GetRepository<LessonMaterial, Guid>())
                .Returns(repoMock.Object);

            repoMock
                .Setup(r => r.GetQueryAsync())
                .ReturnsAsync(materials);

            _mapperMock
                .Setup(m => m.Map<IEnumerable<LessonMaterialDto>>(It.IsAny<IEnumerable<LessonMaterial>>()))
                .Returns(dtos);

            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Equal(2, result.Data.Count());
            Assert.Equal("Material 1", result.Data.First().Title);
        }
    }
}
