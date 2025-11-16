using AutoMapper;
using ELearningAPI.Application.DTOs.QuizAnswer;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Response;
using ELearningAPI.Application.Services;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Moq;
using System;
using System.Linq.Expressions;
using System.Net;
using System.Threading.Tasks;
using Xunit;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.QuizAnswerServices
{
    public class QuizAnswerService_GetByIdAsync_UnitTests : QuizAnswerService_Base_UnitTests
    {
        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsQuizAnswer()
        {
            // Arrange
            var answerId = Guid.NewGuid();
            var questionId = Guid.NewGuid();

            var quizAnswer = new QuizAnswer
            {
                Id = answerId,
                QuestionId = questionId,
                AnswerText = "Test Answer",
                IsCorrect = true
            };

            var expectedDto = new QuizAnswerDto
            {
                Id = answerId,
                QuestionId = questionId,
                AnswerText = "Test Answer",
                IsCorrect = true
            };

            _quizAnswerRepositoryMock
    .Setup(r => r.GetByIdAsync(answerId))
    .ReturnsAsync(quizAnswer);
            _quizAnswerRepositoryMock
    .Setup(r => r.GetByIdAsync(answerId, It.IsAny<Expression<Func<QuizAnswer, object>>>()))
    .ReturnsAsync(quizAnswer);


            _mapperMock
                .Setup(m => m.Map<QuizAnswerDto>(It.IsAny<QuizAnswer>()))
                .Returns(expectedDto);

            // Act
            var result = await _quizAnswerService.GetByIdAsync(answerId);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
            Assert.NotNull(result.Data);
            Assert.Equal(answerId, result.Data.Id);
            Assert.Equal(questionId, result.Data.QuestionId);
            Assert.Equal("Test Answer", result.Data.AnswerText);
            Assert.True(result.Data.IsCorrect);


            _quizAnswerRepositoryMock.Verify(
    r => r.GetByIdAsync(answerId),
    Times.Once);
        }

        [Fact]
        public async Task GetByIdAsync_NonExistingId_ThrowsNotFoundException()
        {
            // Arrange
            var nonExistingId = Guid.NewGuid();

            _quizAnswerRepositoryMock
                .Setup(r => r.GetByIdAsync(nonExistingId))
                .ReturnsAsync((QuizAnswer)null);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<NotFoundException>(
                () => _quizAnswerService.GetByIdAsync(nonExistingId)
            );

            Assert.Equal("Quiz answer not found.", exception.Message);

            _quizAnswerRepositoryMock.Verify(
                r => r.GetByIdAsync(nonExistingId),
                Times.Once
            );
        }
    }
}