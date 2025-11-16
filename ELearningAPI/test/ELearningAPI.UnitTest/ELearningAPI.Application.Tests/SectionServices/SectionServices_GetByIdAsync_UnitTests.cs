using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Application.DTOs.Section;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Domain.Entities;
using Microsoft.Extensions.Logging;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.SectionServices
{
    public class SectionServices_GetByIdAsync_UnitTests : SectionServices_Base_UnitTests
    {
        public SectionServices_GetByIdAsync_UnitTests() { }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsSectionDto()
        {
            // Arrange
            var sectionId = Guid.NewGuid();
            var section = new Section
            {
                Id = sectionId,
                Name = "Test Section"
            };
            var expectedDto = new SectionDto { Id = sectionId, Name = "Test Section" };

            _sectionRepositoryMock
                .Setup(r => r.GetByIdAsync(sectionId, It.IsAny<Expression<Func<Section, object>>[]>()))
                .ReturnsAsync(section);

            _mapperMock.Setup(m => m.Map<SectionDto>(section)).Returns(expectedDto);

            // Act
            var result = await _sectionService.GetByIdAsync(sectionId);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Section retrieved successfully.", result.Message);
            Assert.Equal(sectionId, result.Data.Id);
        }

        [Fact]
        public async Task GetByIdAsync_NonExistingId_ThrowsNotFoundException()
        {
            // Arrange
            var sectionId = Guid.NewGuid();

            _sectionRepositoryMock
                .Setup(r => r.GetByIdAsync(sectionId, It.IsAny<Expression<Func<Section, object>>[]>()))
                .ReturnsAsync((Section)null!);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<NotFoundException>(() => _sectionService.GetByIdAsync(sectionId));
            Assert.Equal($"Section with ID '{sectionId}' not found.", exception.Message);
        }

    }
}
