using ELearningAPI.Application.DTOs.QuizQuestion;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Domain.Entities;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.QuizQuestionServices
{
    public class QuizQuestionService_GetByIdAsync_UnitTests : QuizQuestionService_Base_UnitTests
    {
        public QuizQuestionService_GetByIdAsync_UnitTests() { }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsQuizQuestion()
        {
            // Arrange
            var id = Guid.NewGuid();
            var quizQuestion = new QuizQuestion { Id = id, Question = "Test Question" };
            var quizQuestionDto = new QuizQuestionDto { Id = id, Question = "Test Question" };

            _quizQuestionRepositoryMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(quizQuestion);
            _mapperMock.Setup(m => m.Map<QuizQuestionDto>(quizQuestion)).Returns(quizQuestionDto);

            // Act
            var result = await _quizQuestionService.GetByIdAsync(id);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Equal("Test Question", result.Data.Question);

            // Verify repository calls
            _quizQuestionRepositoryMock.Verify(r => r.GetByIdAsync(id), Times.Once);
        }

        [Fact]
        public async Task GetByIdAsync_NotFound_ThrowsNotFoundException()
        {
            // Arrange
            var id = Guid.NewGuid();
            _quizQuestionRepositoryMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync((QuizQuestion?)null);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<NotFoundException>(() =>
                _quizQuestionService.GetByIdAsync(id)
            );
            Assert.Equal("Quiz question not found.", exception.Message);

            // Verify repository calls
            _quizQuestionRepositoryMock.Verify(r => r.GetByIdAsync(id), Times.Once);
        }
    }
}
