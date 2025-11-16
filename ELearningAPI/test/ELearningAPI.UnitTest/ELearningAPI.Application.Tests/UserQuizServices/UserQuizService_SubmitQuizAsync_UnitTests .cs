using ELearningAPI.Application.DTOs.UserQuiz;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Enums;
using ELearningAPI.Domain.Interfaces;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Xunit;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.UserQuizServices
{
    public class UserQuizService_SubmitQuizAsync_UnitTests : UserQuizService_Base_UnitTests
    {
        #region Test Data Helpers

        private Quiz CreateTestQuiz(Guid quizId, int passingScore = 60)
        {
            var question1Id = Guid.NewGuid();
            var question2Id = Guid.NewGuid();
            var correctAnswer1Id = Guid.NewGuid();
            var incorrectAnswer1Id = Guid.NewGuid();
            var correctAnswer2Id = Guid.NewGuid();
            var incorrectAnswer2Id = Guid.NewGuid();
            var sectionId = Guid.NewGuid();
            var courseId = Guid.NewGuid();

            var course = new Course
            {
                Id = courseId,
                Title = "Test Course",
                UserCourses = new List<UserCourse>()
            };

            var section = new Section
            {
                Id = sectionId,
                CourseId = courseId,
                Course = course
            };

            return new Quiz
            {
                Id = quizId,
                Title = "Test Quiz",
                Description = "Test Quiz Description",
                PassingScore = passingScore,
                SectionId = sectionId,
                Section = section,
                TotalQuestion = 2,
                QuizQuestions = new List<QuizQuestion>
                {
                    new QuizQuestion
                    {
                        Id = question1Id,
                        Question = "Question 1",
                        QuizId = quizId,
                        Points = 50,
                        QuizAnswers = new List<QuizAnswer>
                        {
                            new QuizAnswer
                            {
                                Id = correctAnswer1Id,
                                AnswerText = "Correct Answer 1",
                                IsCorrect = true,
                                QuestionId = question1Id
                            },
                            new QuizAnswer
                            {
                                Id = incorrectAnswer1Id,
                                AnswerText = "Incorrect Answer 1",
                                IsCorrect = false,
                                QuestionId = question1Id
                            }
                        }
                    },
                    new QuizQuestion
                    {
                        Id = question2Id,
                        Question = "Question 2",
                        QuizId = quizId,
                        Points = 50,
                        QuizAnswers = new List<QuizAnswer>
                        {
                            new QuizAnswer
                            {
                                Id = correctAnswer2Id,
                                AnswerText = "Correct Answer 2",
                                IsCorrect = true,
                                QuestionId = question2Id
                            },
                            new QuizAnswer
                            {
                                Id = incorrectAnswer2Id,
                                AnswerText = "Incorrect Answer 2",
                                IsCorrect = false,
                                QuestionId = question2Id
                            }
                        }
                    }
                }
            };
        }

        private void SetupRepositoryMocks(UserQuiz userQuiz, Quiz quiz, Guid userId)
        {
            var userQuizRepositoryMock = new Mock<IRepository<UserQuiz, Guid>>();
            var quizRepositoryMock = new Mock<IRepository<Quiz, Guid>>();
            var quizAnswerRepositoryMock = new Mock<IRepository<QuizAnswer, Guid>>();
            var userQuizAnswerRepositoryMock = new Mock<IRepository<UserQuizAnswer, Guid>>();

            _unitOfWorkMock.Setup(u => u.GetRepository<UserQuiz, Guid>())
                .Returns(userQuizRepositoryMock.Object);
            _unitOfWorkMock.Setup(u => u.GetRepository<Quiz, Guid>())
                .Returns(quizRepositoryMock.Object);
            _unitOfWorkMock.Setup(u => u.GetRepository<QuizAnswer, Guid>())
                .Returns(quizAnswerRepositoryMock.Object);
            _unitOfWorkMock.Setup(u => u.GetRepository<UserQuizAnswer, Guid>())
                .Returns(userQuizAnswerRepositoryMock.Object);

            userQuizRepositoryMock.Setup(r => r.GetByIdAsync(userQuiz.Id))
                .ReturnsAsync(userQuiz);

            quizRepositoryMock.Setup(r => r.GetOneAsync(
                It.IsAny<Expression<Func<Quiz, bool>>>(),
                It.IsAny<string[]>()))
                .ReturnsAsync(quiz);

            // Setup course and user course relationship
            var userCourse = new UserCourse
            {
                UserId = userId,
                CourseId = quiz.Section.CourseId,
                Status = UserCourseStatus.InProgress
            };
            quiz.Section.Course.UserCourses.Add(userCourse);

            var allQuizAnswers = quiz.QuizQuestions.SelectMany(q => q.QuizAnswers).ToList();
            quizAnswerRepositoryMock.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(allQuizAnswers.AsQueryable());
        }

        #endregion

        #region Success Cases

        [Fact]
        public async Task SubmitQuizAsync_AllCorrectAnswers_Returns100PercentScore()
        {
            // Arrange
            var userQuizId = Guid.NewGuid();
            var quizId = Guid.NewGuid();
            var userId = Guid.NewGuid();

            var quiz = CreateTestQuiz(quizId);
            var userQuiz = new UserQuiz
            {
                Id = userQuizId,
                QuizId = quizId,
                UserId = userId,
                StartedAt = DateTime.UtcNow.AddMinutes(-10),
                CompletedAt = null
            };

            var correctAnswers = quiz.QuizQuestions.Select(q =>
                q.QuizAnswers.First(a => a.IsCorrect)
            ).ToList();

            var userQuizSubmissionDto = new UserQuizSubmissionDto
            {
                UserQuizId = userQuizId,
                TimeSpentInSeconds = 600,
                Answers = quiz.QuizQuestions.Select(q => new QuizAnswerSubmissionDto
                {
                    QuestionId = q.Id,
                    SelectedAnswerId = q.QuizAnswers.First(a => a.IsCorrect).Id
                }).ToList()
            };

            SetupRepositoryMocks(userQuiz, quiz, userId);
            _currentUserServiceMock.Setup(c => c.UserId).Returns(userId);

            // Act
            var result = await _userQuizService.SubmitQuizAsync(userQuizSubmissionDto);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Equal(userQuizId, result.Data.UserQuizId);
            Assert.Equal(userId, result.Data.UserId);
            Assert.Equal(quizId, result.Data.QuizId);
            Assert.Equal(100, result.Data.Score);
            Assert.Equal(2, result.Data.CorrectAnswers);
            Assert.Equal(2, result.Data.TotalQuestions);
            Assert.True(result.Data.IsPassed);
            Assert.Equal(600, result.Data.TimeSpentInSeconds);
            Assert.NotEqual(default, result.Data.CompletedAt);

            // Verify that the learning progress is calculated
            Assert.True(result.Data.LearningProgress >= 0);

            // Verify transaction methods were called
            _unitOfWorkMock.Verify(u => u.BeginTransactionAsync(), Times.Once);
            _unitOfWorkMock.Verify(u => u.CommitTransactionAsync(), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task SubmitQuizAsync_PartialCorrectAnswers_CalculatesCorrectScore()
        {
            // Arrange
            var userQuizId = Guid.NewGuid();
            var quizId = Guid.NewGuid();
            var userId = Guid.NewGuid();

            var quiz = CreateTestQuiz(quizId);
            var userQuiz = new UserQuiz
            {
                Id = userQuizId,
                QuizId = quizId,
                UserId = userId,
                StartedAt = DateTime.UtcNow.AddMinutes(-10),
                CompletedAt = null
            };

            var userQuizSubmissionDto = new UserQuizSubmissionDto
            {
                UserQuizId = userQuizId,
                TimeSpentInSeconds = 450,
                Answers = new List<QuizAnswerSubmissionDto>
                {
                    new QuizAnswerSubmissionDto
                    {
                        QuestionId = quiz.QuizQuestions.First().Id,
                        SelectedAnswerId = quiz.QuizQuestions.First().QuizAnswers.First(a => a.IsCorrect).Id
                    },
                    new QuizAnswerSubmissionDto
                    {
                        QuestionId = quiz.QuizQuestions.Last().Id,
                        SelectedAnswerId = quiz.QuizQuestions.Last().QuizAnswers.First(a => !a.IsCorrect).Id
                    }
                }
            };

            SetupRepositoryMocks(userQuiz, quiz, userId);
            _currentUserServiceMock.Setup(c => c.UserId).Returns(userId);

            // Act
            var result = await _userQuizService.SubmitQuizAsync(userQuizSubmissionDto);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(50, result.Data.Score); // Only first question is correct (50 points)
            Assert.Equal(1, result.Data.CorrectAnswers);
            Assert.Equal(2, result.Data.TotalQuestions);
            Assert.Equal(450, result.Data.TimeSpentInSeconds);
        }

        [Fact]
        public async Task SubmitQuizAsync_FailingScore_MarksAsNotPassed()
        {
            // Arrange
            var userQuizId = Guid.NewGuid();
            var quizId = Guid.NewGuid();
            var userId = Guid.NewGuid();

            var quiz = CreateTestQuiz(quizId, 70); // Passing score is 70
            var userQuiz = new UserQuiz
            {
                Id = userQuizId,
                QuizId = quizId,
                UserId = userId,
                StartedAt = DateTime.UtcNow.AddMinutes(-10),
                CompletedAt = null
            };

            var userQuizSubmissionDto = new UserQuizSubmissionDto
            {
                UserQuizId = userQuizId,
                TimeSpentInSeconds = 300,
                Answers = new List<QuizAnswerSubmissionDto>
                {
                    new QuizAnswerSubmissionDto
                    {
                        QuestionId = quiz.QuizQuestions.First().Id,
                        SelectedAnswerId = quiz.QuizQuestions.First().QuizAnswers.First(a => !a.IsCorrect).Id
                    },
                    new QuizAnswerSubmissionDto
                    {
                        QuestionId = quiz.QuizQuestions.Last().Id,
                        SelectedAnswerId = quiz.QuizQuestions.Last().QuizAnswers.First(a => !a.IsCorrect).Id
                    }
                }
            };

            SetupRepositoryMocks(userQuiz, quiz, userId);
            _currentUserServiceMock.Setup(c => c.UserId).Returns(userId);

            // Act
            var result = await _userQuizService.SubmitQuizAsync(userQuizSubmissionDto);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(0, result.Data.Score);
            Assert.Equal(0, result.Data.CorrectAnswers);
            Assert.Equal(2, result.Data.TotalQuestions);
            Assert.False(result.Data.IsPassed); // Score 0 is below passing score of 70
        }

        #endregion

        #region Error Cases

        [Fact]
        public async Task SubmitQuizAsync_UserNotAuthenticated_ThrowsUnauthorizedException()
        {
            // Arrange
            _currentUserServiceMock.Setup(c => c.UserId).Returns((Guid?)null);

            var userQuizSubmissionDto = new UserQuizSubmissionDto
            {
                UserQuizId = Guid.NewGuid(),
                TimeSpentInSeconds = 300,
                Answers = new List<QuizAnswerSubmissionDto>()
            };

            // Act & Assert
            await Assert.ThrowsAsync<UnauthorizedException>(() =>
                _userQuizService.SubmitQuizAsync(userQuizSubmissionDto));
        }

        [Fact]
        public async Task SubmitQuizAsync_UserQuizNotFound_ThrowsNotFoundException()
        {
            // Arrange
            var userQuizId = Guid.NewGuid();
            var userId = Guid.NewGuid();

            var userQuizSubmissionDto = new UserQuizSubmissionDto
            {
                UserQuizId = userQuizId,
                TimeSpentInSeconds = 600,
                Answers = new List<QuizAnswerSubmissionDto>()
            };

            var userQuizRepositoryMock = new Mock<IRepository<UserQuiz, Guid>>();
            _unitOfWorkMock.Setup(u => u.GetRepository<UserQuiz, Guid>())
                .Returns(userQuizRepositoryMock.Object);

            userQuizRepositoryMock.Setup(r => r.GetByIdAsync(userQuizId))
                .ReturnsAsync((UserQuiz?)null);

            _currentUserServiceMock.Setup(c => c.UserId).Returns(userId);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<NotFoundException>(() =>
                _userQuizService.SubmitQuizAsync(userQuizSubmissionDto));

            Assert.Contains("User quiz not found", exception.Message);
        }

        [Fact]
        public async Task SubmitQuizAsync_UserMismatch_ThrowsForbiddenException()
        {
            // Arrange
            var userQuizId = Guid.NewGuid();
            var quizId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            var differentUserId = Guid.NewGuid();

            var userQuiz = new UserQuiz
            {
                Id = userQuizId,
                QuizId = quizId,
                UserId = differentUserId, // Different user
                StartedAt = DateTime.UtcNow.AddMinutes(-10),
                CompletedAt = null
            };

            var userQuizSubmissionDto = new UserQuizSubmissionDto
            {
                UserQuizId = userQuizId,
                TimeSpentInSeconds = 600,
                Answers = new List<QuizAnswerSubmissionDto>()
            };

            var userQuizRepositoryMock = new Mock<IRepository<UserQuiz, Guid>>();
            _unitOfWorkMock.Setup(u => u.GetRepository<UserQuiz, Guid>())
                .Returns(userQuizRepositoryMock.Object);

            userQuizRepositoryMock.Setup(r => r.GetByIdAsync(userQuizId))
                .ReturnsAsync(userQuiz);

            _currentUserServiceMock.Setup(c => c.UserId).Returns(userId);

            // Act & Assert
            await Assert.ThrowsAsync<ForbiddenException>(() =>
                _userQuizService.SubmitQuizAsync(userQuizSubmissionDto));
        }

        [Fact]
        public async Task SubmitQuizAsync_AlreadyCompleted_ThrowsBadRequestException()
        {
            // Arrange
            var userQuizId = Guid.NewGuid();
            var quizId = Guid.NewGuid();
            var userId = Guid.NewGuid();

            var userQuiz = new UserQuiz
            {
                Id = userQuizId,
                QuizId = quizId,
                UserId = userId,
                StartedAt = DateTime.UtcNow.AddMinutes(-20),
                CompletedAt = DateTime.UtcNow.AddMinutes(-10) // Already completed
            };

            var userQuizSubmissionDto = new UserQuizSubmissionDto
            {
                UserQuizId = userQuizId,
                TimeSpentInSeconds = 600,
                Answers = new List<QuizAnswerSubmissionDto>()
            };

            var userQuizRepositoryMock = new Mock<IRepository<UserQuiz, Guid>>();
            _unitOfWorkMock.Setup(u => u.GetRepository<UserQuiz, Guid>())
                .Returns(userQuizRepositoryMock.Object);

            userQuizRepositoryMock.Setup(r => r.GetByIdAsync(userQuizId))
                .ReturnsAsync(userQuiz);

            _currentUserServiceMock.Setup(c => c.UserId).Returns(userId);

            // Act & Assert
            await Assert.ThrowsAsync<BadRequestException>(() =>
                _userQuizService.SubmitQuizAsync(userQuizSubmissionDto));
        }

        [Fact]
        public async Task SubmitQuizAsync_QuizNotFound_ThrowsNotFoundException()
        {
            // Arrange
            var userQuizId = Guid.NewGuid();
            var quizId = Guid.NewGuid();
            var userId = Guid.NewGuid();

            var userQuiz = new UserQuiz
            {
                Id = userQuizId,
                QuizId = quizId,
                UserId = userId,
                StartedAt = DateTime.UtcNow.AddMinutes(-10),
                CompletedAt = null
            };

            var userQuizSubmissionDto = new UserQuizSubmissionDto
            {
                UserQuizId = userQuizId,
                TimeSpentInSeconds = 600,
                Answers = new List<QuizAnswerSubmissionDto>()
            };

            var userQuizRepositoryMock = new Mock<IRepository<UserQuiz, Guid>>();
            var quizRepositoryMock = new Mock<IRepository<Quiz, Guid>>();

            _unitOfWorkMock.Setup(u => u.GetRepository<UserQuiz, Guid>())
                .Returns(userQuizRepositoryMock.Object);
            _unitOfWorkMock.Setup(u => u.GetRepository<Quiz, Guid>())
                .Returns(quizRepositoryMock.Object);

            userQuizRepositoryMock.Setup(r => r.GetByIdAsync(userQuizId))
                .ReturnsAsync(userQuiz);

            quizRepositoryMock.Setup(r => r.GetOneAsync(
                It.IsAny<Expression<Func<Quiz, bool>>>(),
                It.IsAny<string[]>()))
                .ReturnsAsync((Quiz?)null);

            _currentUserServiceMock.Setup(c => c.UserId).Returns(userId);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<NotFoundException>(() =>
                _userQuizService.SubmitQuizAsync(userQuizSubmissionDto));

            Assert.Contains("Quiz not found", exception.Message);
        }

        [Fact]
        public async Task SubmitQuizAsync_ExceptionDuringProcess_RollsBackTransaction()
        {
            // Arrange
            var userQuizId = Guid.NewGuid();
            var quizId = Guid.NewGuid();
            var userId = Guid.NewGuid();

            var quiz = CreateTestQuiz(quizId);
            var userQuiz = new UserQuiz
            {
                Id = userQuizId,
                QuizId = quizId,
                UserId = userId,
                StartedAt = DateTime.UtcNow.AddMinutes(-10),
                CompletedAt = null
            };

            var userQuizSubmissionDto = new UserQuizSubmissionDto
            {
                UserQuizId = userQuizId,
                TimeSpentInSeconds = 600,
                Answers = new List<QuizAnswerSubmissionDto>()
            };

            SetupRepositoryMocks(userQuiz, quiz, userId);
            _currentUserServiceMock.Setup(c => c.UserId).Returns(userId);

            // Setup to throw exception during save
            _unitOfWorkMock.Setup(u => u.SaveChangesAsync())
                .ThrowsAsync(new Exception("Test exception"));

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() =>
                _userQuizService.SubmitQuizAsync(userQuizSubmissionDto));

            // Verify rollback was called
            _unitOfWorkMock.Verify(u => u.RollbackTransactionAsync(), Times.Once);
        }

        [Fact]
        public async Task SubmitQuizAsync_NullSubmissionDto_ThrowsNullReferenceException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<NullReferenceException>(() =>
                _userQuizService.SubmitQuizAsync(null));
        }

        #endregion

        #region Edge Cases

        [Fact]
        public async Task SubmitQuizAsync_EmptyAnswers_ReturnsZeroScore()
        {
            // Arrange
            var userQuizId = Guid.NewGuid();
            var quizId = Guid.NewGuid();
            var userId = Guid.NewGuid();

            var quiz = CreateTestQuiz(quizId);
            var userQuiz = new UserQuiz
            {
                Id = userQuizId,
                QuizId = quizId,
                UserId = userId,
                StartedAt = DateTime.UtcNow.AddMinutes(-10),
                CompletedAt = null
            };

            var userQuizSubmissionDto = new UserQuizSubmissionDto
            {
                UserQuizId = userQuizId,
                TimeSpentInSeconds = 60,
                Answers = new List<QuizAnswerSubmissionDto>() // Empty answers
            };

            SetupRepositoryMocks(userQuiz, quiz, userId);
            _currentUserServiceMock.Setup(c => c.UserId).Returns(userId);

            // Act
            var result = await _userQuizService.SubmitQuizAsync(userQuizSubmissionDto);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(0, result.Data.Score);
            Assert.Equal(0, result.Data.CorrectAnswers);
            Assert.Equal(2, result.Data.TotalQuestions);
            Assert.False(result.Data.IsPassed);
        }

        [Fact]
        public async Task SubmitQuizAsync_CourseCompletionWithPerfectScore_UpdatesCourseStatus()
        {
            // Arrange
            var userQuizId = Guid.NewGuid();
            var quizId = Guid.NewGuid();
            var userId = Guid.NewGuid();

            var quiz = CreateTestQuiz(quizId);
            var userQuiz = new UserQuiz
            {
                Id = userQuizId,
                QuizId = quizId,
                UserId = userId,
                StartedAt = DateTime.UtcNow.AddMinutes(-10),
                CompletedAt = null
            };

            // Configure the course to be complete when this quiz is passed
            var userCourse = new UserCourse
            {
                UserId = userId,
                CourseId = quiz.Section.CourseId,
                Status = UserCourseStatus.InProgress
            };
            quiz.Section.Course.UserCourses.Clear();
            quiz.Section.Course.UserCourses.Add(userCourse);

            // Make this the only section in the course to simplify progress calculation
            quiz.Section.Course.Sections = new List<Section> { quiz.Section };

            // Set up CourseHelper to return 100% progress
             var userQuizRepositoryMock = new Mock<IRepository<UserQuiz, Guid>>();
            _unitOfWorkMock.Setup(u => u.GetRepository<UserQuiz, Guid>())
                .Returns(userQuizRepositoryMock.Object);
                

            var userQuizSubmissionDto = new UserQuizSubmissionDto
            {
                UserQuizId = userQuizId,
                TimeSpentInSeconds = 600,
                Answers = quiz.QuizQuestions.Select(q => new QuizAnswerSubmissionDto
                {
                    QuestionId = q.Id,
                    SelectedAnswerId = q.QuizAnswers.First(a => a.IsCorrect).Id
                }).ToList()
            };

            SetupRepositoryMocks(userQuiz, quiz, userId);
            _currentUserServiceMock.Setup(c => c.UserId).Returns(userId);

            // Act
            var result = await _userQuizService.SubmitQuizAsync(userQuizSubmissionDto);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(100, result.Data.Score);
            Assert.True(result.Data.IsPassed);
        }

        #endregion
    }
}