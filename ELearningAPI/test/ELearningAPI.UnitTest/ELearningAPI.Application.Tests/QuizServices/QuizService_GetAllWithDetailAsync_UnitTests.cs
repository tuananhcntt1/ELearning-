using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Application.DTOs.Quiz;
using ELearningAPI.Application.DTOs.QuizAnswer;
using ELearningAPI.Application.DTOs.QuizQuestion;
using ELearningAPI.Domain.Entities;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.QuizServices
{
    public class QuizService_GetAllWithDetailAsync_UnitTests : QuizService_Base_UnitTests
    {
        public QuizService_GetAllWithDetailAsync_UnitTests() { }

        [Fact]
        public async Task GetAllWithDetailsAsync_ReturnsAllQuizzesWithQuestionsAndAnswers()
        {
            // Arrange
            var questionId = Guid.NewGuid();
            var answerId = Guid.NewGuid();

            var quiz = new Quiz
            {
                Id = Guid.NewGuid(),
                QuizQuestions = new List<QuizQuestion>
                {
                    new QuizQuestion
                    {
                        Id = questionId,
                        QuizAnswers = new List<QuizAnswer>
                        {
                            new QuizAnswer { Id = answerId, QuestionId = questionId },
                        },
                    },
                },
            };

            var quizDto = new QuizDto
            {
                Id = quiz.Id,
                QuizQuestions = new List<QuizQuestionDto>
                {
                    new QuizQuestionDto
                    {
                        Id = questionId,
                        QuizAnswers = new List<QuizAnswerDto>
                        {
                            new QuizAnswerDto { Id = answerId, QuestionId = questionId },
                        },
                    },
                },
            };

            _unitOfWorkMock
                .Setup(u =>
                    u.GetRepository<Quiz, Guid>()
                        .GetQueryAsync(It.IsAny<Expression<Func<Quiz, object>>[]>())
                )
                .ReturnsAsync(new List<Quiz> { quiz }.AsQueryable());

            _mapperMock
                .Setup(m => m.Map<List<QuizDto>>(It.IsAny<IEnumerable<Quiz>>()))
                .Returns(new List<QuizDto> { quizDto });

            // Act
            var result = await _quizService.GetAllWithDetailsAsync();

            // Assert
            Assert.True(result.IsSuccess);
            var returnedQuiz = result.Data.First();
            var returnedQuestion = returnedQuiz.QuizQuestions.First();
            Assert.Single(returnedQuestion.QuizAnswers);
            Assert.Equal(questionId, returnedQuestion.QuizAnswers.First().QuestionId);
        }

        [Fact]
        public async Task GetAllWithDetailsAsync_WithCourseId_FiltersQuizzes()
        {
            var courseId = Guid.NewGuid();

            var matchingQuiz = new Quiz
            {
                Id = Guid.NewGuid(),
                Section = new Section { CourseId = courseId },
                QuizQuestions = new List<QuizQuestion>(),
            };

            var quizDto = new QuizDto
            {
                Id = matchingQuiz.Id,
                QuizQuestions = new List<QuizQuestionDto>(),
            };

            _unitOfWorkMock
                .Setup(u =>
                    u.GetRepository<Quiz, Guid>()
                        .GetQueryAsync(It.IsAny<Expression<Func<Quiz, object>>>())
                )
                .ReturnsAsync(new List<Quiz> { matchingQuiz }.AsQueryable());

            _mapperMock
                .Setup(m => m.Map<List<QuizDto>>(It.IsAny<IEnumerable<Quiz>>()))
                .Returns(new List<QuizDto> { quizDto });

            // Act
            var result = await _quizService.GetAllWithDetailsAsync(courseId);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Single(result.Data);
        }

        [Fact]
        public async Task GetAllWithDetailsAsync_NoQuizzes_ReturnsEmptyList()
        {
            _unitOfWorkMock
                .Setup(u =>
                    u.GetRepository<Quiz, Guid>()
                        .GetQueryAsync(It.IsAny<Expression<Func<Quiz, object>>>())
                )
                .ReturnsAsync(new List<Quiz>().AsQueryable());

            _mapperMock
                .Setup(m => m.Map<List<QuizDto>>(It.IsAny<IEnumerable<Quiz>>()))
                .Returns(new List<QuizDto>());

            // Act
            var result = await _quizService.GetAllWithDetailsAsync();

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Empty(result.Data);
        }

        [Fact]
        public async Task GetAllWithDetailsAsync_QuestionsExist_NoAnswersMapped()
        {
            var questionId = Guid.NewGuid();

            var quiz = new Quiz
            {
                Id = Guid.NewGuid(),
                QuizQuestions = new List<QuizQuestion> { new QuizQuestion { Id = questionId } },
            };

            var quizDto = new QuizDto
            {
                Id = quiz.Id,
                QuizQuestions = new List<QuizQuestionDto>
                {
                    new QuizQuestionDto { Id = questionId },
                },
            };

            _unitOfWorkMock
                .Setup(u =>
                    u.GetRepository<Quiz, Guid>()
                        .GetQueryAsync(It.IsAny<Expression<Func<Quiz, object>>>())
                )
                .ReturnsAsync(new List<Quiz> { quiz }.AsQueryable());

            _mapperMock
                .Setup(m => m.Map<List<QuizDto>>(It.IsAny<IEnumerable<Quiz>>()))
                .Returns(new List<QuizDto> { quizDto });

            _unitOfWorkMock
                .Setup(u => u.GetRepository<QuizAnswer, Guid>().GetQueryAsync())
                .ReturnsAsync(new List<QuizAnswer>().AsQueryable());

            _mapperMock
                .Setup(m => m.Map<List<QuizAnswerDto>>(It.IsAny<IEnumerable<QuizAnswer>>()))
                .Returns(new List<QuizAnswerDto>());

            // Act
            var result = await _quizService.GetAllWithDetailsAsync();

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Empty(result.Data.First().QuizQuestions.First().QuizAnswers);
        }

        [Fact]
        public async Task GetAllWithDetailsAsync_QuizzesWithoutQuestions_SkipsAnswerMapping()
        {
            var quiz = new Quiz { Id = Guid.NewGuid(), QuizQuestions = new List<QuizQuestion>() };

            var quizDto = new QuizDto { Id = quiz.Id, QuizQuestions = new List<QuizQuestionDto>() };

            _unitOfWorkMock
                .Setup(u =>
                    u.GetRepository<Quiz, Guid>()
                        .GetQueryAsync(It.IsAny<Expression<Func<Quiz, object>>>())
                )
                .ReturnsAsync(new List<Quiz> { quiz }.AsQueryable());

            _mapperMock
                .Setup(m => m.Map<List<QuizDto>>(It.IsAny<IEnumerable<Quiz>>()))
                .Returns(new List<QuizDto> { quizDto });

            // Act
            var result = await _quizService.GetAllWithDetailsAsync();

            // Assert
            Assert.True(result.IsSuccess);
            _unitOfWorkMock.Verify(
                u => u.GetRepository<QuizAnswer, Guid>().GetQueryAsync(),
                Times.Never
            );
        }
    }
}
