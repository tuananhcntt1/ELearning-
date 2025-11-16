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
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Xunit;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.AuthServices
{
    public class AuthService_Login_UnitTests
    {
        private readonly Mock<UserManager<ApplicationUser>> _userManagerMock;
        private readonly Mock<SignInManager<ApplicationUser>> _signInManagerMock;
        private readonly Mock<IConfiguration> _configMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IEmailService> _emailServiceMock;
        private readonly Mock<IEmailTemplateService> _emailTemplateServiceMock;
        private readonly Mock<IOptions<FrontendSettings>> _frontendSettingsMock;

        private readonly IAuthService _authService;

        public AuthService_Login_UnitTests()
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
            _configMock.Setup(x => x["Jwt:Audience"]).Returns("https://localhost");
            _configMock.Setup(x => x["Jwt:AccessTokenExpiryMinutes"]).Returns("15");
            _configMock.Setup(x => x["Jwt:RefreshTokenExpiryDays"]).Returns("7");
            _configMock.Setup(x => x["Jwt:ValidateIssuer"]).Returns("false");
            _configMock.Setup(x => x["Jwt:ValidateAudience"]).Returns("false");
            _configMock.Setup(x => x["Jwt:ClockSkewMinutes"]).Returns("1");

            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _emailServiceMock = new Mock<IEmailService>();
            _emailTemplateServiceMock = new Mock<IEmailTemplateService>();
            _frontendSettingsMock = new Mock<IOptions<FrontendSettings>>();
            _frontendSettingsMock.Setup(x => x.Value).Returns(new FrontendSettings
            {
                BaseUrl = "http://localhost:8010"
            });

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
        public async Task LoginAsync_MissingUsernameOrPassword_ThrowsValidationException()
        {
            var dto1 = new LoginDto("", "password");
            var dto2 = new LoginDto("username", "");
            var dto3 = new LoginDto("", "");

            await Assert.ThrowsAsync<ValidationException>(() => _authService.LoginAsync(dto1));
            await Assert.ThrowsAsync<ValidationException>(() => _authService.LoginAsync(dto2));
            await Assert.ThrowsAsync<ValidationException>(() => _authService.LoginAsync(dto3));
        }

        [Fact]
        public async Task LoginAsync_UserNotFound_ThrowsUnauthorizedException()
        {
            _userManagerMock.Setup(x => x.FindByNameAsync("user")).ReturnsAsync((ApplicationUser)null);

            var dto = new LoginDto("user", "pass");
            var ex = await Assert.ThrowsAsync<UnauthorizedException>(() => _authService.LoginAsync(dto));
            Assert.Contains("Invalid username or password", ex.Message);
        }

        [Fact]
        public async Task LoginAsync_EmailNotConfirmed_ThrowsUnauthorizedException()
        {
            var user = new ApplicationUser { UserName = "user", Email = "user@example.com" };
            _userManagerMock.Setup(x => x.FindByNameAsync("user")).ReturnsAsync(user);
            _userManagerMock.Setup(x => x.IsEmailConfirmedAsync(user)).ReturnsAsync(false);

            var dto = new LoginDto("user", "pass");
            var ex = await Assert.ThrowsAsync<UnauthorizedException>(() => _authService.LoginAsync(dto));
            Assert.Contains("not confirmed", ex.Message);
        }

        [Fact]
        public async Task LoginAsync_IncorrectPassword_ThrowsUnauthorizedException()
        {
            var user = new ApplicationUser { UserName = "user", Email = "user@example.com" };
            _userManagerMock.Setup(x => x.FindByNameAsync("user")).ReturnsAsync(user);
            _userManagerMock.Setup(x => x.IsEmailConfirmedAsync(user)).ReturnsAsync(true);
            _signInManagerMock.Setup(x => x.CheckPasswordSignInAsync(user, "pass", true))
                              .ReturnsAsync(SignInResult.Failed);

            var dto = new LoginDto("user", "pass");
            var ex = await Assert.ThrowsAsync<UnauthorizedException>(() => _authService.LoginAsync(dto));
            Assert.Contains("Invalid username or password", ex.Message);
        }

        [Fact]
        public async Task LoginAsync_ValidCredentials_ReturnsSuccess()
        {
            var user = new ApplicationUser { UserName = "user", Email = "user@example.com" };
            _userManagerMock.Setup(x => x.FindByNameAsync("user")).ReturnsAsync(user);
            _userManagerMock.Setup(x => x.IsEmailConfirmedAsync(user)).ReturnsAsync(true);
            _signInManagerMock.Setup(x => x.CheckPasswordSignInAsync(user, "pass", true))
                              .ReturnsAsync(SignInResult.Success);
            _userManagerMock.Setup(x => x.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Admin" });
            _userManagerMock.Setup(x => x.RemoveAuthenticationTokenAsync(user, It.IsAny<string>(), It.IsAny<string>()))
                            .ReturnsAsync(IdentityResult.Success);
            _userManagerMock.Setup(x => x.SetAuthenticationTokenAsync(user, It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
                            .ReturnsAsync(IdentityResult.Success);
            _userManagerMock.Setup(x => x.UpdateAsync(user)).ReturnsAsync(IdentityResult.Success);

            var dto = new LoginDto("user", "pass");
            var result = await _authService.LoginAsync(dto);

            Assert.True(result.IsSuccess);
            Assert.Contains("logged in successfully", result.Message);
            Assert.NotNull(result.Data.AccessToken);
            Assert.NotNull(result.Data.RefreshToken);
            Assert.True(result.Data.ExpiresInSeconds > 0);
        }

        [Fact]
        public async Task LoginAsync_UpdateUserFails_ThrowsApplicationException()
        {
            var user = new ApplicationUser { UserName = "user", Email = "user@example.com" };
            _userManagerMock.Setup(x => x.FindByNameAsync("user")).ReturnsAsync(user);
            _userManagerMock.Setup(x => x.IsEmailConfirmedAsync(user)).ReturnsAsync(true);
            _signInManagerMock.Setup(x => x.CheckPasswordSignInAsync(user, "pass", true))
                              .ReturnsAsync(SignInResult.Success);
            _userManagerMock.Setup(x => x.GetRolesAsync(user)).ReturnsAsync(new List<string>());
            _userManagerMock.Setup(x => x.RemoveAuthenticationTokenAsync(user, It.IsAny<string>(), It.IsAny<string>()))
                            .ReturnsAsync(IdentityResult.Success);
            _userManagerMock.Setup(x => x.SetAuthenticationTokenAsync(user, It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
                            .ReturnsAsync(IdentityResult.Success);
            _userManagerMock.Setup(x => x.UpdateAsync(user))
                            .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Update failed" }));

            var dto = new LoginDto("user", "pass");
            var ex = await Assert.ThrowsAsync<ApplicationException>(() => _authService.LoginAsync(dto));
            Assert.Contains("Failed to save refresh token: Update failed", ex.Message);
        }
    }
}