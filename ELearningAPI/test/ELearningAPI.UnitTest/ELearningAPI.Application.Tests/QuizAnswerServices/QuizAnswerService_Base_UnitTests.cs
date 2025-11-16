using AutoMapper;
using ELearningAPI.Application.Services;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.QuizAnswerServices
{
    public class QuizAnswerService_Base_UnitTests
    {
        protected readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
        protected readonly Mock<IMapper> _mapperMock = new();
        protected readonly Mock<IRepository<QuizAnswer, Guid>> _quizAnswerRepositoryMock =
            new();
        protected readonly Mock<IRepository<QuizQuestion, Guid>> _quizQuestionRepositoryMock =
            new();
        protected readonly QuizAnswerService _quizAnswerService;
        protected readonly Mock<IRepository<UserQuizAnswer, Guid>> _userQuizAnswerRepositoryMock = new();


        public QuizAnswerService_Base_UnitTests()
        {
            _unitOfWorkMock
                .Setup(u => u.GetRepository<QuizAnswer, Guid>())
                .Returns(_quizAnswerRepositoryMock.Object);
            _unitOfWorkMock
                .Setup(u => u.GetRepository<QuizQuestion, Guid>())
                .Returns(_quizQuestionRepositoryMock.Object);
            _unitOfWorkMock
                .Setup(u => u.GetRepository<UserQuizAnswer, Guid>())
                .Returns(_userQuizAnswerRepositoryMock.Object);
            _quizAnswerService = new QuizAnswerService(
                _unitOfWorkMock.Object,
                _mapperMock.Object
            );
        }
    }
}