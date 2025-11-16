using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Application.DTOs.Quiz;
using ELearningAPI.Application.DTOs.QuizAnswer;
using ELearningAPI.Application.DTOs.QuizQuestion;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.QuizServices
{
    public class QuizService_CreateWithDetailAsync_UnitTests : QuizService_Base_UnitTests
    {
        public QuizService_CreateWithDetailAsync_UnitTests() { }

        [Fact]
        public async Task CreateWithDetailsAsync_ValidDto_CreatesQuizWithQuestionsAndAnswers()
        {
            // Arrange
            var sectionId = Guid.NewGuid();
            var quizId = Guid.NewGuid();
            var questionId = Guid.NewGuid();

            var dto = new CreateQuizWithDetailsDto
            {
                SectionId = sectionId,
                QuizQuestions = new List<CreateQuizQuestionForQuizDto>
                {
                    new CreateQuizQuestionForQuizDto
                    {
                        Question = "Sample Question",
                        Points = 1,
                        QuizAnswers = new List<CreateQuizAnswerForQuestionDto>
                        {
                            new CreateQuizAnswerForQuestionDto { AnswerText = "Answer A", IsCorrect = true }
                        }
                    }
                }
            };

            var quiz = new Quiz { Id = quizId, Title = "Quiz", SectionId = sectionId };
            var quizDto = new QuizDto
            {
                Id = quizId,
                Title = "Quiz",
                QuizQuestions = new List<QuizQuestionDto>
                {
                    new QuizQuestionDto
                    {
                        Id = questionId,
                        QuizAnswers = new List<QuizAnswerDto>
                        {
                            new QuizAnswerDto { QuestionId = questionId, AnswerText = "Answer A", IsCorrect = true }
                        }
                    }
                }
            };

            _unitOfWorkMock.Setup(u => u.BeginTransactionAsync()).Returns(Task.CompletedTask);

            _unitOfWorkMock.Setup(u => u.GetRepository<Section, Guid>().GetByIdAsync(sectionId))
                .ReturnsAsync(new Section { Id = sectionId });

            _mapperMock.Setup(m => m.Map<Quiz>(dto)).Returns(quiz);
            _unitOfWorkMock.Setup(u => u.GetRepository<Quiz, Guid>().AddAsync(quiz)).Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            // Question Mapping
            _mapperMock.Setup(m => m.Map<QuizQuestion>(It.IsAny<CreateQuizQuestionForQuizDto>()))
                .Returns(new QuizQuestion { Id = questionId, QuizId = quizId });

            _unitOfWorkMock.Setup(u => u.GetRepository<QuizQuestion, Guid>().AddAsync(It.IsAny<QuizQuestion>()))
                .Returns(Task.CompletedTask);

            // Answer Mapping
            _mapperMock.Setup(m => m.Map<QuizAnswer>(It.IsAny<CreateQuizAnswerForQuestionDto>()))
                .Returns(new QuizAnswer { Id = Guid.NewGuid(), QuestionId = questionId, AnswerText = "Answer A", IsCorrect = true });

            _unitOfWorkMock.Setup(u => u.GetRepository<QuizAnswer, Guid>().AddAsync(It.IsAny<QuizAnswer>()))
                .Returns(Task.CompletedTask);

            _unitOfWorkMock.Setup(u => u.GetRepository<Quiz, Guid>().GetByIdAsync(quizId, It.IsAny<Expression<Func<Quiz, object>>>()))
                .ReturnsAsync(new Quiz
                {
                    Id = quizId,
                    QuizQuestions = new List<QuizQuestion> { new QuizQuestion { Id = questionId } }
                });

            _mapperMock.Setup(m => m.Map<QuizDto>(It.IsAny<Quiz>())).Returns(quizDto);

            _unitOfWorkMock.Setup(u => u.GetRepository<QuizAnswer, Guid>().GetQueryAsync())
                .ReturnsAsync(new List<QuizAnswer> {
            new QuizAnswer { QuestionId = questionId, AnswerText = "Answer A", IsCorrect = true }
                }.AsQueryable());

            _mapperMock.Setup(m => m.Map<List<QuizAnswerDto>>(It.IsAny<IEnumerable<QuizAnswer>>()))
                .Returns(new List<QuizAnswerDto>
                {
            new QuizAnswerDto { QuestionId = questionId, AnswerText = "Answer A", IsCorrect = true }
                });

            _unitOfWorkMock.Setup(u => u.CommitTransactionAsync()).Returns(Task.CompletedTask);

            // Act
            var result = await _quizService.CreateWithDetailsAsync(dto);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Quiz created successfully with details", result.Message);
            Assert.Single(result.Data.QuizQuestions);
            Assert.Single(result.Data.QuizQuestions.First().QuizAnswers);
        }

        [Fact]
        public async Task CreateWithDetailsAsync_SectionNotFound_ThrowsNotFoundException()
        {
            // Arrange
            var dto = new CreateQuizWithDetailsDto
            {
                SectionId = Guid.NewGuid(),
                QuizQuestions = new List<CreateQuizQuestionForQuizDto>()
            };

            _unitOfWorkMock.Setup(u => u.GetRepository<Section, Guid>().GetByIdAsync(dto.SectionId))
                           .ReturnsAsync((Section)null);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<NotFoundException>(() => _quizService.CreateWithDetailsAsync(dto));
            Assert.Equal("Section not found.", ex.Message);
        }

        [Fact]
        public async Task CreateWithDetailsAsync_CreatedQuizNotFound_ThrowsNotFoundException()
        {
            // Arrange
            var sectionId = Guid.NewGuid();
            var quizId = Guid.NewGuid();
            var questionId = Guid.NewGuid();

            var dto = new CreateQuizWithDetailsDto
            {
                SectionId = sectionId,
                QuizQuestions = new List<CreateQuizQuestionForQuizDto>
                {
                    new CreateQuizQuestionForQuizDto
                    {
                        Question = "Q1",
                        QuizAnswers = new List<CreateQuizAnswerForQuestionDto>
                        {
                            new CreateQuizAnswerForQuestionDto { AnswerText = "A", IsCorrect = true }
                        }
                    }
                }
            };

            var quiz = new Quiz { Id = quizId, SectionId = sectionId };

            var quizQuestionRepositoryMock = new Mock<IRepository<QuizQuestion, Guid>>();
            _unitOfWorkMock.Setup(u => u.GetRepository<QuizQuestion, Guid>())
                .Returns(quizQuestionRepositoryMock.Object);

            quizQuestionRepositoryMock.Setup(r => r.AddAsync(It.IsAny<QuizQuestion>()))
                .Returns(Task.CompletedTask);

            var quizAnswerRepositoryMock = new Mock<IRepository<QuizAnswer, Guid>>();
            _unitOfWorkMock.Setup(u => u.GetRepository<QuizAnswer, Guid>())
                .Returns(quizAnswerRepositoryMock.Object);

            quizAnswerRepositoryMock.Setup(r => r.AddAsync(It.IsAny<QuizAnswer>()))
                .Returns(Task.CompletedTask);


            _unitOfWorkMock.Setup(u => u.BeginTransactionAsync())
                .Returns(Task.CompletedTask);

            _unitOfWorkMock.Setup(u => u.GetRepository<Section, Guid>().GetByIdAsync(sectionId))
                .ReturnsAsync(new Section { Id = sectionId });

            _mapperMock.Setup(m => m.Map<Quiz>(dto))
                .Returns(quiz);

            _unitOfWorkMock.Setup(u => u.GetRepository<Quiz, Guid>().AddAsync(quiz))
                .Returns(Task.CompletedTask);

            _unitOfWorkMock.Setup(u => u.SaveChangesAsync())
                .ReturnsAsync(1);

            _mapperMock.Setup(m => m.Map<QuizQuestion>(It.IsAny<CreateQuizQuestionForQuizDto>()))
                .Returns(new QuizQuestion { Id = questionId, QuizId = quizId });

            _mapperMock.Setup(m => m.Map<QuizAnswer>(It.IsAny<CreateQuizAnswerForQuestionDto>()))
                .Returns(new QuizAnswer { Id = Guid.NewGuid(), QuestionId = questionId });

            _unitOfWorkMock
                .Setup(u => u.GetRepository<Quiz, Guid>().GetByIdAsync(
                    quizId,
                    It.IsAny<Expression<Func<Quiz, object>>>()))
                .ReturnsAsync((Quiz)null);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<NotFoundException>(() =>
                _quizService.CreateWithDetailsAsync(dto));

            Assert.Equal("Created quiz not found", ex.Message);
        }
    }
}
