using AutoMapper;
using ELearningAPI.Application.Services;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Interfaces;
using Moq;
using System;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.UserQuizServices
{
    public abstract class UserQuizService_Base_UnitTests
    {
        protected readonly Mock<IUnitOfWork> _unitOfWorkMock;
        protected readonly Mock<IMapper> _mapperMock;
        protected readonly Mock<ICurrentUserService> _currentUserServiceMock;
        protected readonly UserQuizService _userQuizService;

        protected UserQuizService_Base_UnitTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _mapperMock = new Mock<IMapper>();
            _currentUserServiceMock = new Mock<ICurrentUserService>();
            
            // Set up current user service with default values
            _currentUserServiceMock.Setup(x => x.UserId).Returns(Guid.NewGuid());
            _currentUserServiceMock.Setup(x => x.Roles).Returns(new[] { "User" });
            
            // Set up common UnitOfWork behavior
            _unitOfWorkMock.Setup(u => u.SaveChangesAsync())
                .ReturnsAsync(1);
            
            _unitOfWorkMock.Setup(u => u.BeginTransactionAsync())
                .Returns(Task.CompletedTask);
                
            _unitOfWorkMock.Setup(u => u.CommitTransactionAsync())
                .Returns(Task.CompletedTask);
                
            _unitOfWorkMock.Setup(u => u.RollbackTransactionAsync())
                .Returns(Task.CompletedTask);
                
            _unitOfWorkMock.Setup(u => u.HasActiveTransaction)
                .Returns(true);
            
            // Initialize the service under test
            _userQuizService = new UserQuizService(
                _unitOfWorkMock.Object,
                _mapperMock.Object,
                _currentUserServiceMock.Object
            );
        }
        
        // Helper method to set up admin user
        protected void SetUpAdminUser()
        {
            _currentUserServiceMock.Setup(x => x.Roles).Returns(new[] { "Admin" });
        }
        
        // Helper method to set up regular user
        protected void SetUpRegularUser(Guid userId)
        {
            _currentUserServiceMock.Setup(x => x.UserId).Returns(userId);
            _currentUserServiceMock.Setup(x => x.Roles).Returns(new[] { "User" });
        }
        
        // Helper method for mapping setup
        protected void SetupMapping<TSource, TDestination>(TSource source, TDestination destination)
        {
            _mapperMock.Setup(m => m.Map<TDestination>(source))
                .Returns(destination);
        }
    }
}