using ELearningAPI.Application.DTOs.Auth;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Services.Interfaces;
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

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.AuthServices
{
    public class AuthService_ChangePassword_UnitTests
    {
        private readonly Mock<UserManager<ApplicationUser>> _userManagerMock;
        private readonly Mock<SignInManager<ApplicationUser>> _signInManagerMock;
        private readonly Mock<IConfiguration> _configMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IEmailService> _emailServiceMock;
        private readonly Mock<IEmailTemplateService> _emailTemplateServiceMock;
        private readonly Mock<IOptions<FrontendSettings>> _frontendSettingsMock;

        private readonly IAuthService _authService;
        private readonly ApplicationUser _testUser;
        private readonly string _userId = "b918bbaf-6bc9-4984-88ac-939c5c19c6a9";

        public AuthService_ChangePassword_UnitTests()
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
        public async Task ChangePasswordAsync_WhenSuccessful_ShouldReturnSuccessResponse()
        {
            var changePasswordDto = new ChangePasswordDto("OldPass123!", "NewPass123!");

            _userManagerMock.Setup(um => um.FindByIdAsync(_userId)).ReturnsAsync(_testUser);

            _userManagerMock
                .Setup(um =>
                    um.ChangePasswordAsync(
                        It.IsAny<ApplicationUser>(),
                        It.IsAny<string>(),
                        It.IsAny<string>()
                    )
                )
                .ReturnsAsync(IdentityResult.Success);

            var result = await _authService.ChangePasswordAsync(_userId, changePasswordDto);

            Assert.NotNull(result);
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
            Assert.Equal("Password changed successfully", result.Message);
        }

        [Fact]
        public async Task ChangePasswordAsync_WhenUserNotFound_ShouldThrowNotFoundException()
        {
            var changePasswordDto = new ChangePasswordDto(
                CurrentPassword: "OldPass123!",
                NewPassword: "NewPass123!"
            );

            _userManagerMock
                .Setup(um => um.FindByIdAsync(_userId))
                .ReturnsAsync((ApplicationUser)null);

            await Assert.ThrowsAsync<NotFoundException>(
                () => _authService.ChangePasswordAsync(_userId, changePasswordDto)
            );
        }

        [Fact]
        public async Task ChangePasswordAsync_WhenPasswordChangeFails_ShouldThrowValidationException()
        {
            var changePasswordDto = new ChangePasswordDto(
                CurrentPassword: "OldPass123!",
                NewPassword: "NewPass123!"
            );

            _userManagerMock.Setup(um => um.FindByIdAsync(_userId)).ReturnsAsync(_testUser);

            _userManagerMock
                .Setup(um =>
                    um.ChangePasswordAsync(
                        It.IsAny<ApplicationUser>(),
                        It.IsAny<string>(),
                        It.IsAny<string>()
                    )
                )
                .ReturnsAsync(
                    IdentityResult.Failed(
                        new IdentityError { Description = "Current password is incorrect" }
                    )
                );

            var exception = await Assert.ThrowsAsync<ValidationException>(
                () => _authService.ChangePasswordAsync(_userId, changePasswordDto)
            );

            Assert.Equal("Current password is incorrect", exception.Message);
        }
    }
}
