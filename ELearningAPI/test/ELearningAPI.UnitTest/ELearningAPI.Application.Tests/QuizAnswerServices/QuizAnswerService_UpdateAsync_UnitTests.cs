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
    public class QuizAnswerService_UpdateAsync_UnitTests : QuizAnswerService_Base_UnitTests
    {
        [Fact]
        public async Task UpdateAsync_ValidDataWithoutChangingCorrectStatus_ReturnsSuccess()
        {
            // Arrange
            var answerId = Guid.NewGuid();
            var questionId = Guid.NewGuid();

            var existingQuizAnswer = new QuizAnswer
            {
                Id = answerId,
                QuestionId = questionId,
                AnswerText = "Original Answer",
                IsCorrect = false
            };

            var updateDto = new UpdateQuizAnswerDto
            {
                Id = answerId,
                AnswerText = "Updated Answer",
                IsCorrect = false // Not changing the correct status
            };

            var updatedDto = new QuizAnswerDto
            {
                Id = answerId,
                QuestionId = questionId,
                AnswerText = "Updated Answer",
                IsCorrect = false
            };

            _quizAnswerRepositoryMock
                .Setup(r => r.GetByIdAsync(answerId))
                .ReturnsAsync(existingQuizAnswer);

            _mapperMock
                .Setup(m => m.Map(updateDto, existingQuizAnswer))
                .Callback<UpdateQuizAnswerDto, QuizAnswer>((dto, answer) =>
                {
                    answer.AnswerText = dto.AnswerText;
                    if (dto.IsCorrect.HasValue)
                        answer.IsCorrect = dto.IsCorrect.Value;
                });

            _quizAnswerRepositoryMock
                .Setup(r => r.UpdateAsync(It.IsAny<QuizAnswer>()))
                .Returns(Task.CompletedTask);

            _mapperMock
                .Setup(m => m.Map<QuizAnswerDto>(It.IsAny<QuizAnswer>()))
                .Returns(updatedDto);

            // Act
            var result = await _quizAnswerService.UpdateAsync(answerId, updateDto);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
            Assert.NotNull(result.Data);
            Assert.Equal(answerId, result.Data.Id);
            Assert.Equal("Updated Answer", result.Data.AnswerText);
            Assert.False(result.Data.IsCorrect);
            Assert.Contains("successfully", result.Message);

            // Verify method calls
            _quizAnswerRepositoryMock.Verify(r => r.GetByIdAsync(answerId), Times.Once);
            _mapperMock.Verify(m => m.Map(updateDto, existingQuizAnswer), Times.Once);
            _quizAnswerRepositoryMock.Verify(r => r.UpdateAsync(existingQuizAnswer), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
            _mapperMock.Verify(m => m.Map<QuizAnswerDto>(existingQuizAnswer), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ChangingFromIncorrectToCorrectWithNoExistingCorrectAnswer_ReturnsSuccess()
        {
            // Arrange
            var answerId = Guid.NewGuid();
            var questionId = Guid.NewGuid();

            var existingQuizAnswer = new QuizAnswer
            {
                Id = answerId,
                QuestionId = questionId,
                AnswerText = "Original Answer",
                IsCorrect = false
            };

            var updateDto = new UpdateQuizAnswerDto
            {
                Id = answerId,
                AnswerText = "Updated Correct Answer",
                IsCorrect = true // Changing to correct
            };

            var updatedDto = new QuizAnswerDto
            {
                Id = answerId,
                QuestionId = questionId,
                AnswerText = "Updated Correct Answer",
                IsCorrect = true
            };

            // Mock existing answers where none are correct for this question
            var existingAnswers = new[]
            {
                new QuizAnswer { Id = Guid.NewGuid(), QuestionId = questionId, IsCorrect = false },
                new QuizAnswer { Id = Guid.NewGuid(), QuestionId = questionId, IsCorrect = false }
            }.AsQueryable();

            _quizAnswerRepositoryMock
                .Setup(r => r.GetByIdAsync(answerId))
                .ReturnsAsync(existingQuizAnswer);

            _quizAnswerRepositoryMock
                .Setup(r => r.GetQueryAsync())
                .ReturnsAsync(existingAnswers);

            _mapperMock
                .Setup(m => m.Map(updateDto, existingQuizAnswer))
                .Callback<UpdateQuizAnswerDto, QuizAnswer>((dto, answer) =>
                {
                    answer.AnswerText = dto.AnswerText;
                    if (dto.IsCorrect.HasValue)
                        answer.IsCorrect = dto.IsCorrect.Value;
                });

            _quizAnswerRepositoryMock
                .Setup(r => r.UpdateAsync(It.IsAny<QuizAnswer>()))
                .Returns(Task.CompletedTask);

            _mapperMock
                .Setup(m => m.Map<QuizAnswerDto>(It.IsAny<QuizAnswer>()))
                .Returns(updatedDto);

            // Act
            var result = await _quizAnswerService.UpdateAsync(answerId, updateDto);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
            Assert.NotNull(result.Data);
            Assert.True(result.Data.IsCorrect);
            Assert.Contains("successfully", result.Message);

            // Verify method calls
            _quizAnswerRepositoryMock.Verify(r => r.GetByIdAsync(answerId), Times.Once);
            _quizAnswerRepositoryMock.Verify(r => r.GetQueryAsync(), Times.Once);
            _mapperMock.Verify(m => m.Map(updateDto, existingQuizAnswer), Times.Once);
            _quizAnswerRepositoryMock.Verify(r => r.UpdateAsync(existingQuizAnswer), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ChangingFromIncorrectToCorrectWhenCorrectAnswerExists_ThrowsBadRequestException()
        {
            // Arrange
            var answerId = Guid.NewGuid();
            var questionId = Guid.NewGuid();
            var existingCorrectAnswerId = Guid.NewGuid();

            var existingQuizAnswer = new QuizAnswer
            {
                Id = answerId,
                QuestionId = questionId,
                AnswerText = "Original Answer",
                IsCorrect = false
            };

            var updateDto = new UpdateQuizAnswerDto
            {
                Id = answerId,
                AnswerText = "Updated Answer Attempting to be Correct",
                IsCorrect = true // Trying to change to correct
            };

            // Mock existing answers where one is already correct for this question
            var existingAnswers = new[]
            {
                new QuizAnswer { Id = existingCorrectAnswerId, QuestionId = questionId, IsCorrect = true }, // Already correct
                new QuizAnswer { Id = answerId, QuestionId = questionId, IsCorrect = false } // Our answer
            }.AsQueryable();

            _quizAnswerRepositoryMock
                .Setup(r => r.GetByIdAsync(answerId))
                .ReturnsAsync(existingQuizAnswer);

            _quizAnswerRepositoryMock
                .Setup(r => r.GetQueryAsync())
                .ReturnsAsync(existingAnswers);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<BadRequestException>(
                () => _quizAnswerService.UpdateAsync(answerId, updateDto)
            );

            Assert.Equal("This question already has a correct answer.", exception.Message);

            // Verify that update operations were not called
            _quizAnswerRepositoryMock.Verify(r => r.GetByIdAsync(answerId), Times.Once);
            _quizAnswerRepositoryMock.Verify(r => r.GetQueryAsync(), Times.Once);
            _mapperMock.Verify(m => m.Map(It.IsAny<UpdateQuizAnswerDto>(), It.IsAny<QuizAnswer>()), Times.Never);
            _quizAnswerRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<QuizAnswer>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task UpdateAsync_ChangingFromCorrectToIncorrect_ReturnsSuccess()
        {
            // Arrange
            var answerId = Guid.NewGuid();
            var questionId = Guid.NewGuid();

            var existingQuizAnswer = new QuizAnswer
            {
                Id = answerId,
                QuestionId = questionId,
                AnswerText = "Original Correct Answer",
                IsCorrect = true
            };

            var updateDto = new UpdateQuizAnswerDto
            {
                Id = answerId,
                AnswerText = "Updated Incorrect Answer",
                IsCorrect = false // Changing from correct to incorrect
            };

            var updatedDto = new QuizAnswerDto
            {
                Id = answerId,
                QuestionId = questionId,
                AnswerText = "Updated Incorrect Answer",
                IsCorrect = false
            };

            _quizAnswerRepositoryMock
                .Setup(r => r.GetByIdAsync(answerId))
                .ReturnsAsync(existingQuizAnswer);

            _mapperMock
                .Setup(m => m.Map(updateDto, existingQuizAnswer))
                .Callback<UpdateQuizAnswerDto, QuizAnswer>((dto, answer) =>
                {
                    answer.AnswerText = dto.AnswerText;
                    if (dto.IsCorrect.HasValue)
                        answer.IsCorrect = dto.IsCorrect.Value;
                });

            _quizAnswerRepositoryMock
                .Setup(r => r.UpdateAsync(It.IsAny<QuizAnswer>()))
                .Returns(Task.CompletedTask);

            _mapperMock
                .Setup(m => m.Map<QuizAnswerDto>(It.IsAny<QuizAnswer>()))
                .Returns(updatedDto);

            // Act
            var result = await _quizAnswerService.UpdateAsync(answerId, updateDto);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
            Assert.NotNull(result.Data);
            Assert.False(result.Data.IsCorrect);
            Assert.Contains("successfully", result.Message);

            // Verify method calls (should not check for existing correct answers when changing from correct to incorrect)
            _quizAnswerRepositoryMock.Verify(r => r.GetByIdAsync(answerId), Times.Once);
            _quizAnswerRepositoryMock.Verify(r => r.GetQueryAsync(), Times.Never);
            _mapperMock.Verify(m => m.Map(updateDto, existingQuizAnswer), Times.Once);
            _quizAnswerRepositoryMock.Verify(r => r.UpdateAsync(existingQuizAnswer), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_NonExistentAnswer_ThrowsNotFoundException()
        {
            // Arrange
            var answerId = Guid.NewGuid();
            var updateDto = new UpdateQuizAnswerDto
            {
                Id = answerId,
                AnswerText = "Updated Answer",
                IsCorrect = true
            };

            _quizAnswerRepositoryMock
                .Setup(r => r.GetByIdAsync(answerId))
                .ReturnsAsync((QuizAnswer)null);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<NotFoundException>(
                () => _quizAnswerService.UpdateAsync(answerId, updateDto)
            );

            Assert.Equal("Quiz answer not found", exception.Message);

            // Verify that only GetByIdAsync was called
            _quizAnswerRepositoryMock.Verify(r => r.GetByIdAsync(answerId), Times.Once);
            _quizAnswerRepositoryMock.Verify(r => r.GetQueryAsync(), Times.Never);
            _quizAnswerRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<QuizAnswer>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task UpdateAsync_IdMismatch_ThrowsBadRequestException()
        {
            // Arrange
            var answerId = Guid.NewGuid();
            var differentId = Guid.NewGuid();

            var updateDto = new UpdateQuizAnswerDto
            {
                Id = differentId, // Different from the route ID
                AnswerText = "Updated Answer",
                IsCorrect = true
            };

            // Act & Assert
            var exception = await Assert.ThrowsAsync<BadRequestException>(
                () => _quizAnswerService.UpdateAsync(answerId, updateDto)
            );

            Assert.Equal("Id mismatch", exception.Message);

            // Verify that no repository methods were called
            _quizAnswerRepositoryMock.Verify(r => r.GetByIdAsync(It.IsAny<Guid>()), Times.Never);
            _quizAnswerRepositoryMock.Verify(r => r.GetQueryAsync(), Times.Never);
            _quizAnswerRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<QuizAnswer>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task UpdateAsync_NullDto_ThrowsNullReferenceException()
        {
            // Arrange
            var answerId = Guid.NewGuid();
            UpdateQuizAnswerDto updateDto = null;

            // Act & Assert
            // The service doesn't have null validation, so it will throw NullReferenceException when accessing dto.Id
            await Assert.ThrowsAsync<NullReferenceException>(
                () => _quizAnswerService.UpdateAsync(answerId, updateDto)
            );

            // Verify no repository methods were called
            _quizAnswerRepositoryMock.Verify(r => r.GetByIdAsync(It.IsAny<Guid>()), Times.Never);
            _quizAnswerRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<QuizAnswer>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task UpdateAsync_OnlyUpdatingAnswerText_ReturnsSuccess()
        {
            // Arrange
            var answerId = Guid.NewGuid();
            var questionId = Guid.NewGuid();

            var existingQuizAnswer = new QuizAnswer
            {
                Id = answerId,
                QuestionId = questionId,
                AnswerText = "Original Answer",
                IsCorrect = true
            };

            var updateDto = new UpdateQuizAnswerDto
            {
                Id = answerId,
                AnswerText = "Only Text Updated",
                IsCorrect = null // Not changing the correct status
            };

            var updatedDto = new QuizAnswerDto
            {
                Id = answerId,
                QuestionId = questionId,
                AnswerText = "Only Text Updated",
                IsCorrect = true
            };

            _quizAnswerRepositoryMock
                .Setup(r => r.GetByIdAsync(answerId))
                .ReturnsAsync(existingQuizAnswer);

            _mapperMock
                .Setup(m => m.Map(updateDto, existingQuizAnswer))
                .Callback<UpdateQuizAnswerDto, QuizAnswer>((dto, answer) =>
                {
                    answer.AnswerText = dto.AnswerText;
                    // IsCorrect should remain unchanged since dto.IsCorrect is null
                });

            _quizAnswerRepositoryMock
                .Setup(r => r.UpdateAsync(It.IsAny<QuizAnswer>()))
                .Returns(Task.CompletedTask);

            _mapperMock
                .Setup(m => m.Map<QuizAnswerDto>(It.IsAny<QuizAnswer>()))
                .Returns(updatedDto);

            // Act
            var result = await _quizAnswerService.UpdateAsync(answerId, updateDto);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
            Assert.NotNull(result.Data);
            Assert.Equal("Only Text Updated", result.Data.AnswerText);
            Assert.True(result.Data.IsCorrect); // Should remain true
            Assert.Contains("successfully", result.Message);

            // Verify that GetQueryAsync was not called since IsCorrect is null
            _quizAnswerRepositoryMock.Verify(r => r.GetByIdAsync(answerId), Times.Once);
            _quizAnswerRepositoryMock.Verify(r => r.GetQueryAsync(), Times.Never);
            _mapperMock.Verify(m => m.Map(updateDto, existingQuizAnswer), Times.Once);
            _quizAnswerRepositoryMock.Verify(r => r.UpdateAsync(existingQuizAnswer), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
        }
    }
}