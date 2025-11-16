using System.Linq;
using ELearningAPI.Application.DTOs.QuizQuestion;
using ELearningAPI.Domain.Entities;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.QuizQuestionServices
{
    public class QuizQuestionService_GetAllAsync_UnitTests : QuizQuestionService_Base_UnitTests
    {
        public QuizQuestionService_GetAllAsync_UnitTests() { }

        [Fact]
        public async Task GetAllAsync_ReturnsAllQuizQuestions()
        {
            // Arrange
            var questions = new List<QuizQuestion>
            {
                new QuizQuestion { Id = Guid.NewGuid(), Question = "Question 1" },
                new QuizQuestion { Id = Guid.NewGuid(), Question = "Question 2" },
            };

            var questionDtos = new List<QuizQuestionDto>
            {
                new QuizQuestionDto { Question = "Question 1" },
                new QuizQuestionDto { Question = "Question 2" },
            };

            _quizQuestionRepositoryMock
                .Setup(r => r.GetQueryAsync())
                .ReturnsAsync(questions.AsQueryable());
            _mapperMock
                .Setup(m =>
                    m.Map<IEnumerable<QuizQuestionDto>>(It.IsAny<IEnumerable<QuizQuestion>>())
                )
                .Returns(questionDtos);

            // Act
            var result = await _quizQuestionService.GetAllAsync();

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Equal(2, result.Data.Count());
            Assert.Contains(result.Data, q => q.Question == "Question 1");
            Assert.Contains(result.Data, q => q.Question == "Question 2");

            // Verify repository call
            _quizQuestionRepositoryMock.Verify(r => r.GetQueryAsync(), Times.Once);
        }

        [Fact]
        public async Task GetAllAsync_WithQuizId_ReturnsFilteredQuestions()
        {
            // Arrange
            var quizId = Guid.NewGuid();
            var questions = new List<QuizQuestion>
            {
                new QuizQuestion
                {
                    Id = Guid.NewGuid(),
                    Question = "Question 1",
                    QuizId = quizId,
                },
            };

            var questionDtos = new List<QuizQuestionDto>
            {
                new QuizQuestionDto { Question = "Question 1" },
            };

            _quizQuestionRepositoryMock
                .Setup(r => r.GetQueryAsync())
                .ReturnsAsync(questions.AsQueryable());
            _mapperMock
                .Setup(m =>
                    m.Map<IEnumerable<QuizQuestionDto>>(It.IsAny<IEnumerable<QuizQuestion>>())
                )
                .Returns(questionDtos);

            // Act
            var result = await _quizQuestionService.GetAllAsync(quizId);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Single(result.Data);
            Assert.Equal("Question 1", result.Data.First().Question);

            // Verify repository call
            _quizQuestionRepositoryMock.Verify(r => r.GetQueryAsync(), Times.Once);
        }
    }
}
