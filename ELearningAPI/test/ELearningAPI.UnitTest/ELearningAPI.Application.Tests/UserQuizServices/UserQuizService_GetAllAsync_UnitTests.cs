using AutoMapper;
using ELearningAPI.Application.DTOs.UserQuiz;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.UserQuizServices
{
    public class UserQuizService_GetAllAsync_UnitTests : UserQuizService_Base_UnitTests
    {
        [Fact]
        public async Task GetAllAsync_ReturnsAllUserQuizzes()
        {
            // Arrange
            var userId = Guid.NewGuid();
            _currentUserServiceMock.Setup(x => x.UserId).Returns(userId);
            _currentUserServiceMock.Setup(x => x.Roles).Returns(new[] { "User" });

            var userQuizzes = new List<UserQuiz>
            {
                new UserQuiz
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    QuizId = Guid.NewGuid(),
                    Score = 80,
                    CorrectAnswers = 8,
                    IsPassed = true,
                    StartedAt = DateTime.UtcNow.AddHours(-1),
                    CompletedAt = DateTime.UtcNow,
                    TimeSpentInSeconds = 3600
                },
                new UserQuiz
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    QuizId = Guid.NewGuid(),
                    Score = 60,
                    CorrectAnswers = 6,
                    IsPassed = false,
                    StartedAt = DateTime.UtcNow.AddDays(-1),
                    CompletedAt = DateTime.UtcNow.AddDays(-1).AddHours(1),
                    TimeSpentInSeconds = 3600
                }
            };

            var userQuizDtos = new List<UserQuizDto>
            {
                new UserQuizDto
                {
                    Id = userQuizzes[0].Id,
                    UserId = userQuizzes[0].UserId,
                    QuizId = userQuizzes[0].QuizId,
                    Score = userQuizzes[0].Score,
                    CorrectAnswers = userQuizzes[0].CorrectAnswers,
                    IsPassed = userQuizzes[0].IsPassed,
                    StartedAt = userQuizzes[0].StartedAt,
                    CompletedAt = userQuizzes[0].CompletedAt,
                    TimeSpentInSeconds = userQuizzes[0].TimeSpentInSeconds
                },
                new UserQuizDto
                {
                    Id = userQuizzes[1].Id,
                    UserId = userQuizzes[1].UserId,
                    QuizId = userQuizzes[1].QuizId,
                    Score = userQuizzes[1].Score,
                    CorrectAnswers = userQuizzes[1].CorrectAnswers,
                    IsPassed = userQuizzes[1].IsPassed,
                    StartedAt = userQuizzes[1].StartedAt,
                    CompletedAt = userQuizzes[1].CompletedAt,
                    TimeSpentInSeconds = userQuizzes[1].TimeSpentInSeconds
                }
            };

            var userQuizQueryable = userQuizzes.AsQueryable();
            _unitOfWorkMock.Setup(u => u.GetRepository<UserQuiz, Guid>().GetQueryAsync())
                .ReturnsAsync(userQuizQueryable);

            _mapperMock.Setup(m => m.Map<IEnumerable<UserQuizDto>>(It.IsAny<List<UserQuiz>>()))
                .Returns(userQuizDtos);

            // Act
            var result = await _userQuizService.GetAllAsync();

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(2, result.Data.Count());
            Assert.Contains(result.Data, dto => dto.Id == userQuizzes[0].Id);
            Assert.Contains(result.Data, dto => dto.Id == userQuizzes[1].Id);

            // Verify repository calls
            _unitOfWorkMock.Verify(u => u.GetRepository<UserQuiz, Guid>().GetQueryAsync(), Times.Once);
        }

        [Fact]
        public async Task GetAllAsync_WithQuizIdFilter_ReturnsFilteredUserQuizzes()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var quizId = Guid.NewGuid();
            var otherQuizId = Guid.NewGuid();

            _currentUserServiceMock.Setup(x => x.UserId).Returns(userId);
            _currentUserServiceMock.Setup(x => x.Roles).Returns(new[] { "User" });

            var userQuizzes = new List<UserQuiz>
    {
        new UserQuiz
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            QuizId = quizId,
            Score = 80,
            CorrectAnswers = 8,
            IsPassed = true,
            StartedAt = DateTime.UtcNow.AddHours(-1),
            CompletedAt = DateTime.UtcNow,
            TimeSpentInSeconds = 3600
        },
        new UserQuiz
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            QuizId = otherQuizId,
            Score = 60,
            CorrectAnswers = 6,
            IsPassed = false,
            StartedAt = DateTime.UtcNow.AddDays(-1),
            CompletedAt = DateTime.UtcNow.AddDays(-1).AddHours(1),
            TimeSpentInSeconds = 3600
        }
    };

            var userQuizQueryable = userQuizzes.AsQueryable();
            _unitOfWorkMock.Setup(u => u.GetRepository<UserQuiz, Guid>().GetQueryAsync())
                .ReturnsAsync(userQuizQueryable);

            // Mock the Quiz repository GetByIdAsync method
            var quiz = new Quiz { Id = quizId };
            _unitOfWorkMock.Setup(u => u.GetRepository<Quiz, Guid>().GetByIdAsync(quizId))
                .ReturnsAsync(quiz);

            _mapperMock.Setup(m => m.Map<IEnumerable<UserQuizDto>>(It.IsAny<List<UserQuiz>>()))
                .Returns<List<UserQuiz>>(uqs =>
                    uqs.Select(uq => new UserQuizDto
                    {
                        Id = uq.Id,
                        UserId = uq.UserId,
                        QuizId = uq.QuizId,
                        Score = uq.Score,
                        CorrectAnswers = uq.CorrectAnswers,
                        IsPassed = uq.IsPassed,
                        StartedAt = uq.StartedAt,
                        CompletedAt = uq.CompletedAt,
                        TimeSpentInSeconds = uq.TimeSpentInSeconds
                    }).ToList()
                );

            // Act
            var result = await _userQuizService.GetAllAsync(quizId: quizId);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Single(result.Data);
            Assert.Equal(quizId, result.Data.First().QuizId);

            // Verify repository calls
            _unitOfWorkMock.Verify(u => u.GetRepository<UserQuiz, Guid>().GetQueryAsync(), Times.Once);
            _unitOfWorkMock.Verify(u => u.GetRepository<Quiz, Guid>().GetByIdAsync(quizId), Times.Once);
        }

        [Fact]
        public async Task GetAllAsync_WithCompletedFilter_ReturnsOnlyCompletedQuizzes()
        {
            // Arrange
            var userId = Guid.NewGuid();
            _currentUserServiceMock.Setup(x => x.UserId).Returns(userId);
            _currentUserServiceMock.Setup(x => x.Roles).Returns(new[] { "User" });

            var userQuizzes = new List<UserQuiz>
            {
                new UserQuiz
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    QuizId = Guid.NewGuid(),
                    Score = 80,
                    CorrectAnswers = 8,
                    IsPassed = true,
                    StartedAt = DateTime.UtcNow.AddHours(-1),
                    CompletedAt = DateTime.UtcNow,
                    TimeSpentInSeconds = 3600
                },
                new UserQuiz
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    QuizId = Guid.NewGuid(),
                    Score = 0,
                    CorrectAnswers = 0,
                    IsPassed = false,
                    StartedAt = DateTime.UtcNow.AddMinutes(-30),
                    CompletedAt = null,
                    TimeSpentInSeconds = 0
                }
            };

            var userQuizQueryable = userQuizzes.AsQueryable();
            _unitOfWorkMock.Setup(u => u.GetRepository<UserQuiz, Guid>().GetQueryAsync())
                .ReturnsAsync(userQuizQueryable);

            _mapperMock.Setup(m => m.Map<IEnumerable<UserQuizDto>>(It.IsAny<List<UserQuiz>>()))
                .Returns<List<UserQuiz>>(uqs =>
                    uqs.Select(uq => new UserQuizDto
                    {
                        Id = uq.Id,
                        UserId = uq.UserId,
                        QuizId = uq.QuizId,
                        Score = uq.Score,
                        CorrectAnswers = uq.CorrectAnswers,
                        IsPassed = uq.IsPassed,
                        StartedAt = uq.StartedAt,
                        CompletedAt = uq.CompletedAt,
                        TimeSpentInSeconds = uq.TimeSpentInSeconds
                    }).ToList()
                );

            // Act
            var result = await _userQuizService.GetAllAsync(isCompleted: true);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Single(result.Data);
            Assert.NotNull(result.Data.First().CompletedAt);

            // Verify repository calls
            _unitOfWorkMock.Verify(u => u.GetRepository<UserQuiz, Guid>().GetQueryAsync(), Times.Once);
        }

        [Fact]
        public async Task GetAllAsync_WithPassedFilter_ReturnsOnlyPassedQuizzes()
        {
            // Arrange
            var userId = Guid.NewGuid();
            _currentUserServiceMock.Setup(x => x.UserId).Returns(userId);
            _currentUserServiceMock.Setup(x => x.Roles).Returns(new[] { "User" });

            var userQuizzes = new List<UserQuiz>
            {
                new UserQuiz
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    QuizId = Guid.NewGuid(),
                    Score = 80,
                    CorrectAnswers = 8,
                    IsPassed = true,
                    StartedAt = DateTime.UtcNow.AddHours(-1),
                    CompletedAt = DateTime.UtcNow,
                    TimeSpentInSeconds = 3600
                },
                new UserQuiz
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    QuizId = Guid.NewGuid(),
                    Score = 50,
                    CorrectAnswers = 5,
                    IsPassed = false,
                    StartedAt = DateTime.UtcNow.AddDays(-1),
                    CompletedAt = DateTime.UtcNow.AddDays(-1).AddHours(1),
                    TimeSpentInSeconds = 3600
                }
            };

            var userQuizQueryable = userQuizzes.AsQueryable();
            _unitOfWorkMock.Setup(u => u.GetRepository<UserQuiz, Guid>().GetQueryAsync())
                .ReturnsAsync(userQuizQueryable);

            _mapperMock.Setup(m => m.Map<IEnumerable<UserQuizDto>>(It.IsAny<List<UserQuiz>>()))
                .Returns<List<UserQuiz>>(uqs =>
                    uqs.Select(uq => new UserQuizDto
                    {
                        Id = uq.Id,
                        UserId = uq.UserId,
                        QuizId = uq.QuizId,
                        Score = uq.Score,
                        CorrectAnswers = uq.CorrectAnswers,
                        IsPassed = uq.IsPassed,
                        StartedAt = uq.StartedAt,
                        CompletedAt = uq.CompletedAt,
                        TimeSpentInSeconds = uq.TimeSpentInSeconds
                    }).ToList()
                );

            // Act
            var result = await _userQuizService.GetAllAsync(isPassed: true);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Single(result.Data);
            Assert.True(result.Data.First().IsPassed);

            // Verify repository calls
            _unitOfWorkMock.Verify(u => u.GetRepository<UserQuiz, Guid>().GetQueryAsync(), Times.Once);
        }

        [Fact]
        public async Task GetAllAsync_WithLatestAttemptFilter_ReturnsLatestAttemptPerQuiz()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var quizId = Guid.NewGuid();

            _currentUserServiceMock.Setup(x => x.UserId).Returns(userId);
            _currentUserServiceMock.Setup(x => x.Roles).Returns(new[] { "User" });

            var userQuizzes = new List<UserQuiz>
            {
                new UserQuiz
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    QuizId = quizId,
                    Score = 70,
                    CorrectAnswers = 7,
                    IsPassed = true,
                    StartedAt = DateTime.UtcNow.AddDays(-2),
                    CompletedAt = DateTime.UtcNow.AddDays(-2).AddHours(1),
                    TimeSpentInSeconds = 3600
                },
                new UserQuiz
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    QuizId = quizId,
                    Score = 80,
                    CorrectAnswers = 8,
                    IsPassed = true,
                    StartedAt = DateTime.UtcNow.AddDays(-1),
                    CompletedAt = DateTime.UtcNow.AddDays(-1).AddHours(1),
                    TimeSpentInSeconds = 3600
                },
                new UserQuiz
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    QuizId = Guid.NewGuid(),
                    Score = 60,
                    CorrectAnswers = 6,
                    IsPassed = true,
                    StartedAt = DateTime.UtcNow.AddHours(-2),
                    CompletedAt = DateTime.UtcNow.AddHours(-1),
                    TimeSpentInSeconds = 3600
                }
            };

            var userQuizQueryable = userQuizzes.AsQueryable();
            _unitOfWorkMock.Setup(u => u.GetRepository<UserQuiz, Guid>().GetQueryAsync())
                .ReturnsAsync(userQuizQueryable);

            _mapperMock.Setup(m => m.Map<IEnumerable<UserQuizDto>>(It.IsAny<List<UserQuiz>>()))
                .Returns<List<UserQuiz>>(uqs =>
                    uqs.Select(uq => new UserQuizDto
                    {
                        Id = uq.Id,
                        UserId = uq.UserId,
                        QuizId = uq.QuizId,
                        Score = uq.Score,
                        CorrectAnswers = uq.CorrectAnswers,
                        IsPassed = uq.IsPassed,
                        StartedAt = uq.StartedAt,
                        CompletedAt = uq.CompletedAt,
                        TimeSpentInSeconds = uq.TimeSpentInSeconds
                    }).ToList()
                );

            // Act
            var result = await _userQuizService.GetAllAsync(latestAttempt: true);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(2, result.Data.Count());

            var quizResult = result.Data.FirstOrDefault(q => q.QuizId == quizId);
            Assert.NotNull(quizResult);
            Assert.Equal(userQuizzes[1].Id, quizResult.Id); // The later attempt for this quiz

            // Verify repository calls
            _unitOfWorkMock.Verify(u => u.GetRepository<UserQuiz, Guid>().GetQueryAsync(), Times.Once);
        }

        [Fact]
        public async Task GetAllAsync_AdminUser_ReturnsAllUserQuizzes()
        {
            // Arrange
            var adminUserId = Guid.NewGuid();
            var otherUserId = Guid.NewGuid();

            _currentUserServiceMock.Setup(x => x.UserId).Returns(adminUserId);
            _currentUserServiceMock.Setup(x => x.Roles).Returns(new[] { "Admin" });

            var userQuizzes = new List<UserQuiz>
            {
                new UserQuiz
                {
                    Id = Guid.NewGuid(),
                    UserId = adminUserId,
                    QuizId = Guid.NewGuid(),
                    Score = 80,
                    CorrectAnswers = 8,
                    IsPassed = true,
                    StartedAt = DateTime.UtcNow.AddHours(-1),
                    CompletedAt = DateTime.UtcNow,
                    TimeSpentInSeconds = 3600
                },
                new UserQuiz
                {
                    Id = Guid.NewGuid(),
                    UserId = otherUserId,
                    QuizId = Guid.NewGuid(),
                    Score = 60,
                    CorrectAnswers = 6,
                    IsPassed = false,
                    StartedAt = DateTime.UtcNow.AddDays(-1),
                    CompletedAt = DateTime.UtcNow.AddDays(-1).AddHours(1),
                    TimeSpentInSeconds = 3600
                }
            };

            var userQuizDtos = new List<UserQuizDto>
            {
                new UserQuizDto
                {
                    Id = userQuizzes[0].Id,
                    UserId = userQuizzes[0].UserId,
                    QuizId = userQuizzes[0].QuizId,
                    Score = userQuizzes[0].Score,
                    CorrectAnswers = userQuizzes[0].CorrectAnswers,
                    IsPassed = userQuizzes[0].IsPassed,
                    StartedAt = userQuizzes[0].StartedAt,
                    CompletedAt = userQuizzes[0].CompletedAt,
                    TimeSpentInSeconds = userQuizzes[0].TimeSpentInSeconds
                },
                new UserQuizDto
                {
                    Id = userQuizzes[1].Id,
                    UserId = userQuizzes[1].UserId,
                    QuizId = userQuizzes[1].QuizId,
                    Score = userQuizzes[1].Score,
                    CorrectAnswers = userQuizzes[1].CorrectAnswers,
                    IsPassed = userQuizzes[1].IsPassed,
                    StartedAt = userQuizzes[1].StartedAt,
                    CompletedAt = userQuizzes[1].CompletedAt,
                    TimeSpentInSeconds = userQuizzes[1].TimeSpentInSeconds
                }
            };

            var userQuizQueryable = userQuizzes.AsQueryable();
            _unitOfWorkMock.Setup(u => u.GetRepository<UserQuiz, Guid>().GetQueryAsync())
                .ReturnsAsync(userQuizQueryable);

            _mapperMock.Setup(m => m.Map<IEnumerable<UserQuizDto>>(It.IsAny<List<UserQuiz>>()))
                .Returns(userQuizDtos);

            // Act
            var result = await _userQuizService.GetAllAsync();

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(2, result.Data.Count());
            Assert.Contains(result.Data, dto => dto.UserId == adminUserId);
            Assert.Contains(result.Data, dto => dto.UserId == otherUserId);

            // Verify repository calls
            _unitOfWorkMock.Verify(u => u.GetRepository<UserQuiz, Guid>().GetQueryAsync(), Times.Once);
        }

        [Fact]
        public async Task GetAllAsync_EmptyResult_ReturnsEmptyList()
        {
            // Arrange
            var userId = Guid.NewGuid();
            _currentUserServiceMock.Setup(x => x.UserId).Returns(userId);
            _currentUserServiceMock.Setup(x => x.Roles).Returns(new[] { "User" });

            var emptyUserQuizzes = new List<UserQuiz>();
            var emptyUserQuizDtos = new List<UserQuizDto>();

            var userQuizQueryable = emptyUserQuizzes.AsQueryable();
            _unitOfWorkMock.Setup(u => u.GetRepository<UserQuiz, Guid>().GetQueryAsync())
                .ReturnsAsync(userQuizQueryable);

            _mapperMock.Setup(m => m.Map<IEnumerable<UserQuizDto>>(It.IsAny<List<UserQuiz>>()))
                .Returns(emptyUserQuizDtos);

            // Act
            var result = await _userQuizService.GetAllAsync();

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Empty(result.Data);

            // Verify repository calls
            _unitOfWorkMock.Verify(u => u.GetRepository<UserQuiz, Guid>().GetQueryAsync(), Times.Once);
        }

        [Fact]
        public async Task GetAllAsync_UserNotAuthenticated_ThrowsNullReferenceException()
        {
            // Arrange
            _currentUserServiceMock.Setup(x => x.UserId).Returns((Guid?)null);

            // Act & Assert
            await Assert.ThrowsAsync<NullReferenceException>(() =>
                _userQuizService.GetAllAsync());
        }

        [Fact]
        public async Task GetAllAsync_WithMultipleFilters_ReturnsCorrectlyFilteredResults()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var quizId = Guid.NewGuid();
            var otherQuizId = Guid.NewGuid();

            _currentUserServiceMock.Setup(x => x.UserId).Returns(userId);
            _currentUserServiceMock.Setup(x => x.Roles).Returns(new[] { "User" });

            var userQuizzes = new List<UserQuiz>
    {
        new UserQuiz
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            QuizId = quizId,
            Score = 80,
            CorrectAnswers = 8,
            IsPassed = true,
            StartedAt = DateTime.UtcNow.AddHours(-1),
            CompletedAt = DateTime.UtcNow,
            TimeSpentInSeconds = 3600
        },
        new UserQuiz
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            QuizId = quizId,
            Score = 70,
            CorrectAnswers = 7,
            IsPassed = true,
            StartedAt = DateTime.UtcNow.AddDays(-2),
            CompletedAt = DateTime.UtcNow.AddDays(-2).AddHours(1),
            TimeSpentInSeconds = 3600
        },
        new UserQuiz
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            QuizId = otherQuizId,
            Score = 50,
            CorrectAnswers = 5,
            IsPassed = false,
            StartedAt = DateTime.UtcNow.AddDays(-1),
            CompletedAt = DateTime.UtcNow.AddDays(-1).AddHours(1),
            TimeSpentInSeconds = 3600
        }
    };

            var userQuizQueryable = userQuizzes.AsQueryable();
            _unitOfWorkMock.Setup(u => u.GetRepository<UserQuiz, Guid>().GetQueryAsync())
                .ReturnsAsync(userQuizQueryable);

            // Mock the Quiz repository GetByIdAsync method
            var quiz = new Quiz { Id = quizId };
            _unitOfWorkMock.Setup(u => u.GetRepository<Quiz, Guid>().GetByIdAsync(quizId))
                .ReturnsAsync(quiz);

            _mapperMock.Setup(m => m.Map<IEnumerable<UserQuizDto>>(It.IsAny<List<UserQuiz>>()))
                .Returns<List<UserQuiz>>(uqs =>
                    uqs.Select(uq => new UserQuizDto
                    {
                        Id = uq.Id,
                        UserId = uq.UserId,
                        QuizId = uq.QuizId,
                        Score = uq.Score,
                        CorrectAnswers = uq.CorrectAnswers,
                        IsPassed = uq.IsPassed,
                        StartedAt = uq.StartedAt,
                        CompletedAt = uq.CompletedAt,
                        TimeSpentInSeconds = uq.TimeSpentInSeconds
                    }).ToList()
                );

            // Act
            var result = await _userQuizService.GetAllAsync(
                quizId: quizId,
                isPassed: true,
                isCompleted: true,
                latestAttempt: true
            );

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Single(result.Data);
            var quizRes = result.Data.First();
            Assert.Equal(quizId, quizRes.QuizId);
            Assert.True(quizRes.IsPassed);
            Assert.NotNull(quizRes.CompletedAt);
            Assert.Equal(userQuizzes[0].Id, quizRes.Id); // Should be the latest attempt

            // Verify repository calls
            _unitOfWorkMock.Verify(u => u.GetRepository<UserQuiz, Guid>().GetQueryAsync(), Times.Once);
            _unitOfWorkMock.Verify(u => u.GetRepository<Quiz, Guid>().GetByIdAsync(quizId), Times.Once);
        }
    }
}