using ELearningAPI.Application.DTOs.UserQuiz;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Domain.Entities;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Xunit;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.UserQuizServices
{
    public class UserQuizService_GetByIdAsync_UnitTests : UserQuizService_Base_UnitTests
    {

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsUserQuizResult()
        {
            // Arrange
            var userQuizId = Guid.NewGuid();
            var quizId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            
            // Setup UserQuiz
            var userQuiz = new UserQuiz 
            { 
                Id = userQuizId,
                QuizId = quizId,
                UserId = userId,
                Score = 80,
                CorrectAnswers = 4,
                IsPassed = true,
                StartedAt = DateTime.UtcNow.AddMinutes(-10),
                CompletedAt = DateTime.UtcNow,
                TimeSpentInSeconds = 600
            };
            
            // Setup Quiz with questions
            var quiz = new Quiz
            {
                Id = quizId,
                TotalQuestion = 5,
                QuizQuestions = new List<QuizQuestion>
                {
                    new QuizQuestion
                    {
                        Id = Guid.NewGuid(),
                        QuizId = quizId,
                        Question = "Test question 1",
                        Points = 20
                    },
                    new QuizQuestion
                    {
                        Id = Guid.NewGuid(),
                        QuizId = quizId,
                        Question = "Test question 2",
                        Points = 20
                    }
                }
            };
            
            // Setup quiz answers
            var quizAnswers = new List<QuizAnswer>
            {
                new QuizAnswer
                {
                    Id = Guid.NewGuid(),
                    QuestionId = quiz.QuizQuestions.First().Id,
                    AnswerText = "Correct answer",
                    IsCorrect = true
                },
                new QuizAnswer
                {
                    Id = Guid.NewGuid(),
                    QuestionId = quiz.QuizQuestions.First().Id,
                    AnswerText = "Wrong answer",
                    IsCorrect = false
                }
            };
            
            // Setup user quiz answers
            var userQuizAnswers = new List<UserQuizAnswer>
            {
                new UserQuizAnswer
                {
                    Id = Guid.NewGuid(),
                    UserQuizId = userQuizId,
                    QuizAnswerId = quizAnswers.First().Id,
                    IsCorrect = true,
                    AnsweredAt = DateTime.UtcNow
                }
            };
            
            // Setup mocks
            _unitOfWorkMock.Setup(u => u.GetRepository<UserQuiz, Guid>().GetByIdAsync(userQuizId))
                .ReturnsAsync(userQuiz);
            
            _unitOfWorkMock.Setup(u => u.GetRepository<Quiz, Guid>().GetByIdAsync(quizId, It.IsAny<Expression<Func<Quiz, object>>>()))
                .ReturnsAsync(quiz);
            
            var quizAnswersQueryable = quizAnswers.AsQueryable();
            _unitOfWorkMock.Setup(u => u.GetRepository<QuizAnswer, Guid>().GetQueryAsync())
                .ReturnsAsync(quizAnswersQueryable);
                
            var userQuizAnswersQueryable = userQuizAnswers.AsQueryable();
            _unitOfWorkMock.Setup(u => u.GetRepository<UserQuizAnswer, Guid>().GetQueryAsync())
                .ReturnsAsync(userQuizAnswersQueryable);
            
            // Act
            var result = await _userQuizService.GetByIdAsync(userQuizId);
            
            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Equal(userQuizId, result.Data.UserQuizId);
            Assert.Equal(quizId, result.Data.QuizId);
            Assert.Equal(userId, result.Data.UserId);
            Assert.Equal(80, result.Data.Score);
            Assert.Equal(4, result.Data.CorrectAnswers);
            Assert.Equal(5, result.Data.TotalQuestions);
            Assert.True(result.Data.IsPassed);
            Assert.Equal(600, result.Data.TimeSpentInSeconds);
            Assert.Equal(2, result.Data.QuizQuestionResults.Count);
            
            // Verify repository calls
            _unitOfWorkMock.Verify(u => u.GetRepository<UserQuiz, Guid>().GetByIdAsync(userQuizId), Times.Once);
            _unitOfWorkMock.Verify(u => u.GetRepository<Quiz, Guid>().GetByIdAsync(quizId, It.IsAny<Expression<Func<Quiz, object>>>()), Times.Once);
            _unitOfWorkMock.Verify(u => u.GetRepository<QuizAnswer, Guid>().GetQueryAsync(), Times.Once);
            _unitOfWorkMock.Verify(u => u.GetRepository<UserQuizAnswer, Guid>().GetQueryAsync(), Times.Once);
        }

        [Fact]
        public async Task GetByIdAsync_UserQuizNotFound_ThrowsNotFoundException()
        {
            // Arrange
            var userQuizId = Guid.NewGuid();
            
            _unitOfWorkMock.Setup(u => u.GetRepository<UserQuiz, Guid>().GetByIdAsync(userQuizId))
                .ReturnsAsync((UserQuiz?)null);
            
            // Act & Assert
            var exception = await Assert.ThrowsAsync<NotFoundException>(() =>
                _userQuizService.GetByIdAsync(userQuizId)
            );
            
            Assert.Equal("User quiz not found", exception.Message);
            
            // Verify repository calls
            _unitOfWorkMock.Verify(u => u.GetRepository<UserQuiz, Guid>().GetByIdAsync(userQuizId), Times.Once);
        }

        [Fact]
        public async Task GetByIdAsync_QuizNotFound_ThrowsNotFoundException()
        {
            // Arrange
            var userQuizId = Guid.NewGuid();
            var quizId = Guid.NewGuid();
            
            var userQuiz = new UserQuiz 
            { 
                Id = userQuizId,
                QuizId = quizId,
                UserId = Guid.NewGuid()
            };
            
            _unitOfWorkMock.Setup(u => u.GetRepository<UserQuiz, Guid>().GetByIdAsync(userQuizId))
                .ReturnsAsync(userQuiz);
                
            _unitOfWorkMock.Setup(u => u.GetRepository<Quiz, Guid>().GetByIdAsync(quizId, It.IsAny<Expression<Func<Quiz, object>>>()))
                .ReturnsAsync((Quiz?)null);
            
            // Act & Assert
            var exception = await Assert.ThrowsAsync<NotFoundException>(() =>
                _userQuizService.GetByIdAsync(userQuizId)
            );
            
            Assert.Equal("Quiz not found", exception.Message);
            
            // Verify repository calls
            _unitOfWorkMock.Verify(u => u.GetRepository<UserQuiz, Guid>().GetByIdAsync(userQuizId), Times.Once);
            _unitOfWorkMock.Verify(u => u.GetRepository<Quiz, Guid>().GetByIdAsync(quizId, It.IsAny<Expression<Func<Quiz, object>>>()), Times.Once);
        }
    }
}