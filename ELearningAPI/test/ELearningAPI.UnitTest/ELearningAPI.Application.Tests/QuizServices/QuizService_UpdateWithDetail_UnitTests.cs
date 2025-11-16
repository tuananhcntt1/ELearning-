using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using ELearningAPI.Application.DTOs.Quiz;
using ELearningAPI.Application.DTOs.QuizAnswer;
using ELearningAPI.Application.DTOs.QuizQuestion;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Services;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Moq;
using System.Linq.Expressions;
using ELearningAPI.Application.Response;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.QuizServices
{
    public class QuizService_UpdateWithDetail_UnitTests
    {
        private readonly Mock<IUnitOfWork> _uow;
        private readonly Mock<IRepository<Quiz, Guid>> _quizRepo;
        private readonly Mock<IRepository<QuizQuestion, Guid>> _questionRepo;
        private readonly Mock<IRepository<QuizAnswer, Guid>> _answerRepo;
        private readonly Mock<IMapper> _mapperMock;
        private readonly QuizService _service;

        public QuizService_UpdateWithDetail_UnitTests()
        {
            _uow = new Mock<IUnitOfWork>();
            _quizRepo = new Mock<IRepository<Quiz, Guid>>();
            _questionRepo = new Mock<IRepository<QuizQuestion, Guid>>();
            _answerRepo = new Mock<IRepository<QuizAnswer, Guid>>();
            _mapperMock = new Mock<IMapper>();

            _uow.Setup(u => u.GetRepository<Quiz, Guid>()).Returns(_quizRepo.Object);
            _uow.Setup(u => u.GetRepository<QuizQuestion, Guid>()).Returns(_questionRepo.Object);
            _uow.Setup(u => u.GetRepository<QuizAnswer, Guid>()).Returns(_answerRepo.Object);

            _uow.Setup(u => u.BeginTransactionAsync()).Returns(Task.CompletedTask);
            _uow.Setup(u => u.CommitTransactionAsync()).Returns(Task.CompletedTask);
            _uow.Setup(u => u.RollbackTransactionAsync()).Returns(Task.CompletedTask);
            _uow.SetupGet(u => u.HasActiveTransaction).Returns(false);
            _uow.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            _mapperMock.Setup(m => m.Map<QuizDto>(It.IsAny<Quiz>()))
               .Returns((Quiz quiz) => new QuizDto
               {
                   Id = quiz.Id,
                   Title = quiz.Title,
                   Description = quiz.Description,
                   TotalPoints = quiz.QuizQuestions?.Sum(q => q.Points) ?? 0
               });

            _service = new QuizService(_uow.Object, _mapperMock.Object);
        }

        [Fact]
        public async Task Update_ThrowsBadRequest_WhenIdMismatch()
        {
            var dto = new UpdateQuizWithDetailsDto { Id = Guid.NewGuid() };
            var differentId = Guid.NewGuid();

            var ex = await Assert.ThrowsAsync<BadRequestException>(() =>
                _service.UpdateWithDetailsAsync(differentId, dto));

            Assert.Equal("Id mismatch", ex.Message);
        }

        [Fact]
        public async Task Update_ThrowsNotFound_WhenQuizNotFound()
        {
            var quizId = Guid.NewGuid();
            _quizRepo.Setup(r => r.GetQueryAsync(It.IsAny<Expression<Func<Quiz, object>>[]>()))
                .ReturnsAsync(Enumerable.Empty<Quiz>().AsQueryable());

            var dto = new UpdateQuizWithDetailsDto { Id = quizId };

            await Assert.ThrowsAsync<NotFoundException>(() =>
                _service.UpdateWithDetailsAsync(quizId, dto));
        }

        [Fact]
        public async Task Update_AddsNewQuestionAndAnswers()
        {
            var quizId = Guid.NewGuid();
            var existingQuiz = new Quiz { Id = quizId, QuizQuestions = new List<QuizQuestion>() };

            _quizRepo.Setup(r => r.GetQueryAsync(It.IsAny<Expression<Func<Quiz, object>>[]>()))
                .ReturnsAsync(new[] { existingQuiz }.AsQueryable());

            var newQuestionDto = new UpdateQuizQuestionWithDetailsDto
            {
                Id = null,
                Question = "New Question",
                Points = 3,
                QuizAnswers = new List<UpdateQuizAnswerWithDetailsDto>
            {
                new UpdateQuizAnswerWithDetailsDto { Id = null, AnswerText = "New Answer", IsCorrect = true }
            }
            };

            var dto = new UpdateQuizWithDetailsDto
            {
                Id = quizId,
                QuizQuestions = new List<UpdateQuizQuestionWithDetailsDto> { newQuestionDto }
            };

            await _service.UpdateWithDetailsAsync(quizId, dto);

            _questionRepo.Verify(r => r.AddAsync(It.Is<QuizQuestion>(q => q.Question == "New Question" && q.Points == 3)), Times.Once);
            _answerRepo.Verify(r => r.AddAsync(It.Is<QuizAnswer>(a => a.AnswerText == "New Answer" && a.IsCorrect)), Times.Once);
        }

        [Fact]
        public async Task Update_UpdatesExistingQuestionAndAnswers_DeletesRemovedOnes()
        {
            var quizId = Guid.NewGuid();
            var existingQuestionId = Guid.NewGuid();
            var existingAnswer1Id = Guid.NewGuid();
            var existingAnswer2Id = Guid.NewGuid();

            var existingQuiz = new Quiz
            {
                Id = quizId,
                QuizQuestions = new List<QuizQuestion>
            {
                new QuizQuestion
                {
                    Id = existingQuestionId,
                    Question = "Old Question",
                    Points = 5,
                    QuizAnswers = new List<QuizAnswer>
                    {
                        new QuizAnswer { Id = existingAnswer1Id, AnswerText = "Old Answer 1", IsCorrect = false },
                        new QuizAnswer { Id = existingAnswer2Id, AnswerText = "Old Answer 2", IsCorrect = true }
                    }
                }
            }
            };

            _quizRepo.Setup(r => r.GetQueryAsync(It.IsAny<Expression<Func<Quiz, object>>[]>()))
                .ReturnsAsync(new[] { existingQuiz }.AsQueryable());

            var questionDto = new UpdateQuizQuestionWithDetailsDto
            {
                Id = existingQuestionId.ToString(),
                Question = "Updated Question",
                Points = 10,
                QuizAnswers = new List<UpdateQuizAnswerWithDetailsDto>
            {
                new UpdateQuizAnswerWithDetailsDto { Id = existingAnswer1Id, AnswerText = "Updated Answer 1", IsCorrect = true },
                new UpdateQuizAnswerWithDetailsDto { Id = null, AnswerText = "New Answer", IsCorrect = false }
            }
            };

            var dto = new UpdateQuizWithDetailsDto
            {
                Id = quizId,
                QuizQuestions = new List<UpdateQuizQuestionWithDetailsDto> { questionDto }
            };

            await _service.UpdateWithDetailsAsync(quizId, dto);

            _questionRepo.Verify(r => r.UpdateAsync(It.Is<QuizQuestion>(q => q.Id == existingQuestionId && q.Question == "Updated Question" && q.Points == 10)), Times.Once);
            _answerRepo.Verify(r => r.UpdateAsync(It.Is<QuizAnswer>(a => a.Id == existingAnswer1Id && a.AnswerText == "Updated Answer 1" && a.IsCorrect)), Times.Once);
            _answerRepo.Verify(r => r.DeleteAsync(It.Is<QuizAnswer>(a => a.Id == existingAnswer2Id)), Times.Once);
            _answerRepo.Verify(r => r.AddAsync(It.Is<QuizAnswer>(a => a.AnswerText == "New Answer" && !a.IsCorrect)), Times.Once);
        }

        [Fact]
        public async Task Update_DeletesQuestionsNotInDto()
        {
            var quizId = Guid.NewGuid();
            var questionToDeleteId = Guid.NewGuid();

            var existingQuiz = new Quiz
            {
                Id = quizId,
                QuizQuestions = new List<QuizQuestion>
            {
                new QuizQuestion
                {
                    Id = questionToDeleteId,
                    Question = "To Delete",
                    Points = 1,
                    QuizAnswers = new List<QuizAnswer>()
                }
            }
            };

            _quizRepo.Setup(r => r.GetQueryAsync(It.IsAny<Expression<Func<Quiz, object>>[]>()))
                .ReturnsAsync(new[] { existingQuiz }.AsQueryable());

            var dto = new UpdateQuizWithDetailsDto
            {
                Id = quizId,
                QuizQuestions = new List<UpdateQuizQuestionWithDetailsDto>()
            };

            await _service.UpdateWithDetailsAsync(quizId, dto);

            _questionRepo.Verify(r => r.DeleteAsync(It.Is<QuizQuestion>(q => q.Id == questionToDeleteId)), Times.Once);
        }

        [Fact]
        public async Task Update_UpdatesQuizProperties_WhenPresent()
        {
            var quizId = Guid.NewGuid();
            var existingQuiz = new Quiz
            {
                Id = quizId,
                Title = "Old Title",
                Description = "Old Desc",
                TimeLimit = 10,
                PassingScore = 50,
                QuizQuestions = new List<QuizQuestion>()
            };

            _quizRepo.Setup(r => r.GetQueryAsync(It.IsAny<Expression<Func<Quiz, object>>[]>()))
                .ReturnsAsync(new[] { existingQuiz }.AsQueryable());

            var dto = new UpdateQuizWithDetailsDto
            {
                Id = quizId,
                Title = "New Title",
                Description = "New Desc",
                TimeLimit = 20,
                PassingScore = 75,
                QuizQuestions = new List<UpdateQuizQuestionWithDetailsDto>()
            };

            await _service.UpdateWithDetailsAsync(quizId, dto);

            Assert.Equal("New Title", existingQuiz.Title);
            Assert.Equal("New Desc", existingQuiz.Description);
            Assert.Equal(20, existingQuiz.TimeLimit);
            Assert.Equal(75, existingQuiz.PassingScore);

            _quizRepo.Verify(r => r.UpdateAsync(existingQuiz), Times.Once);
        }
    }
}
