using System.Linq.Expressions;
using ELearningAPI.Application.DTOs.QuizAnswer;
using ELearningAPI.Application.DTOs.QuizQuestion;
using ELearningAPI.Domain.Entities;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.QuizQuestionServices
{
    public class QuizQuestionService_GetAllWithDetailsAsync_UnitTests : QuizQuestionService_Base_UnitTests
    {
        public QuizQuestionService_GetAllWithDetailsAsync_UnitTests()
        {
        }

        [Fact]
        public async Task GetAllWithDetailsAsync_ReturnsAllQuizQuestionsWithDetails()
        {
            // Arrange
            var question1Id = Guid.NewGuid();
            var question2Id = Guid.NewGuid();
            var answer1Id = Guid.NewGuid();
            var answer2Id = Guid.NewGuid();

            var questions = new List<QuizQuestion> 
            { 
                new QuizQuestion { 
                    Id = question1Id, 
                    Question = "Question 1",
                    QuizAnswers = new List<QuizAnswer> {
                        new QuizAnswer { Id = answer1Id, AnswerText = "Answer 1", IsCorrect = true }
                    }
                },
                new QuizQuestion { 
                    Id = question2Id, 
                    Question = "Question 2",
                    QuizAnswers = new List<QuizAnswer> {
                        new QuizAnswer { Id = answer2Id, AnswerText = "Answer 2", IsCorrect = false }
                    }
                }
            };
            
            var questionDtos = new List<QuizQuestionDto> 
            { 
                new QuizQuestionDto { 
                    Id = question1Id,
                    Question = "Question 1",
                    QuizAnswers = new List<QuizAnswerDto> {
                        new QuizAnswerDto { Id = answer1Id, AnswerText = "Answer 1", IsCorrect = true }
                    }
                },
                new QuizQuestionDto { 
                    Id = question2Id,
                    Question = "Question 2",
                    QuizAnswers = new List<QuizAnswerDto> {
                        new QuizAnswerDto { Id = answer2Id, AnswerText = "Answer 2", IsCorrect = false }
                    }
                }
            };

            _quizQuestionRepositoryMock
                .Setup(r => r.GetQueryAsync(It.IsAny<Expression<Func<QuizQuestion, object>>>()))
                .ReturnsAsync(questions.AsQueryable());
            _mapperMock.Setup(m => m.Map<IEnumerable<QuizQuestionDto>>(It.IsAny<IEnumerable<QuizQuestion>>()))
                .Returns(questionDtos);

            // Act
            var result = await _quizQuestionService.GetAllWithDetailsAsync();

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Equal(2, result.Data.Count());
            Assert.Contains(result.Data, q => q.Question == "Question 1");
            Assert.Contains(result.Data, q => q.Question == "Question 2");
            
            // Verify answers are included in each question
            var question1 = result.Data.First(q => q.Question == "Question 1");
            Assert.NotNull(question1.QuizAnswers);
            Assert.Single(question1.QuizAnswers);
            Assert.Contains(question1.QuizAnswers, a => a.AnswerText == "Answer 1" && a.IsCorrect);
            
            var question2 = result.Data.First(q => q.Question == "Question 2");
            Assert.NotNull(question2.QuizAnswers);
            Assert.Single(question2.QuizAnswers);
            Assert.Contains(question2.QuizAnswers, a => a.AnswerText == "Answer 2" && !a.IsCorrect);
            
            // Verify repository call
            _quizQuestionRepositoryMock.Verify(
                r => r.GetQueryAsync(It.IsAny<Expression<Func<QuizQuestion, object>>>()), 
                Times.Once);
        }

        [Fact]
        public async Task GetAllWithDetailsAsync_WithQuizId_ReturnsFilteredQuestionsWithDetails()
        {
            // Arrange
            var quizId = Guid.NewGuid();
            var questionId = Guid.NewGuid();
            var answerId = Guid.NewGuid();
            
            var questions = new List<QuizQuestion> 
            { 
                new QuizQuestion { 
                    Id = questionId, 
                    Question = "Question 1", 
                    QuizId = quizId,
                    QuizAnswers = new List<QuizAnswer> {
                        new QuizAnswer { Id = answerId, AnswerText = "Answer 1", IsCorrect = true }
                    }
                }
            };
            
            var questionDtos = new List<QuizQuestionDto> 
            { 
                new QuizQuestionDto { 
                    Id = questionId,
                    Question = "Question 1",
                    QuizAnswers = new List<QuizAnswerDto> {
                        new QuizAnswerDto { Id = answerId, AnswerText = "Answer 1", IsCorrect = true }
                    }
                }
            };

            _quizRepositoryMock
        .Setup(r => r.GetByIdAsync(quizId))
        .ReturnsAsync(new Quiz { Id = quizId, Title = "Test Quiz" });

            _quizQuestionRepositoryMock
                .Setup(r => r.GetQueryAsync(It.IsAny<Expression<Func<QuizQuestion, object>>>()))
                .ReturnsAsync(questions.AsQueryable());
            _mapperMock.Setup(m => m.Map<IEnumerable<QuizQuestionDto>>(It.IsAny<IEnumerable<QuizQuestion>>()))
                .Returns(questionDtos);

            // Act
            var result = await _quizQuestionService.GetAllWithDetailsAsync(quizId);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Single(result.Data);
            
            var question = result.Data.First();
            Assert.Equal("Question 1", question.Question);
            
            // Verify answers are included
            Assert.NotNull(question.QuizAnswers);
            Assert.Single(question.QuizAnswers);
            Assert.Contains(question.QuizAnswers, a => a.AnswerText == "Answer 1" && a.IsCorrect);
            
            // Verify repository call
            _quizQuestionRepositoryMock.Verify(
                r => r.GetQueryAsync(It.IsAny<Expression<Func<QuizQuestion, object>>>()), 
                Times.Once);
                 _quizRepositoryMock.Verify(
        r => r.GetByIdAsync(quizId),
        Times.Once);
        }
    }
}