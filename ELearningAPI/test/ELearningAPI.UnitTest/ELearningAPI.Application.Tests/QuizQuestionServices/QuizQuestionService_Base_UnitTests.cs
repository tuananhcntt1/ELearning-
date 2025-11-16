using AutoMapper;
using ELearningAPI.Application.Services;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.QuizQuestionServices
{
    public class QuizQuestionService_Base_UnitTests
    {
        protected readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
        protected readonly Mock<IMapper> _mapperMock = new();
        protected readonly Mock<IRepository<QuizQuestion, Guid>> _quizQuestionRepositoryMock =
            new();
        protected readonly Mock<IRepository<Quiz, Guid>> _quizRepositoryMock = new();
        protected readonly QuizQuestionService _quizQuestionService;
        protected readonly Mock<IRepository<UserQuizAnswer, Guid>> _userQuizAnswerRepositoryMock = new();

        public QuizQuestionService_Base_UnitTests()
        {
            _unitOfWorkMock
                .Setup(u => u.GetRepository<QuizQuestion, Guid>())
                .Returns(_quizQuestionRepositoryMock.Object);
            _unitOfWorkMock
                .Setup(u => u.GetRepository<Quiz, Guid>())
                .Returns(_quizRepositoryMock.Object);
            _unitOfWorkMock
                .Setup(u => u.GetRepository<UserQuizAnswer, Guid>())
                .Returns(_userQuizAnswerRepositoryMock.Object);
            _quizQuestionService = new QuizQuestionService(
                _unitOfWorkMock.Object,
                _mapperMock.Object
            );
        }
    }
}
