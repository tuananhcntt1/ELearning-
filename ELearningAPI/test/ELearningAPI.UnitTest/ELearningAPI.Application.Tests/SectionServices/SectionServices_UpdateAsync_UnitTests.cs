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
    public class SectionServices_UpdateAsync_UnitTests : SectionServices_Base_UnitTests
    {
        public SectionServices_UpdateAsync_UnitTests() { }

        [Fact]
        public async Task UpdateAsync_IdMismatch_ThrowsBadRequestException()
        {
            // Arrange
            var id = Guid.NewGuid();
            var dto = new UpdateSectionDto
            {
                Id = Guid.NewGuid(), // Different ID
                Name = "Test Section"
            };

            // Act & Assert
            await Assert.ThrowsAsync<BadRequestException>(() => _sectionService.UpdateAsync(id, dto));
        }

        [Fact]
        public async Task UpdateAsync_SectionNotFound_ThrowsNotFoundException()
        {
            // Arrange
            var id = Guid.NewGuid();
            var dto = new UpdateSectionDto { Id = id };

            _sectionRepositoryMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync((Section)null);

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(() => _sectionService.UpdateAsync(id, dto));
        }

        [Fact]
        public async Task UpdateAsync_NoPositionChange_UpdatesAndReturnsSectionDto() // No position changing means not changing the order index of the section
        {
            // Arrange
            var id = Guid.NewGuid();
            var existingSection = new Section
            {
                Id = id,
                CourseId = Guid.NewGuid(),
                Name = "Old Name",
                PreviousId = Guid.NewGuid(),
                NextId = Guid.NewGuid()
            };

            var dto = new UpdateSectionDto
            {
                Id = id,
                Name = "Updated Name",
                PreviousId = existingSection.PreviousId,
                NextId = existingSection.NextId
            };

            var updatedSection = new Section
            {
                Id = id,
                Name = "Updated Name",
                CourseId = existingSection.CourseId,
                PreviousId = existingSection.PreviousId,
                NextId = existingSection.NextId
            };

            var responseDto = new SectionDto
            {
                Id = id,
                Name = "Updated Name"
            };

            _sectionRepositoryMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(existingSection);
            _mapperMock.Setup(m => m.Map(dto, existingSection)).Returns(updatedSection);
            _sectionRepositoryMock.Setup(r => r.UpdateAsync(updatedSection)).Returns(Task.CompletedTask);
            _mapperMock.Setup(m => m.Map<SectionDto>(updatedSection)).Returns(responseDto);

            // Act
            var result = await _sectionService.UpdateAsync(id, dto);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Section updated successfully.", result.Message);
            Assert.Equal("Updated Name", result.Data.Name);
            _sectionRepositoryMock.Verify(r => r.UpdateAsync(updatedSection), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_PositionChanged_RepositionsSectionAndUpdatesDto()
        {
            // Arrange
            var id = Guid.NewGuid();
            var existingSection = new Section
            {
                Id = id,
                CourseId = Guid.NewGuid(),
                Name = "Original Section",
                PreviousId = Guid.NewGuid(),
                NextId = Guid.NewGuid()
            };

            var dto = new UpdateSectionDto
            {
                Id = id,
                Name = "Moved Section",
                PreviousId = null,  // Simulating a move to head or tail
                NextId = null
            };

            var updatedSection = new Section
            {
                Id = id,
                CourseId = existingSection.CourseId,
                Name = "Moved Section",
                PreviousId = null,
                NextId = null
            };

            var sectionDto = new SectionDto
            {
                Id = id,
                Name = "Moved Section"
            };

            var sectionList = new List<Section>
            {
                existingSection,
                new Section { Id = Guid.NewGuid(), CourseId = existingSection.CourseId }
            }.AsQueryable();

            _sectionRepositoryMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(existingSection);
            _sectionRepositoryMock.Setup(r => r.GetQueryAsync(It.IsAny<Expression<Func<Section, object>>[]>()))
                                  .ReturnsAsync(sectionList);
            _linkedListService.Setup(s => s.RemoveFromLinkedListAsync(existingSection, It.IsAny<List<Section>>()))
                                  .Returns(Task.CompletedTask);
            _mapperMock.Setup(m => m.Map(dto, existingSection)).Returns(updatedSection);
            _sectionRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Section>())).Returns(Task.CompletedTask);
            _sectionRepositoryMock.Setup(r => r.UpdateAsync(updatedSection)).Returns(Task.CompletedTask);
            _mapperMock.Setup(m => m.Map<SectionDto>(updatedSection)).Returns(sectionDto);

            // Act
            var result = await _sectionService.UpdateAsync(id, dto);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Moved Section", result.Data.Name);
            _linkedListService.Verify(s => s.RemoveFromLinkedListAsync(existingSection, It.IsAny<List<Section>>()), Times.Once);
            _sectionRepositoryMock.Verify(r => r.UpdateAsync(updatedSection), Times.AtLeastOnce);
            _unitOfWorkMock.Verify(u => u.CommitTransactionAsync(), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ErrorDuringTransaction_RollsBackAndThrows()
        {
            // Arrange
            var id = Guid.NewGuid();
            var existingSection = new Section
            {
                Id = id,
                CourseId = Guid.NewGuid(),
                Name = "Section"
            };

            var dto = new UpdateSectionDto
            {
                Id = id,
                Name = "Updated",
                PreviousId = Guid.NewGuid()
            };

            var updatedSection = new Section
            {
                Id = id,
                Name = "Updated"
            };

            var sectionList = new List<Section> { existingSection }.AsQueryable();

            _sectionRepositoryMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(existingSection);
            _sectionRepositoryMock.Setup(r => r.GetQueryAsync(It.IsAny<Expression<Func<Section, object>>[]>()))
                                  .ReturnsAsync(sectionList);
            _linkedListService.Setup(s => s.RemoveFromLinkedListAsync(It.IsAny<Section>(), It.IsAny<List<Section>>()))
                                  .ThrowsAsync(new Exception("Simulated failure"));
            _mapperMock.Setup(m => m.Map(dto, existingSection)).Returns(updatedSection);
            _unitOfWorkMock.Setup(u => u.RollbackTransactionAsync()).Returns(Task.CompletedTask);

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() => _sectionService.UpdateAsync(id, dto));

            _unitOfWorkMock.Verify(u => u.RollbackTransactionAsync(), Times.Once);
            _loggerMock.Verify(l => l.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, _) => v.ToString().Contains("Failed to update section")),
                It.IsAny<Exception>(),
                (Func<It.IsAnyType, Exception, string>)It.IsAny<object>()), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_PositionChanged_WithLinks_CallsInsertIntoLinkedList()
        {
            // Arrange
            var id = Guid.NewGuid();
            var courseId = Guid.NewGuid();
            var previousId = Guid.NewGuid();
            var nextId = Guid.NewGuid();

            var existingSection = new Section
            {
                Id = id,
                CourseId = courseId,
                Name = "Existing",
                PreviousId = Guid.NewGuid(),
                NextId = Guid.NewGuid()
            };

            var dto = new UpdateSectionDto
            {
                Id = id,
                Name = "Inserted",
                PreviousId = previousId,
                NextId = nextId
            };

            var updatedSection = new Section
            {
                Id = id,
                CourseId = courseId,
                Name = "Inserted",
                PreviousId = previousId,
                NextId = nextId
            };

            var sectionList = new List<Section>
            {
                new Section { Id = previousId, CourseId = courseId },
                new Section { Id = nextId, CourseId = courseId },
                existingSection
            }.AsQueryable();

            _sectionRepositoryMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(existingSection);
            _sectionRepositoryMock.Setup(r => r.GetQueryAsync(It.IsAny<Expression<Func<Section, object>>[]> ()))
                                  .ReturnsAsync(sectionList);
            _linkedListService.Setup(s => s.RemoveFromLinkedListAsync(existingSection, It.IsAny<List<Section>>())).Returns(Task.CompletedTask);
            _linkedListService.Setup(s => s.InsertIntoLinkedListAsync(updatedSection, It.IsAny<List<Section>>())).Returns(Task.CompletedTask);
            _mapperMock.Setup(m => m.Map(dto, existingSection)).Returns(updatedSection);
            _sectionRepositoryMock.Setup(r => r.UpdateAsync(updatedSection)).Returns(Task.CompletedTask);
            _mapperMock.Setup(m => m.Map<SectionDto>(updatedSection)).Returns(new SectionDto { Id = id, Name = "Inserted" });

            // Act
            var result = await _sectionService.UpdateAsync(id, dto);

            // Assert
            Assert.True(result.IsSuccess);
            _linkedListService.Verify(s => s.InsertIntoLinkedListAsync(updatedSection, It.IsAny<List<Section>>()), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_LessonsExist_OrdersThem()
        {
            // Arrange
            var id = Guid.NewGuid();
            var courseId = Guid.NewGuid();
            var lesson1 = new Lesson { Id = Guid.NewGuid(), PreviousId = null, NextId = Guid.NewGuid() };
            var lesson2 = new Lesson { Id = lesson1.NextId.Value, PreviousId = lesson1.Id, NextId = null };

            var dto = new UpdateSectionDto { Id = id };

            var existing = new Section { Id = id, CourseId = courseId };
            var updated = new Section
            {
                Id = id,
                CourseId = courseId,
                Lessons = new List<Lesson> { lesson2, lesson1 } // unordered
            };

            var orderedLessons = new List<Lesson> { lesson1, lesson2 };

            _sectionRepositoryMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(existing);
            _mapperMock.Setup(m => m.Map(dto, existing)).Returns(updated);
            _sectionRepositoryMock.Setup(r => r.UpdateAsync(updated)).Returns(Task.CompletedTask);
            _mapperMock.Setup(m => m.Map<SectionDto>(updated)).Returns(new SectionDto { Id = id });

            _linkedListService.Setup(s => s.OrderByLinkedList(
                It.IsAny<List<Lesson>>(),
                It.IsAny<Func<Lesson, Guid>>(),
                It.IsAny<Func<Lesson, Guid?>>(),
                It.IsAny<Func<Lesson, Guid?>>()
            )).Returns(orderedLessons);

            // Act
            var result = await _sectionService.UpdateAsync(id, dto);

            // Assert
            Assert.True(result.IsSuccess);
            _linkedListService.Verify(s => s.OrderByLinkedList(It.IsAny<List<Lesson>>(), It.IsAny<Func<Lesson, Guid>>(), It.IsAny<Func<Lesson, Guid?>>(), It.IsAny<Func<Lesson, Guid?>>()), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_MoveToEnd_NoExistingTail_SkipsUpdate()
        {
            var id = Guid.NewGuid();
            var courseId = Guid.NewGuid();

            var dto = new UpdateSectionDto
            {
                Id = id,
                Name = "Lonely Tail",
                PreviousId = null,
                NextId = null
            };

            var existing = new Section { Id = id, CourseId = courseId };

            var updated = new Section
            {
                Id = id,
                CourseId = courseId,
                Name = "Lonely Tail",
                PreviousId = null,
                NextId = null
            };

            // All other sections have NextId NOT null → no true "tail"
            var sections = new List<Section>
            {
                new Section { Id = Guid.NewGuid(), CourseId = courseId, NextId = Guid.NewGuid() }
            }.AsQueryable();

            _sectionRepositoryMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(existing);
            _sectionRepositoryMock.Setup(r => r.GetQueryAsync(It.IsAny<Expression<Func<Section, object>>[]> ()))
                                  .ReturnsAsync(sections);
            _linkedListService.Setup(s => s.RemoveFromLinkedListAsync(existing, It.IsAny<List<Section>>())).Returns(Task.CompletedTask);
            _mapperMock.Setup(m => m.Map(dto, existing)).Returns(updated);
            _sectionRepositoryMock.Setup(r => r.UpdateAsync(updated)).Returns(Task.CompletedTask);
            _mapperMock.Setup(m => m.Map<SectionDto>(updated)).Returns(new SectionDto { Id = id });

            // Act
            var result = await _sectionService.UpdateAsync(id, dto);

            // Assert
            Assert.True(result.IsSuccess);
            _sectionRepositoryMock.Verify(r => r.UpdateAsync(It.Is<Section>(s => s.Id == id)), Times.Once);
        }

    }
}
