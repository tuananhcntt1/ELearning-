using ELearningAPI.Application.DTOs.Section;
using ELearningAPI.Domain.Entities;
using Moq;
using System.Linq.Expressions;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.SectionServices
{
    public class SectionServices_GetByCourseIdAsync_UnitTests : SectionServices_Base_UnitTests
    {
        public SectionServices_GetByCourseIdAsync_UnitTests() { }

        [Fact]
        public async Task GetByCourseIdAsync_SectionsExist_ReturnsMappedDtos()
        {
            // Arrange
            var courseId = Guid.NewGuid();
            var sections = new List<Section>
            {
                new Section { Id = Guid.NewGuid(), CourseId = courseId, Name = "Section 1" },
                new Section { Id = Guid.NewGuid(), CourseId = courseId, Name = "Section 2" }
            }.AsQueryable();

            _sectionRepositoryMock.Setup(x => x.GetQueryAsync(It.IsAny<Expression<Func<Section, object>>[]>()))
                            .ReturnsAsync(sections);

            _linkedListService.Setup(x => x.OrderByLinkedList(
                sections,
                It.IsAny<Func<Section, Guid>>(),
                It.IsAny<Func<Section, Guid?>>(),
                It.IsAny<Func<Section, Guid?>>()))
                .Returns(sections.ToList());

            var mappedDtos = new List<SectionDto>
            {
                new SectionDto { Id = sections.First().Id, Name = "Section 1" },
                new SectionDto { Id = sections.Last().Id, Name = "Section 2" }
            };

            _mapperMock.Setup(m => m.Map<IEnumerable<SectionDto>>(It.IsAny<IEnumerable<Section>>()))
                       .Returns(mappedDtos);

            // Act
            var result = await _sectionService.GetByCourseIdAsync(courseId);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(2, result.Data.Count());
            Assert.Equal("Sections retrieved successfully.", result.Message);
        }

        [Fact]
        public async Task GetByCourseIdAsync_NoSections_ReturnsEmptyList()
        {
            // Arrange
            var courseId = Guid.NewGuid();
            var sections = new List<Section>().AsQueryable();

            _sectionRepositoryMock.Setup(x => x.GetQueryAsync(It.IsAny<Expression<Func<Section, object>>[]>()))
                            .ReturnsAsync(sections);

            _mapperMock.Setup(m => m.Map<IEnumerable<SectionDto>>(It.IsAny<IEnumerable<Section>>()))
                       .Returns(new List<SectionDto>());

            // Act
            var result = await _sectionService.GetByCourseIdAsync(courseId);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Empty(result.Data);
        }
    }
}
