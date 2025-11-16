using ELearningAPI.Application.Common.Cache;
using ELearningAPI.Application.DTOs.Section;
using ELearningAPI.Domain.Entities;
using Microsoft.Extensions.Logging;
using Moq;
using System.Linq.Expressions;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.SectionServices
{
    public class SectionServices_CreateAsync_UnitTests : SectionServices_Base_UnitTests
    {
        public SectionServices_CreateAsync_UnitTests() { }

        [Fact]
        public async Task CreateAsync_NoLinks_AddsSectionToEnd_ReturnsCreatedDto()
        {
            // Arrange
            var courseId = Guid.NewGuid();

            var existingSection = new Section
            {
                Id = Guid.NewGuid(),
                CourseId = courseId,
                Name = "Existing Section",
                NextId = null
            };

            var dto = new CreateSectionDto
            {
                CourseId = courseId,
                Name = "New Section",
                PreviousId = null,
                NextId = null
            };

            var newSection = new Section
            {
                Id = Guid.NewGuid(),
                CourseId = dto.CourseId,
                Name = dto.Name
            };

            var sectionDto = new SectionDto
            {
                Id = newSection.Id,
                Name = newSection.Name
            };

            var sectionList = new List<Section> { existingSection }.AsQueryable();

            _mapperMock.Setup(m => m.Map<Section>(dto)).Returns(newSection);
            _sectionRepositoryMock.Setup(r => r.GetQueryAsync(It.IsAny<Expression<Func<Section, object>>[]>()))
                                  .ReturnsAsync(sectionList);
            _sectionRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Section>())).Returns(Task.CompletedTask);
            _sectionRepositoryMock.Setup(r => r.AddAsync(newSection)).Returns(Task.CompletedTask);
            _mapperMock.Setup(m => m.Map<SectionDto>(newSection)).Returns(sectionDto);

            // Act
            var result = await _sectionService.CreateAsync(dto);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Section created successfully.", result.Message);
            Assert.NotNull(result.Data);
            Assert.NotEqual(Guid.Empty, result.Data.Id);
            Assert.Equal("New Section", result.Data.Name);


            // 🔍 Verify logging
            _loggerMock.Verify(l => l.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("created")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()), Times.Once);
        }

        [Fact]
        public async Task CreateAsync_WithPreviousId_CallsLinkedListService_ReturnsCreatedDto()
        {
            // Arrange
            var courseId = Guid.NewGuid();
            var previousId = Guid.NewGuid();

            var dto = new CreateSectionDto
            {
                CourseId = courseId,
                Name = "Inserted Section",
                PreviousId = previousId,
                NextId = null
            };

            var newSection = new Section
            {
                Id = Guid.NewGuid(),
                CourseId = courseId,
                Name = "Inserted Section",
                PreviousId = previousId
            };

            var sectionDto = new SectionDto
            {
                Id = newSection.Id,
                Name = newSection.Name
            };

            var existingSections = new List<Section>
            {
                new Section { Id = previousId, CourseId = courseId }
            }.AsQueryable();

            _mapperMock.Setup(m => m.Map<Section>(dto)).Returns(newSection);
            _sectionRepositoryMock.Setup(r => r.GetQueryAsync(It.IsAny<Expression<Func<Section, object>>[]>()))
                                  .ReturnsAsync(existingSections);
            _linkedListService.Setup(s => s.InsertIntoLinkedListAsync(newSection, It.IsAny<List<Section>>()))
                                  .Returns(Task.CompletedTask);
            _sectionRepositoryMock.Setup(r => r.AddAsync(newSection)).Returns(Task.CompletedTask);
            _mapperMock.Setup(m => m.Map<SectionDto>(newSection)).Returns(sectionDto);

            // Act
            var result = await _sectionService.CreateAsync(dto);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Section created successfully.", result.Message);
            Assert.NotNull(result.Data);
            Assert.Equal("Inserted Section", result.Data.Name);
        }

        [Fact]
        public async Task CreateAsync_WhenExceptionThrown_RollsBackTransaction()
        {
            // Arrange
            var dto = new CreateSectionDto
            {
                CourseId = Guid.NewGuid(),
                Name = "Failing Section"
            };

            var newSection = new Section
            {
                Id = Guid.NewGuid(),
                CourseId = dto.CourseId,
                Name = dto.Name
            };

            var existingSection = new Section
            {
                Id = Guid.NewGuid(),
                CourseId = dto.CourseId,
                Name = "Existing Section",
                NextId = null
            };

            var sectionList = new List<Section> { existingSection }.AsQueryable();

            _mapperMock.Setup(m => m.Map<Section>(dto)).Returns(newSection);
            _mapperMock.Setup(m => m.Map<Section>(dto)).Returns(newSection);

            _sectionRepositoryMock.Setup(r => r.GetQueryAsync(It.IsAny<Expression<Func<Section, object>>[]>()))
                                  .ReturnsAsync(sectionList);

            _sectionRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Section>())).Returns(Task.CompletedTask);

            _sectionRepositoryMock
                      .Setup(r => r.AddAsync(It.IsAny<Section>()))
                      .ThrowsAsync(new Exception("Simulated failure"));


            _unitOfWorkMock.Setup(u => u.RollbackTransactionAsync()).Returns(Task.CompletedTask);

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() => _sectionService.CreateAsync(dto));

            _unitOfWorkMock.Verify(u => u.RollbackTransactionAsync(), Times.Once);
            _loggerMock.Verify(l => l.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Failed to create section")),
                It.IsAny<Exception>(),
                (Func<It.IsAnyType, Exception, string>)It.IsAny<object>()), Times.Once);
        }

        [Fact]
        public async Task CreateAsync_NoLinks_EmptyCourse_AddsAsFirstSection()
        {
            // Arrange
            var courseId = Guid.NewGuid();

            var dto = new CreateSectionDto
            {
                CourseId = courseId,
                Name = "Only Section",
                PreviousId = null,
                NextId = null
            };

            var newSection = new Section
            {
                Id = Guid.NewGuid(),
                CourseId = dto.CourseId,
                Name = dto.Name
            };

            _mapperMock.Setup(m => m.Map<Section>(dto)).Returns(newSection);
            _sectionRepositoryMock.Setup(r => r.GetQueryAsync(It.IsAny<Expression<Func<Section, object>>[]>()))
                                  .ReturnsAsync(Enumerable.Empty<Section>().AsQueryable());
            _sectionRepositoryMock.Setup(r => r.AddAsync(newSection)).Returns(Task.CompletedTask);
            _mapperMock.Setup(m => m.Map<SectionDto>(newSection))
                       .Returns(new SectionDto { Id = newSection.Id, Name = newSection.Name });

            // Act
            var result = await _sectionService.CreateAsync(dto);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Only Section", result.Data.Name);
            _sectionRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Section>()), Times.Never); // Ensure no update
        }

        [Fact]
        public async Task CreateAsync_SectionWithLessons_OrdersLessonsByLinkedList()
        {
            // Arrange
            var courseId = Guid.NewGuid();
            var lesson1 = new Lesson { Id = Guid.NewGuid(), PreviousId = null, NextId = Guid.NewGuid() };
            var lesson2 = new Lesson { Id = lesson1.NextId.Value, PreviousId = lesson1.Id, NextId = null };

            var lessons = new List<Lesson> { lesson2, lesson1 }; // Out of order

            var dto = new CreateSectionDto
            {
                CourseId = courseId,
                Name = "Section With Lessons"
            };

            var newSection = new Section
            {
                Id = Guid.NewGuid(),
                CourseId = courseId,
                Name = "Section With Lessons",
                Lessons = lessons
            };

            var orderedLessons = new List<Lesson> { lesson1, lesson2 };

            _mapperMock.Setup(m => m.Map<Section>(dto)).Returns(newSection);
            _sectionRepositoryMock.Setup(r => r.GetQueryAsync(It.IsAny<Expression<Func<Section, object>>[]>()))
                                  .ReturnsAsync(Enumerable.Empty<Section>().AsQueryable());
            _sectionRepositoryMock.Setup(r => r.AddAsync(newSection)).Returns(Task.CompletedTask);
            _mapperMock.Setup(m => m.Map<SectionDto>(newSection))
                       .Returns(new SectionDto { Id = newSection.Id, Name = newSection.Name });

            _linkedListService.Setup(s => s.OrderByLinkedList(
                It.IsAny<List<Lesson>>(),
                It.IsAny<Func<Lesson, Guid>>(),
                It.IsAny<Func<Lesson, Guid?>>(),
                It.IsAny<Func<Lesson, Guid?>>()
            )).Returns(orderedLessons);

            // Act
            var result = await _sectionService.CreateAsync(dto);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Section With Lessons", result.Data.Name);
            _linkedListService.Verify(s => s.OrderByLinkedList(It.IsAny<List<Lesson>>(), It.IsAny<Func<Lesson, Guid>>(), It.IsAny<Func<Lesson, Guid?>>(), It.IsAny<Func<Lesson, Guid?>>()), Times.Once);
        }

    }
}
