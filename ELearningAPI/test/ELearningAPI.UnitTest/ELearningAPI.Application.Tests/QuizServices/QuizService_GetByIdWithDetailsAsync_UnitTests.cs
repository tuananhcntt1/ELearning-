using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using ELearningAPI.Application.DTOs.Quiz;
using ELearningAPI.Application.DTOs.QuizAnswer;
using ELearningAPI.Application.DTOs.QuizQuestion;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Services;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.QuizServices
{
    public class QuizService_GetByIdWithDetailsAsync_UnitTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
        private readonly Mock<IMapper> _mapperMock = new();
        private readonly QuizService _quizService;
        protected readonly Mock<ICurrentUserService> _currentUserServiceMock = new();

        public QuizService_GetByIdWithDetailsAsync_UnitTests()
        {
            _quizService = new QuizService(_unitOfWorkMock.Object, _mapperMock.Object);
        }

        [Fact]
        public async Task GetByIdWithDetailsAsync_WhenQuizExistsWithQuestionsAndAnswers_ReturnsQuizDtoWithAnswers()
        {
            // Arrange
            var quizId = Guid.NewGuid();
            var quizEntity = new Quiz
            {
                Id = quizId,
                QuizQuestions = new List<QuizQuestion>
                {
                    new()
                    {
                        Id = Guid.NewGuid(),
                        Question = "Q1",
                        Points = 5,
                    },
                    new()
                    {
                        Id = Guid.NewGuid(),
                        Question = "Q2",
                        Points = 3,
                    },
                },
            };

            var quizDto = new QuizDto
            {
                Id = quizId,
                QuizQuestions = quizEntity
                    .QuizQuestions.Select(q => new QuizQuestionDto
                    {
                        Id = q.Id,
                        Question = q.Question,
                        Points = q.Points,
                    })
                    .ToList(),
            };

            var queryableQuizzes = new List<Quiz> { quizEntity }.AsQueryable();

            _unitOfWorkMock
                .Setup(u =>
                    u.GetRepository<Quiz, Guid>()
                        .GetQueryAsync(
                            It.IsAny<Expression<Func<Quiz, object>>>(),
                            It.IsAny<Expression<Func<Quiz, object>>>()
                        )
                )
                .ReturnsAsync(queryableQuizzes);

            _mapperMock.Setup(m => m.Map<QuizDto>(It.IsAny<Quiz>())).Returns(quizDto);

            // Act
            var result = await _quizService.GetByIdWithDetailsAsync(quizId);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Equal(2, result.Data.QuizQuestions.Count);
            Assert.Equal(8, result.Data.TotalPoints); // 5 + 3 points
        }

        [Fact]
        public async Task GetByIdWithDetailsAsync_WhenQuizExistsWithNoQuestions_ReturnsQuizDtoWithoutAnswers()
        {
            // Arrange
            var quizId = Guid.NewGuid();
            var quizEntity = new Quiz { Id = quizId, QuizQuestions = new List<QuizQuestion>() };

            var quizDto = new QuizDto { Id = quizId, QuizQuestions = new List<QuizQuestionDto>() };

            var queryableQuizzes = new List<Quiz> { quizEntity }.AsQueryable();

            _unitOfWorkMock
                .Setup(u =>
                    u.GetRepository<Quiz, Guid>()
                        .GetQueryAsync(
                            It.IsAny<Expression<Func<Quiz, object>>>(),
                            It.IsAny<Expression<Func<Quiz, object>>>()
                        )
                )
                .ReturnsAsync(queryableQuizzes);

            _mapperMock.Setup(m => m.Map<QuizDto>(It.IsAny<Quiz>())).Returns(quizDto);

            // Act
            var result = await _quizService.GetByIdWithDetailsAsync(quizId);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Empty(result.Data.QuizQuestions);
            Assert.Equal(0, result.Data.TotalPoints);
        }

        [Fact]
        public async Task GetByIdWithDetailsAsync_WhenQuizDoesNotExist_ThrowsKeyNotFoundException()
        {
            // Arrange
            var quizId = Guid.NewGuid();

            _unitOfWorkMock
                .Setup(u =>
                    u.GetRepository<Quiz, Guid>()
                        .GetByIdAsync(It.IsAny<Guid>(), It.IsAny<Expression<Func<Quiz, object>>>())
                )
                .ReturnsAsync((Quiz?)null);

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(
                () => _quizService.GetByIdWithDetailsAsync(quizId)
            );
        }
    }
}
