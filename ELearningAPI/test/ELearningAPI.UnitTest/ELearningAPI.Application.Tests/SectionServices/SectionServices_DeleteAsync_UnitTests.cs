using ELearningAPI.Application.Exceptions;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using System.Linq.Expressions;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.SectionServices
{
    public class SectionServices_DeleteAsync_UnitTests : SectionServices_Base_UnitTests
    {
        private readonly Mock<IRepository<Course, Guid>> _courseRepositoryMock;
        public SectionServices_DeleteAsync_UnitTests()
        {
            _courseRepositoryMock = new Mock<IRepository<Course, Guid>>();

            _unitOfWorkMock.Setup(u => u.GetRepository<Course, Guid>())
                           .Returns(_courseRepositoryMock.Object);
        }

        [Fact]
        public async Task DeleteAsync_SectionNotFound_ThrowsNotFoundException()
        {
            // Arrange
            var sectionId = Guid.NewGuid();

            _sectionRepositoryMock.Setup(r => r.GetByIdAsync(sectionId))
                                  .ReturnsAsync((Section)null);

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(() => _sectionService.DeleteAsync(sectionId));
        }

        [Fact]
        public async Task DeleteAsync_ValidId_DeletesSectionAndReturnsSuccess()
        {
            // Arrange
            var sectionId = Guid.NewGuid();
            var courseId = Guid.NewGuid();

            var section = new Section
            {
                Id = sectionId,
                CourseId = courseId,
                Name = "Section to Delete"
            };

            var otherSection = new Section
            {
                Id = Guid.NewGuid(),
                CourseId = courseId,
                Name = "Another Section"
            };

            var allSections = new List<Section> { section, otherSection }.AsQueryable();

            _sectionRepositoryMock.Setup(r => r.GetByIdAsync(sectionId)).ReturnsAsync(section);
            _sectionRepositoryMock.Setup(r => r.GetQueryAsync(It.IsAny<Expression<Func<Section, object>>[]>()))
                                  .ReturnsAsync(allSections);
            _linkedListService.Setup(s => s.RemoveFromLinkedListAsync(section, It.IsAny<List<Section>>()))
                                  .Returns(Task.CompletedTask);
            _sectionRepositoryMock.Setup(r => r.DeleteAsync(section)).Returns(Task.CompletedTask);
            _courseRepositoryMock.Setup(r => r.GetByIdAsync(courseId)).ReturnsAsync(new Course { Id = courseId });
            _courseRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Course>())).Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(u => u.CommitTransactionAsync()).Returns(Task.CompletedTask);

            // Act
            var result = await _sectionService.DeleteAsync(sectionId);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Section deleted successful", result.Message);

            _linkedListService.Verify(s => s.RemoveFromLinkedListAsync(section, It.IsAny<List<Section>>()), Times.Once);
            _sectionRepositoryMock.Verify(r => r.DeleteAsync(section), Times.Once);
            _unitOfWorkMock.Verify(u => u.CommitTransactionAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ExceptionThrown_RollsBackTransaction()
        {
            // Arrange
            var sectionId = Guid.NewGuid();
            var courseId = Guid.NewGuid();

            var section = new Section
            {
                Id = sectionId,
                CourseId = courseId,
                Name = "Section to Delete"
            };

            var otherSection = new Section
            {
                Id = Guid.NewGuid(),
                CourseId = courseId,
                Name = "Another Section"
            };

            var allSections = new List<Section> { section, otherSection }.AsQueryable();

            _sectionRepositoryMock.Setup(r => r.GetByIdAsync(sectionId)).ReturnsAsync(section);
            _sectionRepositoryMock.Setup(r => r.GetQueryAsync(It.IsAny<Expression<Func<Section, object>>[]>()))
                                  .ReturnsAsync(allSections);
            _linkedListService.Setup(s => s.RemoveFromLinkedListAsync(section, It.IsAny<List<Section>>()))
                                  .Returns(Task.CompletedTask);

            _sectionRepositoryMock
                      .Setup(r => r.DeleteAsync(It.IsAny<Section>()))
                      .ThrowsAsync(new Exception("Simulated failure"));

            _unitOfWorkMock.Setup(u => u.RollbackTransactionAsync()).Returns(Task.CompletedTask);

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() => _sectionService.DeleteAsync(sectionId));

            _unitOfWorkMock.Verify(u => u.RollbackTransactionAsync(), Times.Once);
            _loggerMock.Verify(l => l.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, _) => v.ToString().Contains("Failed to delete section")),
                It.IsAny<Exception>(),
                (Func<It.IsAnyType, Exception, string>)It.IsAny<object>()), Times.Once);
        }
    }
}
