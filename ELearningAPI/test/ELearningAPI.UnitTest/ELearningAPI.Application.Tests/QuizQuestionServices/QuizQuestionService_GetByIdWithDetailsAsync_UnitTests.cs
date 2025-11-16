using System.Linq.Expressions;
using ELearningAPI.Application.DTOs.QuizAnswer;
using ELearningAPI.Application.DTOs.QuizQuestion;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Domain.Entities;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.QuizQuestionServices
{
    public class QuizQuestionService_GetByIdWithDetailsAsync_UnitTests
        : QuizQuestionService_Base_UnitTests
    {
        public QuizQuestionService_GetByIdWithDetailsAsync_UnitTests() { }

        [Fact]
        public async Task GetByIdWithDetailsAsync_ExistingId_ReturnsQuizQuestionWithDetails()
        {
            // Arrange
            var id = Guid.NewGuid();
            var answer1Id = Guid.NewGuid();
            var answer2Id = Guid.NewGuid();
            
            var quizQuestion = new QuizQuestion
            {
                Id = id,
                Question = "Test Question",
                QuizAnswers = new List<QuizAnswer>
                {
                    new QuizAnswer
                    {
                        Id = answer1Id,
                        AnswerText = "Answer 1",
                        IsCorrect = true,
                    },
                    new QuizAnswer
                    {
                        Id = answer2Id,
                        AnswerText = "Answer 2",
                        IsCorrect = false,
                    },
                },
            };

            var quizQuestionDto = new QuizQuestionDto
            {
                Id = id,
                Question = "Test Question",
                QuizAnswers = new List<QuizAnswerDto>
                {
                    new QuizAnswerDto { Id = answer1Id, AnswerText = "Answer 1", IsCorrect = true },
                    new QuizAnswerDto { Id = answer2Id, AnswerText = "Answer 2", IsCorrect = false }
                }
            };

            _quizQuestionRepositoryMock
                .Setup(r => r.GetByIdAsync(id, It.IsAny<Expression<Func<QuizQuestion, object>>>()))
                .ReturnsAsync(quizQuestion);
            _mapperMock.Setup(m => m.Map<QuizQuestionDto>(quizQuestion)).Returns(quizQuestionDto);

            // Act
            var result = await _quizQuestionService.GetByIdWithDetailsAsync(id);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Equal("Test Question", result.Data.Question);
            
            // Verify answers are included
            Assert.NotNull(result.Data.QuizAnswers);
            Assert.Equal(2, result.Data.QuizAnswers.Count);
            Assert.Contains(result.Data.QuizAnswers, a => a.AnswerText == "Answer 1" && a.IsCorrect);
            Assert.Contains(result.Data.QuizAnswers, a => a.AnswerText == "Answer 2" && !a.IsCorrect);

            // Verify repository call
            _quizQuestionRepositoryMock.Verify(
                r => r.GetByIdAsync(id, It.IsAny<Expression<Func<QuizQuestion, object>>>()),
                Times.Once
            );
        }

        [Fact]
        public async Task GetByIdWithDetailsAsync_NotFound_ThrowsNotFoundException()
        {
            // Arrange
            var id = Guid.NewGuid();
            _quizQuestionRepositoryMock
                .Setup(r => r.GetByIdAsync(id, It.IsAny<Expression<Func<QuizQuestion, object>>>()))
                .ReturnsAsync((QuizQuestion?)null);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<NotFoundException>(() =>
                _quizQuestionService.GetByIdWithDetailsAsync(id)
            );
            Assert.Equal("Quiz question not found.", exception.Message);

            // Verify repository call
            _quizQuestionRepositoryMock.Verify(
                r => r.GetByIdAsync(id, It.IsAny<Expression<Func<QuizQuestion, object>>>()),
                Times.Once
            );
        }
    }
}