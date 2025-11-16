using Castle.Components.DictionaryAdapter.Xml;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using ELearningAPI.Domain.Settings;
using ELearningAPI.Infrastructure.Identity;
using ELearningAPI.Infrastructure.Services;
using ELearningAPI.UnitTest.Helpers.MockData;
using ELearningAPI.UnitTest.Helpers.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Moq;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.AuthServices
{
    public class AuthService_Logout_UnitTests
    {
        private readonly Mock<UserManager<ApplicationUser>> _userManagerMock;
        private readonly Mock<SignInManager<ApplicationUser>> _signInManagerMock;
        private readonly Mock<IConfiguration> _configMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IEmailService> _emailServiceMock;
        private readonly Mock<IEmailTemplateService> _emailTemplateServiceMock;
        private readonly Mock<IOptions<FrontendSettings>> _frontendSettingsMock;
        private readonly AuthService _authService;

        public AuthService_Logout_UnitTests()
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
            _configMock
                .Setup(x => x["Jwt:Key"])
                .Returns("YourSuperSecretKey123!@fdsafasdfsdaf#$%^&*()");
            _configMock.Setup(x => x["Jwt:Issuer"]).Returns("https://localhost:5285");
            _configMock.Setup(x => x["Jwt:Audience"]).Returns("https://localhost:5285");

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
        public async Task LogoutAsync_WhenValidRefreshToken_ShouldRevokeAndReturnSuccess()
        {
            // Arrange
            var userId = Guid.NewGuid().ToString();
            var user = new ApplicationUser { Id = Guid.Parse(userId) };
            DateTime created;
            var refreshToken = TokenService.CreateRefreshToken(user, out created);

            _userManagerMock.Setup(um => um.FindByIdAsync(userId))
                            .ReturnsAsync(user);
            _userManagerMock.Setup(um => um.GetAuthenticationTokenAsync(user,
                                            AuthenticationDataHelper.LOGIN_PROVIDER,
                                            AuthenticationDataHelper.TOKEN_NAME))
                            .ReturnsAsync(refreshToken);
            _userManagerMock.Setup(um => um.RemoveAuthenticationTokenAsync(user,
                                            AuthenticationDataHelper.LOGIN_PROVIDER,
                                            AuthenticationDataHelper.TOKEN_NAME))
                            .ReturnsAsync(IdentityResult.Success);
            _userManagerMock.Setup(um => um.UpdateAsync(user))
                            .ReturnsAsync(IdentityResult.Success);

            // Act
            var result = await _authService.LogoutAsync(refreshToken);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Logged out", result.Message);
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);

            _userManagerMock.Verify(um => um.RemoveAuthenticationTokenAsync(user,
                                     AuthenticationDataHelper.LOGIN_PROVIDER,
                                     AuthenticationDataHelper.TOKEN_NAME),
                                     Times.Once);
            _userManagerMock.Verify(um => um.UpdateAsync(user), Times.Once);
        }

        [Fact]
        public async Task LogoutAsync_WhenNullOrEmptyRefreshToken_ShouldReturnSuccessWithoutRevoke()
        {
            // Act
            var result1 = await _authService.LogoutAsync(null!);
            var result2 = await _authService.LogoutAsync("");
            var result3 = await _authService.LogoutAsync("   ");

            // Assert
            foreach (var res in new[] { result1, result2, result3 })
            {
                Assert.NotNull(res);
                Assert.Equal("Logged out", res.Message);
                Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            }

        }

        [Fact]
        public async Task LogoutAsync_WhenMismatchedRefreshToken_ShouldReturnSuccessWithoutRevoke()
        {
            // Arrange
            var userId = Guid.NewGuid().ToString();
            var user = new ApplicationUser { Id = Guid.Parse(userId) };
            DateTime created;
            var validToken = TokenService.CreateRefreshToken(user, out created);

            _userManagerMock.Setup(um => um.FindByIdAsync(userId))
                            .ReturnsAsync(user);
            // Stored token is different
            _userManagerMock.Setup(um => um.GetAuthenticationTokenAsync(user,
                                            AuthenticationDataHelper.LOGIN_PROVIDER,
                                            AuthenticationDataHelper.TOKEN_NAME))
                            .ReturnsAsync("some-other-token");

            // Act
            var result = await _authService.LogoutAsync(validToken);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Logged out", result.Message);
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);

            // Should never remove or update since tokens didn't match
            _userManagerMock.Verify(
                um => um.RemoveAuthenticationTokenAsync(It.IsAny<ApplicationUser>(),
                                                       It.IsAny<string>(),
                                                       It.IsAny<string>()),
                Times.Never);
            _userManagerMock.Verify(um => um.UpdateAsync(It.IsAny<ApplicationUser>()), Times.Never);
        }

        [Fact]
        public async Task LogoutAsync_WhenUserNotFound_ShouldReturnSuccessWithoutRevoke()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var user = new ApplicationUser { Id = userId };

            DateTime created;
            var refreshToken = TokenService.CreateRefreshToken(user, out created);

            _userManagerMock
                .Setup(um => um.FindByIdAsync(userId.ToString()))
                .ReturnsAsync((ApplicationUser?)null);

            // Act
            var result = await _authService.LogoutAsync(refreshToken);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Logged out", result.Message);
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);

            _userManagerMock.Verify(
                um => um.RemoveAuthenticationTokenAsync(
                    It.IsAny<ApplicationUser>(),
                    It.IsAny<string>(),
                    It.IsAny<string>()),
                Times.Never);
            _userManagerMock.Verify(
                um => um.UpdateAsync(It.IsAny<ApplicationUser>()),
                Times.Never);
        }

        [Fact]
        public async Task LogoutAsync_WhenUpdateRefreshTokenFails_ShouldLogAndReturnSuccess()
        {
            // Arrange
            var userId = Guid.NewGuid().ToString();
            var user = new ApplicationUser { Id = Guid.Parse(userId) };
            DateTime created;
            var refreshToken = TokenService.CreateRefreshToken(user, out created);

            _userManagerMock.Setup(um => um.FindByIdAsync(userId))
                            .ReturnsAsync(user);
            _userManagerMock.Setup(um => um.GetAuthenticationTokenAsync(user,
                                            AuthenticationDataHelper.LOGIN_PROVIDER,
                                            AuthenticationDataHelper.TOKEN_NAME))
                            .ReturnsAsync(refreshToken);
            _userManagerMock.Setup(um => um.RemoveAuthenticationTokenAsync(user,
                                            AuthenticationDataHelper.LOGIN_PROVIDER,
                                            AuthenticationDataHelper.TOKEN_NAME))
                            .ReturnsAsync(IdentityResult.Success);
            // Simulate update failure
            var failure = IdentityResult.Failed(new IdentityError { Description = "DB down" });
            _userManagerMock.Setup(um => um.UpdateAsync(user))
                            .ReturnsAsync(failure);

            // Act
            var result = await _authService.LogoutAsync(refreshToken);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Logged out", result.Message);
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);

            // We still attempted revoke + update once
            _userManagerMock.Verify(um => um.RemoveAuthenticationTokenAsync(user,
                                     AuthenticationDataHelper.LOGIN_PROVIDER,
                                     AuthenticationDataHelper.TOKEN_NAME),
                                     Times.Once);
            _userManagerMock.Verify(um => um.UpdateAsync(user), Times.Once);
        }
    }
}
