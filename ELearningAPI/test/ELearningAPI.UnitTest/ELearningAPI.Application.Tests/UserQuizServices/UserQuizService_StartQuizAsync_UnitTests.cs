using AutoMapper;
using ELearningAPI.Application.DTOs.UserQuiz;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Response;
using ELearningAPI.Domain.Entities;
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
    public class UserQuizService_StartQuizAsync_UnitTests : UserQuizService_Base_UnitTests
    {
        [Fact]
        public async Task StartQuizAsync_ValidRequest_CreatesAndReturnsUserQuiz()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var quizId = Guid.NewGuid();
            var courseId = Guid.NewGuid();
            var sectionId = Guid.NewGuid();
            var userQuizId = Guid.NewGuid();
            
            _currentUserServiceMock.Setup(x => x.UserId).Returns(userId);
            
            var createUserQuizDto = new CreateUserQuizDto
            {
                QuizId = quizId
            };
            
            var userCourse = new UserCourse
            {
                UserId = userId,
                CourseId = courseId
            };
            
            var course = new Course
            {
                Id = courseId,
                UserCourses = new List<UserCourse> { userCourse }
            };
            
            var section = new Section
            {
                Id = sectionId,
                CourseId = courseId,
                Course = course
            };
            
            var quiz = new Quiz
            {
                Id = quizId,
                SectionId = sectionId,
                Section = section,
                Title = "Test Quiz"
            };
            
            // Setup repository mocks
            _unitOfWorkMock.Setup(u => u.GetRepository<Quiz, Guid>().GetOneAsync(
                    It.IsAny<Expression<Func<Quiz, bool>>>(),
                    It.IsAny<string[]>()))
                .ReturnsAsync(quiz);
                
            var userQuizQueryable = new List<UserQuiz>().AsQueryable();
            _unitOfWorkMock.Setup(u => u.GetRepository<UserQuiz, Guid>().GetQueryAsync())
                .ReturnsAsync(userQuizQueryable);
                
            _unitOfWorkMock.Setup(u => u.GetRepository<UserQuiz, Guid>().AddAsync(It.IsAny<UserQuiz>()))
                .Callback<UserQuiz>(uq => {
                    uq.Id = userQuizId;
                    uq.StartedAt = DateTime.UtcNow;
                })
                .Returns(Task.CompletedTask);
            
            // Act
            var result = await _userQuizService.StartQuizAsync(createUserQuizDto);
            
            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Quiz started successfully", result.Message);
            Assert.NotNull(result.Data);
            Assert.Equal(userQuizId, result.Data.UserQuizId);
            Assert.Equal(quizId, result.Data.QuizId);
            Assert.NotEqual(default, result.Data.StartedAt);
            
            // Verify repository calls
            _unitOfWorkMock.Verify(u => u.GetRepository<Quiz, Guid>().GetOneAsync(
                It.IsAny<Expression<Func<Quiz, bool>>>(),
                It.IsAny<string[]>()), Times.Once);
            _unitOfWorkMock.Verify(u => u.GetRepository<UserQuiz, Guid>().GetQueryAsync(), Times.Once);
            _unitOfWorkMock.Verify(u => u.GetRepository<UserQuiz, Guid>().AddAsync(It.IsAny<UserQuiz>()), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task StartQuizAsync_UserNotAuthenticated_ThrowsUnauthorizedException()
        {
            // Arrange
            _currentUserServiceMock.Setup(x => x.UserId).Returns((Guid?)null);
            
            var createUserQuizDto = new CreateUserQuizDto
            {
                QuizId = Guid.NewGuid()
            };
            
            // Act & Assert
            var exception = await Assert.ThrowsAsync<UnauthorizedException>(() => 
                _userQuizService.StartQuizAsync(createUserQuizDto));
            
            Assert.Equal("User is not authenticated", exception.Message);
        }

        [Fact]
        public async Task StartQuizAsync_QuizNotFound_ThrowsNotFoundException()
        {
            // Arrange
            _currentUserServiceMock.Setup(x => x.UserId).Returns(Guid.NewGuid());
            
            var createUserQuizDto = new CreateUserQuizDto
            {
                QuizId = Guid.NewGuid()
            };
            
            _unitOfWorkMock.Setup(u => u.GetRepository<Quiz, Guid>().GetOneAsync(
                    It.IsAny<Expression<Func<Quiz, bool>>>(),
                    It.IsAny<string[]>()))
                .ReturnsAsync((Quiz)null);
            
            // Act & Assert
            var exception = await Assert.ThrowsAsync<NotFoundException>(() => 
                _userQuizService.StartQuizAsync(createUserQuizDto));
            
            Assert.Equal("Quiz not found", exception.Message);
        }

        [Fact]
        public async Task StartQuizAsync_UserNotEnrolledInCourse_ThrowsBadRequestException()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var quizId = Guid.NewGuid();
            var courseId = Guid.NewGuid();
            var sectionId = Guid.NewGuid();
            
            _currentUserServiceMock.Setup(x => x.UserId).Returns(userId);
            
            var createUserQuizDto = new CreateUserQuizDto
            {
                QuizId = quizId
            };
            
            var userCourse = new UserCourse
            {
                UserId = Guid.NewGuid(), // Different user
                CourseId = courseId
            };
            
            var course = new Course
            {
                Id = courseId,
                UserCourses = new List<UserCourse> { userCourse }
            };
            
            var section = new Section
            {
                Id = sectionId,
                CourseId = courseId,
                Course = course
            };
            
            var quiz = new Quiz
            {
                Id = quizId,
                SectionId = sectionId,
                Section = section
            };
            
            _unitOfWorkMock.Setup(u => u.GetRepository<Quiz, Guid>().GetOneAsync(
                    It.IsAny<Expression<Func<Quiz, bool>>>(),
                    It.IsAny<string[]>()))
                .ReturnsAsync(quiz);
            
            // Act & Assert
            var exception = await Assert.ThrowsAsync<BadRequestException>(() => 
                _userQuizService.StartQuizAsync(createUserQuizDto));
            
            Assert.Equal("You are not enrolled in this course.", exception.Message);
        }

        [Fact]
        public async Task StartQuizAsync_UserHasIncompleteQuizAttempt_ThrowsBadRequestException()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var quizId = Guid.NewGuid();
            var courseId = Guid.NewGuid();
            var sectionId = Guid.NewGuid();
            
            _currentUserServiceMock.Setup(x => x.UserId).Returns(userId);
            
            var createUserQuizDto = new CreateUserQuizDto
            {
                QuizId = quizId
            };
            
            var userCourse = new UserCourse
            {
                UserId = userId,
                CourseId = courseId
            };
            
            var course = new Course
            {
                Id = courseId,
                UserCourses = new List<UserCourse> { userCourse }
            };
            
            var section = new Section
            {
                Id = sectionId,
                CourseId = courseId,
                Course = course
            };
            
            var quiz = new Quiz
            {
                Id = quizId,
                SectionId = sectionId,
                Section = section
            };
            
            var incompleteUserQuiz = new UserQuiz
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                QuizId = quizId,
                StartedAt = DateTime.UtcNow,
                CompletedAt = null // Not completed
            };
            
            _unitOfWorkMock.Setup(u => u.GetRepository<Quiz, Guid>().GetOneAsync(
                    It.IsAny<Expression<Func<Quiz, bool>>>(),
                    It.IsAny<string[]>()))
                .ReturnsAsync(quiz);
                
            var userQuizQueryable = new List<UserQuiz> { incompleteUserQuiz }.AsQueryable();
            _unitOfWorkMock.Setup(u => u.GetRepository<UserQuiz, Guid>().GetQueryAsync())
                .ReturnsAsync(userQuizQueryable);
            
            // Act & Assert
            var exception = await Assert.ThrowsAsync<BadRequestException>(() => 
                _userQuizService.StartQuizAsync(createUserQuizDto));
            
            Assert.Equal("You already have an incomplete quiz attempt. Please complete it first.", exception.Message);
        }

            [Fact]
        public async Task StartQuizAsync_NullDto_ThrowsNullReferenceException()
        {
            // Arrange & Act & Assert
            await Assert.ThrowsAsync<NullReferenceException>(() =>
                _userQuizService.StartQuizAsync(null));
        }

        [Fact]
        public async Task StartQuizAsync_UserHasCompletedQuizAttempt_AllowsNewAttempt()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var quizId = Guid.NewGuid();
            var courseId = Guid.NewGuid();
            var sectionId = Guid.NewGuid();
            var userQuizId = Guid.NewGuid();
            
            _currentUserServiceMock.Setup(x => x.UserId).Returns(userId);
            
            var createUserQuizDto = new CreateUserQuizDto
            {
                QuizId = quizId
            };
            
            var userCourse = new UserCourse
            {
                UserId = userId,
                CourseId = courseId
            };
            
            var course = new Course
            {
                Id = courseId,
                UserCourses = new List<UserCourse> { userCourse }
            };
            
            var section = new Section
            {
                Id = sectionId,
                CourseId = courseId,
                Course = course
            };
            
            var quiz = new Quiz
            {
                Id = quizId,
                SectionId = sectionId,
                Section = section
            };
            
            var completedUserQuiz = new UserQuiz
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                QuizId = quizId,
                StartedAt = DateTime.UtcNow.AddDays(-1),
                CompletedAt = DateTime.UtcNow.AddDays(-1).AddHours(1) // Completed
            };
            
            _unitOfWorkMock.Setup(u => u.GetRepository<Quiz, Guid>().GetOneAsync(
                    It.IsAny<Expression<Func<Quiz, bool>>>(),
                    It.IsAny<string[]>()))
                .ReturnsAsync(quiz);
                
            var userQuizQueryable = new List<UserQuiz> { completedUserQuiz }.AsQueryable();
            _unitOfWorkMock.Setup(u => u.GetRepository<UserQuiz, Guid>().GetQueryAsync())
                .ReturnsAsync(userQuizQueryable);
                
            _unitOfWorkMock.Setup(u => u.GetRepository<UserQuiz, Guid>().AddAsync(It.IsAny<UserQuiz>()))
                .Callback<UserQuiz>(uq => uq.Id = userQuizId)
                .Returns(Task.CompletedTask);
            
            // Act
            var result = await _userQuizService.StartQuizAsync(createUserQuizDto);
            
            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(userQuizId, result.Data.UserQuizId);
            
            _unitOfWorkMock.Verify(u => u.GetRepository<UserQuiz, Guid>().AddAsync(It.IsAny<UserQuiz>()), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task StartQuizAsync_UserHasIncompleteQuizForDifferentQuiz_AllowsNewQuizStart()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var quizId = Guid.NewGuid();
            var differentQuizId = Guid.NewGuid();
            var courseId = Guid.NewGuid();
            var sectionId = Guid.NewGuid();
            var userQuizId = Guid.NewGuid();
            
            _currentUserServiceMock.Setup(x => x.UserId).Returns(userId);
            
            var createUserQuizDto = new CreateUserQuizDto
            {
                QuizId = quizId
            };
            
            var userCourse = new UserCourse
            {
                UserId = userId,
                CourseId = courseId
            };
            
            var course = new Course
            {
                Id = courseId,
                UserCourses = new List<UserCourse> { userCourse }
            };
            
            var section = new Section
            {
                Id = sectionId,
                CourseId = courseId,
                Course = course
            };
            
            var quiz = new Quiz
            {
                Id = quizId,
                SectionId = sectionId,
                Section = section
            };
            
            var incompleteUserQuiz = new UserQuiz
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                QuizId = differentQuizId, // Different quiz
                StartedAt = DateTime.UtcNow,
                CompletedAt = null // Not completed
            };
            
            _unitOfWorkMock.Setup(u => u.GetRepository<Quiz, Guid>().GetOneAsync(
                    It.IsAny<Expression<Func<Quiz, bool>>>(),
                    It.IsAny<string[]>()))
                .ReturnsAsync(quiz);
                
            var userQuizQueryable = new List<UserQuiz> { incompleteUserQuiz }.AsQueryable();
            _unitOfWorkMock.Setup(u => u.GetRepository<UserQuiz, Guid>().GetQueryAsync())
                .ReturnsAsync(userQuizQueryable);
                
            _unitOfWorkMock.Setup(u => u.GetRepository<UserQuiz, Guid>().AddAsync(It.IsAny<UserQuiz>()))
                .Callback<UserQuiz>(uq => uq.Id = userQuizId)
                .Returns(Task.CompletedTask);
            
            // Act
            var result = await _userQuizService.StartQuizAsync(createUserQuizDto);
            
            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(userQuizId, result.Data.UserQuizId);
            
            _unitOfWorkMock.Verify(u => u.GetRepository<UserQuiz, Guid>().AddAsync(It.IsAny<UserQuiz>()), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
        }
    }
}