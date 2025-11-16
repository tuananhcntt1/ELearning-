using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.QuizServices
{
    public class QuizService_DeleteAsync_UnitTests : QuizService_Base_UnitTests
    {
        private readonly Mock<IRepository<UserQuizAnswer, Guid>> _userQuizAnswerRepositoryMock;
        private readonly Mock<IRepository<QuizQuestion, Guid>> _quizQuestionRepositoryMock;
        private readonly Mock<IRepository<QuizAnswer, Guid>> _quizAnswerRepositoryMock;

        public QuizService_DeleteAsync_UnitTests()
        {
            _userQuizAnswerRepositoryMock = new Mock<IRepository<UserQuizAnswer, Guid>>();
            _quizQuestionRepositoryMock = new Mock<IRepository<QuizQuestion, Guid>>();
            _quizAnswerRepositoryMock = new Mock<IRepository<QuizAnswer, Guid>>();

            // Setup additional repositories in unit of work
            _unitOfWorkMock
                .Setup(u => u.GetRepository<UserQuizAnswer, Guid>())
                .Returns(_userQuizAnswerRepositoryMock.Object);
            _unitOfWorkMock
                .Setup(u => u.GetRepository<QuizQuestion, Guid>())
                .Returns(_quizQuestionRepositoryMock.Object);
            _unitOfWorkMock
                .Setup(u => u.GetRepository<QuizAnswer, Guid>())
                .Returns(_quizAnswerRepositoryMock.Object);
        }

        [Fact]
        public async Task DeleteAsync_ExistingQuiz_DeletesSuccessfully()
        {
            // Arrange
            var quizId = Guid.NewGuid();
            var quiz = new Quiz { Id = quizId, Title = "Test Quiz" };

            // Setup quiz repository
            _quizRepositoryMock.Setup(r => r.GetByIdAsync(quizId)).ReturnsAsync(quiz);
            _quizRepositoryMock.Setup(r => r.DeleteAsync(quiz)).Returns(Task.CompletedTask);

            // Setup mock data for related entities
            var userQuiz1 = new UserQuiz { Id = Guid.NewGuid(), QuizId = quizId };
            var userQuiz2 = new UserQuiz { Id = Guid.NewGuid(), QuizId = quizId };
            var userQuizzes = new List<UserQuiz> { userQuiz1, userQuiz2 }.AsQueryable();

            var userQuizAnswer1 = new UserQuizAnswer
            {
                Id = Guid.NewGuid(),
                UserQuizId = userQuiz1.Id,
            };
            var userQuizAnswer2 = new UserQuizAnswer
            {
                Id = Guid.NewGuid(),
                UserQuizId = userQuiz2.Id,
            };
            var userQuizAnswers = new List<UserQuizAnswer>
            {
                userQuizAnswer1,
                userQuizAnswer2,
            }.AsQueryable();

            var quizQuestion1 = new QuizQuestion { Id = Guid.NewGuid(), QuizId = quizId };
            var quizQuestion2 = new QuizQuestion { Id = Guid.NewGuid(), QuizId = quizId };
            var quizQuestions = new List<QuizQuestion>
            {
                quizQuestion1,
                quizQuestion2,
            }.AsQueryable();

            var quizAnswer1 = new QuizAnswer { Id = Guid.NewGuid(), QuestionId = quizQuestion1.Id };
            var quizAnswer2 = new QuizAnswer { Id = Guid.NewGuid(), QuestionId = quizQuestion2.Id };
            var quizAnswers = new List<QuizAnswer> { quizAnswer1, quizAnswer2 }.AsQueryable();

            // Setup repository queries
            _userQuizRepositoryMock.Setup(r => r.GetQueryAsync()).ReturnsAsync(userQuizzes);
            _userQuizAnswerRepositoryMock
                .Setup(r => r.GetQueryAsync())
                .ReturnsAsync(userQuizAnswers);
            _quizQuestionRepositoryMock.Setup(r => r.GetQueryAsync()).ReturnsAsync(quizQuestions);
            _quizAnswerRepositoryMock.Setup(r => r.GetQueryAsync()).ReturnsAsync(quizAnswers);

            // Setup delete operations
            _userQuizAnswerRepositoryMock
                .Setup(r => r.DeleteAsync(It.IsAny<UserQuizAnswer>()))
                .Returns(Task.CompletedTask);
            _userQuizRepositoryMock
                .Setup(r => r.DeleteAsync(It.IsAny<UserQuiz>()))
                .Returns(Task.CompletedTask);
            _quizAnswerRepositoryMock
                .Setup(r => r.DeleteAsync(It.IsAny<QuizAnswer>()))
                .Returns(Task.CompletedTask);
            _quizQuestionRepositoryMock
                .Setup(r => r.DeleteAsync(It.IsAny<QuizQuestion>()))
                .Returns(Task.CompletedTask);

            // Setup transaction methods
            _unitOfWorkMock.Setup(u => u.BeginTransactionAsync()).Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(u => u.CommitTransactionAsync()).Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);
            _unitOfWorkMock.Setup(u => u.HasActiveTransaction).Returns(true);

            // Act
            var result = await _quizService.DeleteAsync(quizId);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Quiz and all related records deleted successfully.", result.Message);

            // Verify all delete operations were called for each entity
            foreach (var userQuizAnswer in userQuizAnswers)
            {
                _userQuizAnswerRepositoryMock.Verify(
                    r => r.DeleteAsync(It.Is<UserQuizAnswer>(uqa => uqa.Id == userQuizAnswer.Id)),
                    Times.Once
                );
            }

            foreach (var userQuiz in userQuizzes)
            {
                _userQuizRepositoryMock.Verify(
                    r => r.DeleteAsync(It.Is<UserQuiz>(uq => uq.Id == userQuiz.Id)),
                    Times.Once
                );
            }

            foreach (var quizAnswer in quizAnswers)
            {
                _quizAnswerRepositoryMock.Verify(
                    r => r.DeleteAsync(It.Is<QuizAnswer>(qa => qa.Id == quizAnswer.Id)),
                    Times.Once
                );
            }

            foreach (var quizQuestion in quizQuestions)
            {
                _quizQuestionRepositoryMock.Verify(
                    r => r.DeleteAsync(It.Is<QuizQuestion>(qq => qq.Id == quizQuestion.Id)),
                    Times.Once
                );
            }

            _quizRepositoryMock.Verify(r => r.DeleteAsync(quiz), Times.Once);

            // Verify transaction handling
            _unitOfWorkMock.Verify(u => u.BeginTransactionAsync(), Times.Once);
            _unitOfWorkMock.Verify(u => u.CommitTransactionAsync(), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_QuizNotFound_ThrowsNotFoundException()
        {
            // Arrange
            var quizId = Guid.NewGuid();
            _quizRepositoryMock.Setup(r => r.GetByIdAsync(quizId)).ReturnsAsync((Quiz)null);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<NotFoundException>(
                () => _quizService.DeleteAsync(quizId)
            );

            Assert.Equal("Quiz not found", ex.Message);
        }
    }
}
