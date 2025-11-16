using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Response;
using ELearningAPI.Domain.Entities;
using Moq;
using System;
using System.Net;
using System.Threading.Tasks;
using Xunit;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.QuizAnswerServices
{
    public class QuizAnswerService_DeleteAsync_UnitTests : QuizAnswerService_Base_UnitTests
    {
        [Fact]
        public async Task DeleteAsync_ValidId_NoSubmissions_ReturnsSuccess()
        {
            // Arrange
            var id = Guid.NewGuid();
            var quizAnswer = new QuizAnswer { Id = id };

            _quizAnswerRepositoryMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(quizAnswer);

            _userQuizAnswerRepositoryMock
                .Setup(r => r.GetQueryAsync())
                .ReturnsAsync(new List<UserQuizAnswer>().AsQueryable());

            _quizAnswerRepositoryMock
                .Setup(r => r.DeleteAsync(quizAnswer))
                .Returns(Task.CompletedTask);

            _unitOfWorkMock
                .Setup(u => u.SaveChangesAsync())
                .ReturnsAsync(1);

            // Act
            var result = await _quizAnswerService.DeleteAsync(id);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Quiz answer deleted successfully", result.Message);
        }

        [Fact]
        public async Task DeleteAsync_QuizAnswerHasSubmissions_ThrowsBadRequestException()
        {
            // Arrange
            var id = Guid.NewGuid();
            var quizAnswer = new QuizAnswer { Id = id };

            var userQuizAnswers = new List<UserQuizAnswer>
                {
                    new() { QuizAnswerId = id }
                }.AsQueryable();

            _quizAnswerRepositoryMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(quizAnswer);

            _userQuizAnswerRepositoryMock
                .Setup(r => r.GetQueryAsync())
                .ReturnsAsync(userQuizAnswers);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<BadRequestException>(() =>
                _quizAnswerService.DeleteAsync(id));

            Assert.Equal("Cannot delete a quiz answer that has submissions.", exception.Message);
        }


        [Fact]
        public async Task DeleteAsync_NonExistentId_ThrowsNotFoundException()
        {
            // Arrange
            var nonExistingId = Guid.NewGuid();

            _quizAnswerRepositoryMock
                .Setup(r => r.GetByIdAsync(nonExistingId))
                .ReturnsAsync((QuizAnswer)null);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<NotFoundException>(
                () => _quizAnswerService.DeleteAsync(nonExistingId)
            );

            Assert.Equal("Quiz answer not found", exception.Message);

            _quizAnswerRepositoryMock.Verify(
                r => r.GetByIdAsync(nonExistingId),
                Times.Once);

            _quizAnswerRepositoryMock.Verify(
                r => r.DeleteAsync(It.IsAny<QuizAnswer>()),
                Times.Never);

            _unitOfWorkMock.Verify(
                u => u.SaveChangesAsync(),
                Times.Never);
        }
    }
}