
using AutoMapper;
using ELearningAPI.Application.Services;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.UserServices;

public abstract class UserService_Base_UnitTests
{
    protected readonly Mock<IUnitOfWork> _unitOfWorkMock;
    protected readonly Mock<IMapper> _mapperMock;
    protected readonly Mock<ICurrentUserService> _currentUserServiceMock;
    protected readonly Mock<IAuthService> _authServiceMock;
    protected readonly Mock<IRoleService> _roleServiceMock;
    protected readonly Mock<IIdentityService> _identityServiceMock;
    protected readonly Mock<IRepository<DomainUser, Guid>> _userRepositoryMock;
    protected readonly UserService _userService;

    protected UserService_Base_UnitTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _mapperMock = new Mock<IMapper>();
        _currentUserServiceMock = new Mock<ICurrentUserService>();
        _authServiceMock = new Mock<IAuthService>();
        _roleServiceMock = new Mock<IRoleService>();
        _identityServiceMock = new Mock<IIdentityService>();
        _userRepositoryMock = new Mock<IRepository<DomainUser, Guid>>();

        _unitOfWorkMock.Setup(u => u.GetRepository<DomainUser, Guid>())
            .Returns(_userRepositoryMock.Object);

        _userService = new UserService(
            _unitOfWorkMock.Object,
            _mapperMock.Object,
            _currentUserServiceMock.Object,
            _authServiceMock.Object,
            _roleServiceMock.Object,
            _identityServiceMock.Object
        );
    }
}