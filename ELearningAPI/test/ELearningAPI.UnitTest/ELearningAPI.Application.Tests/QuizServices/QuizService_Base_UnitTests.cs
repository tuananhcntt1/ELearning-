using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Application.Services;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.QuizServices
{
    public class QuizService_Base_UnitTests
    {
        protected readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
        protected readonly Mock<IMapper> _mapperMock = new();
        protected readonly Mock<ICurrentUserService> _currentUserServiceMock = new();
        protected readonly Mock<IRepository<Quiz, Guid>> _quizRepositoryMock = new();
        protected readonly Mock<IRepository<UserQuiz, Guid>> _userQuizRepositoryMock = new();
        protected readonly QuizService _quizService;
        public QuizService_Base_UnitTests()
        {
            _unitOfWorkMock.Setup(u => u.GetRepository<Quiz, Guid>())
                .Returns(_quizRepositoryMock.Object);
            _unitOfWorkMock.Setup(u => u.GetRepository<UserQuiz, Guid>())
               .Returns(_userQuizRepositoryMock.Object);
            _quizService = new QuizService(_unitOfWorkMock.Object, _mapperMock.Object);
        }
    }
}
