using System.Linq.Expressions;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Domain.Entities;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.QuizQuestionServices
{
    public class QuizQuestionService_DeleteAsync_UnitTests : QuizQuestionService_Base_UnitTests
    {
        public QuizQuestionService_DeleteAsync_UnitTests() { }

        [Fact]
        public async Task DeleteAsync_ValidId_ReturnsSuccess()
        {
            var id = Guid.NewGuid();
            var quizId = Guid.NewGuid();
            var quizAnswer = new QuizAnswer { Id = Guid.NewGuid() };

            var quizQuestion = new QuizQuestion
            {
                Id = id,
                QuizId = quizId,
                QuizAnswers = new List<QuizAnswer> { quizAnswer }
            };

            var quiz = new Quiz { Id = quizId, TotalQuestion = 2 };

            var userQuizAnswers = new List<UserQuizAnswer>().AsQueryable(); // no submissions

            _quizQuestionRepositoryMock
                .Setup(r => r.GetByIdAsync(id, It.IsAny<Expression<Func<QuizQuestion, object>>[]>()))
                .ReturnsAsync(quizQuestion);

            _quizRepositoryMock
                .Setup(r => r.GetByIdAsync(quizId))
                .ReturnsAsync(quiz);

            _userQuizAnswerRepositoryMock
                .Setup(r => r.GetQueryAsync())
                .ReturnsAsync(userQuizAnswers);

            _quizRepositoryMock
                .Setup(r => r.UpdateAsync(It.IsAny<Quiz>()))
                .Returns(Task.CompletedTask);

            _quizQuestionRepositoryMock
                .Setup(r => r.DeleteAsync(quizQuestion))
                .Returns(Task.CompletedTask);

            _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            // Act
            var result = await _quizQuestionService.DeleteAsync(id);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Quiz question deleted successfully", result.Message);
        }

        [Fact]
        public async Task DeleteAsync_QuizQuestionNotFound_ThrowsNotFoundException()
        {
            var id = Guid.NewGuid();

            _quizQuestionRepositoryMock
                .Setup(r => r.GetByIdAsync(id, It.IsAny<Expression<Func<QuizQuestion, object>>[]>()))
                .ReturnsAsync((QuizQuestion)null);

            var exception = await Assert.ThrowsAsync<NotFoundException>(() =>
                _quizQuestionService.DeleteAsync(id)
            );

            Assert.Equal("Quiz question not found", exception.Message);
        }
        [Fact]
        public async Task DeleteAsync_QuizNotFound_ThrowsNotFoundException()
        {
            var id = Guid.NewGuid();
            var quizId = Guid.NewGuid();

            var quizQuestion = new QuizQuestion { Id = id, QuizId = quizId };

            _quizQuestionRepositoryMock
                .Setup(r => r.GetByIdAsync(id, It.IsAny<Expression<Func<QuizQuestion, object>>[]>()))
                .ReturnsAsync(quizQuestion);

            _quizRepositoryMock
                .Setup(r => r.GetByIdAsync(quizId))
                .ReturnsAsync((Quiz)null);

            var exception = await Assert.ThrowsAsync<NotFoundException>(() =>
                _quizQuestionService.DeleteAsync(id)
            );

            Assert.Equal("Quiz not found", exception.Message);
        }
        [Fact]
        public async Task DeleteAsync_QuizHasOnlyOneQuestion_ThrowsBadRequestException()
        {
            var id = Guid.NewGuid();
            var quizId = Guid.NewGuid();
            var quiz = new Quiz { Id = quizId, TotalQuestion = 1 };

            var quizQuestion = new QuizQuestion
            {
                Id = id,
                QuizId = quizId,
                QuizAnswers = new List<QuizAnswer>()
            };

            _quizQuestionRepositoryMock
                .Setup(r => r.GetByIdAsync(id, It.IsAny<Expression<Func<QuizQuestion, object>>[]>()))
                .ReturnsAsync(quizQuestion);

            _quizRepositoryMock
                .Setup(r => r.GetByIdAsync(quizId))
                .ReturnsAsync(quiz);

            var exception = await Assert.ThrowsAsync<BadRequestException>(() =>
                _quizQuestionService.DeleteAsync(id)
            );

            Assert.Equal("Cannot delete the last question of a quiz. Please delete the quiz instead.", exception.Message);
        }
        [Fact]
        public async Task DeleteAsync_QuizQuestionHasSubmissions_ThrowsBadRequestException()
        {
            var id = Guid.NewGuid();
            var quizId = Guid.NewGuid();
            var quizAnswer = new QuizAnswer { Id = Guid.NewGuid() };

            var quizQuestion = new QuizQuestion
            {
                Id = id,
                QuizId = quizId,
                QuizAnswers = new List<QuizAnswer> { quizAnswer }
            };

            var quiz = new Quiz { Id = quizId, TotalQuestion = 2 };

            var userQuizAnswers = new List<UserQuizAnswer>
                {
                    new() { QuizAnswer = quizAnswer }
                }.AsQueryable();

            _quizQuestionRepositoryMock
                .Setup(r => r.GetByIdAsync(id, It.IsAny<Expression<Func<QuizQuestion, object>>[]>()))
                .ReturnsAsync(quizQuestion);

            _quizRepositoryMock
                .Setup(r => r.GetByIdAsync(quizId))
                .ReturnsAsync(quiz);

            _userQuizAnswerRepositoryMock
                .Setup(r => r.GetQueryAsync())
                .ReturnsAsync(userQuizAnswers);

            var exception = await Assert.ThrowsAsync<BadRequestException>(() =>
                _quizQuestionService.DeleteAsync(id)
            );

            Assert.Equal("Cannot delete a quiz question that has submissions.", exception.Message);
        }



        [Fact]
        public async Task DeleteAsync_UserQuizAnswersCollection_ChecksCorrectRelationship()
        {
            // Arrange
            var id = Guid.NewGuid();
            var quizId = Guid.NewGuid();
            var answerId = Guid.NewGuid();

            // Create a quiz answer
            var quizAnswer = new QuizAnswer { Id = answerId, AnswerText = "Test Answer", IsCorrect = true };

            // Create a UserQuizAnswer that references this quiz answer
            var userQuizAnswer = new UserQuizAnswer
            {
                Id = Guid.NewGuid(),
                QuizAnswerId = answerId,
                QuizAnswer = quizAnswer
            };

            // Create the quiz question with UserQuizAnswers collection populated
            var quizQuestion = new QuizQuestion
            {
                Id = id,
                QuizId = quizId,
                Question = "Test Question",
                QuizAnswers = new List<QuizAnswer> { quizAnswer },
                UserQuizAnswers = new List<UserQuizAnswer> { userQuizAnswer }
            };

            var quiz = new Quiz { Id = quizId, TotalQuestion = 2 };

            // Set up query for UserQuizAnswers that returns our test data
            var userQuizAnswers = new List<UserQuizAnswer> { userQuizAnswer }.AsQueryable();

            _quizQuestionRepositoryMock
                .Setup(r => r.GetByIdAsync(id, It.IsAny<Expression<Func<QuizQuestion, object>>[]>()))
                .ReturnsAsync(quizQuestion);

            _quizRepositoryMock
                .Setup(r => r.GetByIdAsync(quizId))
                .ReturnsAsync(quiz);

            _userQuizAnswerRepositoryMock
                .Setup(r => r.GetQueryAsync())
                .ReturnsAsync(userQuizAnswers);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<BadRequestException>(
                () => _quizQuestionService.DeleteAsync(id)
            );

            // Verify the correct exception is thrown
            Assert.Equal("Cannot delete a quiz question that has submissions.", exception.Message);

            // Verify the relationship between QuizQuestion and UserQuizAnswers was properly checked
            _userQuizAnswerRepositoryMock.Verify(r => r.GetQueryAsync(), Times.Once);
        }

    }
}