using System;
using System.Linq.Expressions;
using ELearningAPI.Application.DTOs.QuizQuestion;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Domain.Entities;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.QuizQuestionServices
{
    public class QuizQuestionService_CreateAsync_UnitTests : QuizQuestionService_Base_UnitTests
    {
        public QuizQuestionService_CreateAsync_UnitTests() { }

        [Fact]
        public async Task CreateAsync_ValidDto_ReturnsCreatedQuestion()
        {
            // Arrange
            var quizId = Guid.NewGuid();
            var questionId = Guid.NewGuid();
            var dto = new CreateQuizQuestionDto { QuizId = quizId, Question = "Test Question" };
            var quiz = new Quiz { Id = quizId };
            var quizQuestion = new QuizQuestion
            {
                Id = questionId,
                QuizId = quizId,
                Question = "Test Question",
            };
            var returnDto = new QuizQuestionDto { Id = questionId, Question = "Test Question" };

            _quizRepositoryMock.Setup(r => r.GetByIdAsync(quizId)).ReturnsAsync(quiz);
            _mapperMock.Setup(m => m.Map<QuizQuestion>(dto)).Returns(quizQuestion);
            _quizQuestionRepositoryMock
                .Setup(r => r.AddAsync(quizQuestion))
                .Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).Returns(Task.FromResult(1));

            // Mock for GetByIdWithDetailsAsync which is called after creation
            _quizQuestionRepositoryMock
                .Setup(r =>
                    r.GetByIdAsync(questionId, It.IsAny<Expression<Func<QuizQuestion, object>>>())
                )
                .ReturnsAsync(quizQuestion);
            _mapperMock.Setup(m => m.Map<QuizQuestionDto>(quizQuestion)).Returns(returnDto);

            // Act
            var result = await _quizQuestionService.CreateAsync(dto);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Equal("Test Question", result.Data.Question);
            Assert.Equal("Quiz question created successfully", result.Message);

            // Verify repository calls
            _quizRepositoryMock.Verify(r => r.GetByIdAsync(quizId), Times.Once);
            _quizQuestionRepositoryMock.Verify(r => r.AddAsync(quizQuestion), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task CreateAsync_QuizNotFound_ThrowsNotFoundException()
        {
            // Arrange
            var quizId = Guid.NewGuid();
            var dto = new CreateQuizQuestionDto { QuizId = quizId };

            _quizRepositoryMock.Setup(r => r.GetByIdAsync(quizId)).ReturnsAsync((Quiz?)null);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<NotFoundException>(() =>
                _quizQuestionService.CreateAsync(dto)
            );
            Assert.Equal("Quiz not found.", exception.Message);

            // Verify repository calls
            _quizRepositoryMock.Verify(r => r.GetByIdAsync(quizId), Times.Once);
            _quizQuestionRepositoryMock.Verify(
                r => r.AddAsync(It.IsAny<QuizQuestion>()),
                Times.Never
            );
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Never);
        }
    }
}
