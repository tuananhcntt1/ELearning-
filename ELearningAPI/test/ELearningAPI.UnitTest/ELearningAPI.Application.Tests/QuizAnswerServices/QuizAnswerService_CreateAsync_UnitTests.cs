using AutoMapper;
using ELearningAPI.Application.DTOs.QuizAnswer;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Domain.Entities;
using Moq;
using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Xunit;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.QuizAnswerServices
{
    public class QuizAnswerService_CreateAsync_UnitTests : QuizAnswerService_Base_UnitTests
    {
        [Fact]
        public async Task CreateAsync_ValidIncorrectAnswer_ReturnsCreatedQuizAnswer()
        {
            // Arrange
            var questionId = Guid.NewGuid();
            var answerId = Guid.NewGuid();
            var dto = new CreateQuizAnswerDto
            {
                QuestionId = questionId,
                AnswerText = "Test Incorrect Answer",
                IsCorrect = false
            };

            var quizAnswer = new QuizAnswer
            {
                Id = answerId,
                QuestionId = questionId,
                AnswerText = "Test Incorrect Answer",
                IsCorrect = false
            };

            var returnDto = new QuizAnswerDto
            {
                Id = answerId,
                QuestionId = questionId,
                AnswerText = "Test Incorrect Answer",
                IsCorrect = false
            };

            // NOTE: Since IsCorrect = false, GetQueryAsync should NOT be called
            // Remove the setup for GetQueryAsync when IsCorrect = false

            _mapperMock
                .Setup(m => m.Map<QuizAnswer>(dto))
                .Returns(quizAnswer);

            _quizAnswerRepositoryMock
                .Setup(r => r.AddAsync(It.IsAny<QuizAnswer>()))
                .Returns(Task.CompletedTask);

            _mapperMock
                .Setup(m => m.Map<QuizAnswerDto>(quizAnswer))
                .Returns(returnDto);

            // Act
            var result = await _quizAnswerService.CreateAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
            Assert.NotNull(result.Data);
            Assert.Equal(answerId, result.Data.Id);
            Assert.Equal(questionId, result.Data.QuestionId);
            Assert.Equal("Test Incorrect Answer", result.Data.AnswerText);
            Assert.False(result.Data.IsCorrect);
            Assert.Contains("successfully", result.Message);

            // Verify method calls - GetQueryAsync should NOT be called for incorrect answers
            _quizAnswerRepositoryMock.Verify(r => r.GetQueryAsync(), Times.Never);
            _mapperMock.Verify(m => m.Map<QuizAnswer>(dto), Times.Once);
            _quizAnswerRepositoryMock.Verify(r => r.AddAsync(quizAnswer), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
            _mapperMock.Verify(m => m.Map<QuizAnswerDto>(quizAnswer), Times.Once);
        }

        [Fact]
        public async Task CreateAsync_ValidCorrectAnswerWithNoExistingCorrectAnswer_ReturnsCreatedQuizAnswer()
        {
            // Arrange
            var questionId = Guid.NewGuid();
            var answerId = Guid.NewGuid();
            var dto = new CreateQuizAnswerDto
            {
                QuestionId = questionId,
                AnswerText = "Test Correct Answer",
                IsCorrect = true
            };

            var quizAnswer = new QuizAnswer
            {
                Id = answerId,
                QuestionId = questionId,
                AnswerText = "Test Correct Answer",
                IsCorrect = true
            };

            var returnDto = new QuizAnswerDto
            {
                Id = answerId,
                QuestionId = questionId,
                AnswerText = "Test Correct Answer",
                IsCorrect = true
            };

            // Existing answers for this question, but none are correct
            var existingAnswers = new[]
            {
                new QuizAnswer { Id = Guid.NewGuid(), QuestionId = questionId, IsCorrect = false },
                new QuizAnswer { Id = Guid.NewGuid(), QuestionId = questionId, IsCorrect = false }
            }.AsQueryable();

            _quizAnswerRepositoryMock
                .Setup(r => r.GetQueryAsync())
                .ReturnsAsync(existingAnswers);

            _mapperMock
                .Setup(m => m.Map<QuizAnswer>(dto))
                .Returns(quizAnswer);

            _quizAnswerRepositoryMock
                .Setup(r => r.AddAsync(It.IsAny<QuizAnswer>()))
                .Returns(Task.CompletedTask);

            _mapperMock
                .Setup(m => m.Map<QuizAnswerDto>(quizAnswer))
                .Returns(returnDto);

            // Act
            var result = await _quizAnswerService.CreateAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
            Assert.NotNull(result.Data);
            Assert.Equal(answerId, result.Data.Id);
            Assert.Equal(questionId, result.Data.QuestionId);
            Assert.Equal("Test Correct Answer", result.Data.AnswerText);
            Assert.True(result.Data.IsCorrect);
            Assert.Contains("successfully", result.Message);

            // Verify method calls - GetQueryAsync SHOULD be called for correct answers
            _quizAnswerRepositoryMock.Verify(r => r.GetQueryAsync(), Times.Once);
            _mapperMock.Verify(m => m.Map<QuizAnswer>(dto), Times.Once);
            _quizAnswerRepositoryMock.Verify(r => r.AddAsync(quizAnswer), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
            _mapperMock.Verify(m => m.Map<QuizAnswerDto>(quizAnswer), Times.Once);
        }

        [Fact]
        public async Task CreateAsync_CorrectAnswerWhenCorrectAnswerAlreadyExists_ThrowsBadRequestException()
        {
            // Arrange
            var questionId = Guid.NewGuid();
            var dto = new CreateQuizAnswerDto
            {
                QuestionId = questionId,
                AnswerText = "Another Correct Answer",
                IsCorrect = true
            };

            // Existing answers including one that is already correct
            var existingAnswers = new[]
            {
                new QuizAnswer { Id = Guid.NewGuid(), QuestionId = questionId, IsCorrect = true }, // Already has correct answer
                new QuizAnswer { Id = Guid.NewGuid(), QuestionId = questionId, IsCorrect = false }
            }.AsQueryable();

            _quizAnswerRepositoryMock
                .Setup(r => r.GetQueryAsync())
                .ReturnsAsync(existingAnswers);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<BadRequestException>(
                () => _quizAnswerService.CreateAsync(dto)
            );

            Assert.Equal("This question already has a correct answer.", exception.Message);

            // Verify that only the query was called, not the create operations
            _quizAnswerRepositoryMock.Verify(r => r.GetQueryAsync(), Times.Once);
            _mapperMock.Verify(m => m.Map<QuizAnswer>(It.IsAny<CreateQuizAnswerDto>()), Times.Never);
            _quizAnswerRepositoryMock.Verify(r => r.AddAsync(It.IsAny<QuizAnswer>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task CreateAsync_CorrectAnswerForDifferentQuestion_Success()
        {
            // Arrange
            var questionId = Guid.NewGuid();
            var otherQuestionId = Guid.NewGuid();
            var answerId = Guid.NewGuid();
            
            var dto = new CreateQuizAnswerDto
            {
                QuestionId = questionId,
                AnswerText = "Correct Answer for This Question",
                IsCorrect = true
            };

            var quizAnswer = new QuizAnswer
            {
                Id = answerId,
                QuestionId = questionId,
                AnswerText = "Correct Answer for This Question",
                IsCorrect = true
            };

            var returnDto = new QuizAnswerDto
            {
                Id = answerId,
                QuestionId = questionId,
                AnswerText = "Correct Answer for This Question",
                IsCorrect = true
            };

            // Existing answers where the correct answer is for a different question
            var existingAnswers = new[]
            {
                new QuizAnswer { Id = Guid.NewGuid(), QuestionId = otherQuestionId, IsCorrect = true }, // Correct answer for different question
                new QuizAnswer { Id = Guid.NewGuid(), QuestionId = questionId, IsCorrect = false } // No correct answer for our question
            }.AsQueryable();

            _quizAnswerRepositoryMock
                .Setup(r => r.GetQueryAsync())
                .ReturnsAsync(existingAnswers);

            _mapperMock
                .Setup(m => m.Map<QuizAnswer>(dto))
                .Returns(quizAnswer);

            _quizAnswerRepositoryMock
                .Setup(r => r.AddAsync(It.IsAny<QuizAnswer>()))
                .Returns(Task.CompletedTask);

            _mapperMock
                .Setup(m => m.Map<QuizAnswerDto>(quizAnswer))
                .Returns(returnDto);

            // Act
            var result = await _quizAnswerService.CreateAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
            Assert.NotNull(result.Data);
            Assert.True(result.Data.IsCorrect);

            // Verify method calls
            _quizAnswerRepositoryMock.Verify(r => r.GetQueryAsync(), Times.Once);
            _mapperMock.Verify(m => m.Map<QuizAnswer>(dto), Times.Once);
            _quizAnswerRepositoryMock.Verify(r => r.AddAsync(quizAnswer), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task CreateAsync_NullDto_ThrowsNullReferenceException()
        {
            // Arrange
            CreateQuizAnswerDto dto = null;

            // Act & Assert
            // The service doesn't have null validation, so it will throw NullReferenceException when accessing dto.IsCorrect
            await Assert.ThrowsAsync<NullReferenceException>(
                () => _quizAnswerService.CreateAsync(dto)
            );

            // Verify no repository methods were called
            _quizAnswerRepositoryMock.Verify(r => r.GetQueryAsync(), Times.Never);
            _quizAnswerRepositoryMock.Verify(r => r.AddAsync(It.IsAny<QuizAnswer>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Never);
        }
    }
}