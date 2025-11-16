using System.Linq.Expressions;
using ELearningAPI.Application.DTOs.QuizQuestion;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Domain.Entities;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.QuizQuestionServices
{
    public class QuizQuestionService_UpdateAsync_UnitTests : QuizQuestionService_Base_UnitTests
    {
        public QuizQuestionService_UpdateAsync_UnitTests()
        {
        }

        [Fact]
        public async Task UpdateAsync_ValidUpdate_ReturnSuccess()
        {
            // Arrange
            var id = Guid.NewGuid();
            var quizQuestion = new QuizQuestion { Id = id, Question = "Old Question" };
            var dto = new UpdateQuizQuestionDto { Id = id, Question = "New Question" };
            var updatedQuestion = new QuizQuestion { Id = id, Question = "New Question" };
            var returnDto = new QuizQuestionDto { Id = id, Question = "New Question" };

            _quizQuestionRepositoryMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(quizQuestion);
            _mapperMock.Setup(m => m.Map(dto, quizQuestion)).Returns(quizQuestion);
            _quizQuestionRepositoryMock.Setup(r => r.UpdateAsync(quizQuestion)).Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).Returns(Task.FromResult(1));
            
            // GetByIdWithDetailsAsync call after update
            _quizQuestionRepositoryMock
                .Setup(r => r.GetByIdAsync(id, It.IsAny<Expression<Func<QuizQuestion, object>>>()))
                .ReturnsAsync(updatedQuestion);
            _mapperMock.Setup(m => m.Map<QuizQuestionDto>(updatedQuestion)).Returns(returnDto);

            // Act
            var result = await _quizQuestionService.UpdateAsync(id, dto);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Equal("New Question", result.Data.Question);
            Assert.Equal("Quiz question updated successfully", result.Message);
            
            // Verify repository calls
            _quizQuestionRepositoryMock.Verify(r => r.GetByIdAsync(id), Times.Once);
            _quizQuestionRepositoryMock.Verify(r => r.UpdateAsync(quizQuestion), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_IdMismatch_ThrowsBadRequestException()
        {
            // Arrange
            var id = Guid.NewGuid();
            var dto = new UpdateQuizQuestionDto { Id = Guid.NewGuid() }; // Different ID

            // Act & Assert
            var exception = await Assert.ThrowsAsync<BadRequestException>(
                () => _quizQuestionService.UpdateAsync(id, dto));
            Assert.Equal("Id mismatch", exception.Message);
            
            // Verify repository calls
            _quizQuestionRepositoryMock.Verify(r => r.GetByIdAsync(id), Times.Never);
            _quizQuestionRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<QuizQuestion>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task UpdateAsync_QuizQuestionNotFound_ThrowsNotFoundException()
        {
            // Arrange
            var id = Guid.NewGuid();
            var dto = new UpdateQuizQuestionDto { Id = id };

            _quizQuestionRepositoryMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync((QuizQuestion?)null);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<NotFoundException>(
                () => _quizQuestionService.UpdateAsync(id, dto));
            Assert.Equal("Quiz question not found", exception.Message);
            
            // Verify repository calls
            _quizQuestionRepositoryMock.Verify(r => r.GetByIdAsync(id), Times.Once);
            _quizQuestionRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<QuizQuestion>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Never);
        }
    }
}