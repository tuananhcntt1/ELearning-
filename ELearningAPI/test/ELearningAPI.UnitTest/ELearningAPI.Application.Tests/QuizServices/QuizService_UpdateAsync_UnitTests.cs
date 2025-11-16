using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Application.DTOs.Quiz;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Domain.Entities;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.QuizServices
{
    public class QuizService_UpdateAsync_UnitTests : QuizService_Base_UnitTests
    {
        public QuizService_UpdateAsync_UnitTests() { }

        [Fact]
        public async Task UpdateAsync_ValidIdAndDto_UpdatesQuizSuccessfully()
        {
            // Arrange
            var quizId = Guid.NewGuid();
            var updateDto = new UpdateQuizDto { Id = quizId, Title = "Updated Quiz" };
            var existingQuiz = new Quiz { Id = quizId, Title = "Old Quiz" };
            var quizDto = new QuizDto { Id = quizId, Title = "Updated Quiz" };

            _quizRepositoryMock.Setup(r => r.GetByIdAsync(quizId))
                .ReturnsAsync(existingQuiz);

            _mapperMock.Setup(m => m.Map(updateDto, existingQuiz)); // mapping in-place

            _quizRepositoryMock.Setup(r => r.UpdateAsync(existingQuiz))
                .Returns(Task.CompletedTask);

            _unitOfWorkMock.Setup(u => u.SaveChangesAsync())
                .ReturnsAsync(1);

            _mapperMock.Setup(m => m.Map<QuizDto>(existingQuiz))
                .Returns(quizDto);

            // Act
            var result = await _quizService.UpdateAsync(quizId, updateDto);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Quiz updated successfully", result.Message);
            Assert.Equal(quizId, result.Data.Id);
            Assert.Equal("Updated Quiz", result.Data.Title);
        }

        [Fact]
        public async Task UpdateAsync_IdMismatch_ThrowsBadRequestException()
        {
            // Arrange
            var routeId = Guid.NewGuid();
            var dtoId = Guid.NewGuid(); // Different from routeId
            var updateDto = new UpdateQuizDto { Id = dtoId, Title = "Quiz" };

            // Act & Assert
            var ex = await Assert.ThrowsAsync<BadRequestException>(() =>
                _quizService.UpdateAsync(routeId, updateDto));

            Assert.Equal("Id mismatch", ex.Message);
        }

        [Fact]
        public async Task UpdateAsync_QuizNotFound_ThrowsNotFoundException()
        {
            // Arrange
            var quizId = Guid.NewGuid();
            var updateDto = new UpdateQuizDto { Id = quizId, Title = "Quiz" };

            _quizRepositoryMock.Setup(r => r.GetByIdAsync(quizId))
                .ReturnsAsync((Quiz)null);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<NotFoundException>(() =>
                _quizService.UpdateAsync(quizId, updateDto));

            Assert.Equal("Quiz not found", ex.Message);
        }
    }
}
