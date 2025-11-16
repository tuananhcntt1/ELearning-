using ELearningAPI.Application.DTOs.Auth;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using ELearningAPI.Domain.Settings;
using ELearningAPI.Infrastructure.Identity;
using ELearningAPI.Infrastructure.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Moq;
using System.Net;
//using static ELearning.UnitTest.Helpers.MockHelpers;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.AuthServices
{
    public class AuthService_Register_UnitTests
    {
        private readonly Mock<UserManager<ApplicationUser>> _userManagerMock;
        private readonly Mock<SignInManager<ApplicationUser>> _signInManagerMock;
        private readonly Mock<IConfiguration> _configMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IEmailService> _emailServiceMock;
        private readonly Mock<IEmailTemplateService> _emailTemplateServiceMock;
        private readonly Mock<IRepository<DomainUser, Guid>> _repoMock;
        private readonly Mock<IOptions<FrontendSettings>> _frontendSettingsMock;

        private readonly IAuthService _authService;
        private readonly ApplicationUser _testUser;
        private readonly string _userId = "b918bbaf-6bc9-4984-88ac-939c5c19c6a9";

        public AuthService_Register_UnitTests()
        {
            var userStoreMock = new Mock<IUserStore<ApplicationUser>>();
            _userManagerMock = new Mock<UserManager<ApplicationUser>>(
                userStoreMock.Object,
                null, null, null, null, null, null, null, null
            );

            _signInManagerMock = new Mock<SignInManager<ApplicationUser>>(
                _userManagerMock.Object,
                Mock.Of<IHttpContextAccessor>(),
                Mock.Of<IUserClaimsPrincipalFactory<ApplicationUser>>(),
                null, null, null, null
            );

            _configMock = new Mock<IConfiguration>();
            _configMock.Setup(x => x["Jwt:Key"]).Returns("YourSuperSecretKey123!@fdsafasdfsdaf#$%^&*()");
            _configMock.Setup(x => x["Jwt:Issuer"]).Returns("https://localhost");

            _repoMock = new Mock<IRepository<DomainUser, Guid>>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _emailServiceMock = new Mock<IEmailService>();
            _emailTemplateServiceMock = new Mock<IEmailTemplateService>();
            _frontendSettingsMock = new Mock<IOptions<FrontendSettings>>();
            _frontendSettingsMock.Setup(x => x.Value).Returns(new FrontendSettings
            {
                BaseUrl = "http://localhost:8010"
            });

            _testUser = new ApplicationUser
            {
                Id = Guid.Parse(_userId),
                UserName = "testuser@example.com",
                Email = "testuser@example.com",
            };

            _authService = new AuthService(
                _userManagerMock.Object,
                _signInManagerMock.Object,
                _unitOfWorkMock.Object,
                _configMock.Object,
                _frontendSettingsMock.Object,
                _emailServiceMock.Object,
                _emailTemplateServiceMock.Object
            );
        }

        [Fact]
        public async Task RegisterAsync_ValidRegisterDto_ShouldCreateUserAndAssignRole()
        {
            // Arrange
            var dto = new RegisterDto("testuser", "test@example.com", "Test@123");

            var user = new ApplicationUser
            {
                UserName = dto.Username,
                Email = dto.Email
            };
            ApplicationUser? capturedUser = null;

            _unitOfWorkMock.Setup(u => u.GetRepository<DomainUser, Guid>())
                 .Returns(_repoMock.Object);

            _userManagerMock.Setup(u => u.CreateAsync(It.IsAny<ApplicationUser>(), dto.Password))
                           .Callback<ApplicationUser, string>((user, _) => capturedUser = user)
                           .ReturnsAsync(IdentityResult.Success);

            _userManagerMock.Setup(u => u.AddToRoleAsync(It.IsAny<ApplicationUser>(), Roles.Default))
                           .ReturnsAsync(IdentityResult.Success);

            // Act
            var result = await _authService.RegisterAsync(dto);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(HttpStatusCode.Created, result.StatusCode);
            //Assert.NotEqual(Guid.Empty, result.Data);

            Assert.NotNull(capturedUser);
            Assert.Equal(dto.Username, capturedUser!.UserName);
            Assert.Equal(dto.Email, capturedUser.Email);

            _userManagerMock.Verify(u => u.CreateAsync(It.IsAny<ApplicationUser>(), dto.Password), Times.Once);
            _userManagerMock.Verify(u => u.AddToRoleAsync(It.IsAny<ApplicationUser>(), Roles.Default), Times.Once);
            _repoMock.Verify(r => r.AddAsync(It.IsAny<DomainUser>()), Times.Once);
            _unitOfWorkMock.Verify(u => u.BeginTransactionAsync(default), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(default), Times.Once);
            _unitOfWorkMock.Verify(u => u.CommitTransactionAsync(default), Times.Once);
        }

        [Fact]
        public async Task RegisterAsync_ShouldThrowValidationException_WhenUserCreationFails()
        {
            // Arrange
            var dto = new RegisterDto("testuser", "test@example.com", "Test@123");

            var identityError = new IdentityError { Description = "Email is already taken" };

            _userManagerMock
                .Setup(um => um.CreateAsync(It.IsAny<ApplicationUser>(), dto.Password))
                .ReturnsAsync(IdentityResult.Failed(identityError));

            // Act & Assert
            var ex = await Assert.ThrowsAsync<ValidationException>(() => _authService.RegisterAsync(dto));
            Assert.Contains("Email is already taken", ex.Message);
        }

        [Fact]
        public async Task RegisterAsync_ShouldThrowApplicationException_WhenRoleAssignmentFails()
        {
            // Arrange
            var dto = new RegisterDto("testuser", "test@example.com", "Test@123");

            var user = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = dto.Username,
                Email = dto.Email
            };

            _userManagerMock
                .Setup(um => um.CreateAsync(It.IsAny<ApplicationUser>(), dto.Password))
                .ReturnsAsync(IdentityResult.Success);

            _userManagerMock
                .Setup(um => um.IsInRoleAsync(It.IsAny<ApplicationUser>(), Roles.Default))
                .ReturnsAsync(false);

            _userManagerMock
                .Setup(um => um.AddToRoleAsync(It.IsAny<ApplicationUser>(), Roles.Default))
                .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Role not found" }));

            // Act & Assert
            var ex = await Assert.ThrowsAsync<ApplicationException>(() => _authService.RegisterAsync(dto));
            Assert.Contains("Role not found", ex.Message);
        }

    }
}

