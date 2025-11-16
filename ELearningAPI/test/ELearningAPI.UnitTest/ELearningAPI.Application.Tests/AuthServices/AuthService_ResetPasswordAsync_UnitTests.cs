using ELearningAPI.Application.DTOs.Auth;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Interfaces;
using ELearningAPI.Domain.Settings;
using ELearningAPI.Infrastructure.Identity;
using ELearningAPI.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.AuthServices
{
    public class AuthService_ResetPasswordAsync_UnitTests
    {
        private readonly Mock<UserManager<ApplicationUser>> _userManagerMock;
        private readonly IAuthService _authService;

        public AuthService_ResetPasswordAsync_UnitTests()
        {
            _userManagerMock = MockUserManager();

            var signInManager = CreateSignInManager(_userManagerMock.Object);
            var unitOfWorkMock = Mock.Of<IUnitOfWork>();
            var configMock = Mock.Of<IConfiguration>();
            var frontendSettingsMock = Options.Create(new FrontendSettings());
            var emailServiceMock = Mock.Of<IEmailService>();
            var templateServiceMock = Mock.Of<IEmailTemplateService>();

            _authService = new AuthService(
                _userManagerMock.Object,
                signInManager,
                unitOfWorkMock,
                configMock,
                frontendSettingsMock,
                emailServiceMock,
                templateServiceMock
            );
        }

        private static Mock<UserManager<ApplicationUser>> MockUserManager()
        {
            var store = new Mock<IUserStore<ApplicationUser>>();
            return new Mock<UserManager<ApplicationUser>>(
                store.Object, null, null, null, null, null, null, null, null);
        }

        private static SignInManager<ApplicationUser> CreateSignInManager(UserManager<ApplicationUser> userManager)
        {
            var contextAccessor = new Mock<IHttpContextAccessor>();
            var claimsFactory = new Mock<IUserClaimsPrincipalFactory<ApplicationUser>>();
            var options = new Mock<IOptions<IdentityOptions>>();
            var logger = new Mock<ILogger<SignInManager<ApplicationUser>>>();
            var schemes = new Mock<IAuthenticationSchemeProvider>();
            var confirmation = new Mock<IUserConfirmation<ApplicationUser>>();

            return new SignInManager<ApplicationUser>(
                userManager,
                contextAccessor.Object,
                claimsFactory.Object,
                options.Object,
                logger.Object,
                schemes.Object,
                confirmation.Object
            );
        }

        [Fact]
        public async Task ResetPasswordAsync_ShouldReturnSuccess_WhenResetSucceeds()
        {
            // Arrange
            var userId = Guid.NewGuid().ToString();
            var user = new ApplicationUser { Id = Guid.Parse(userId) };

            var dto = new ResetPasswordDto(userId, "valid-token", "NewP@ssword123");

            _userManagerMock.Setup(x => x.FindByIdAsync(userId))
                .ReturnsAsync(user);

            _userManagerMock.Setup(x => x.ResetPasswordAsync(user, dto.Token, dto.NewPassword))
                .ReturnsAsync(IdentityResult.Success);

            // Act
            var result = await _authService.ResetPasswordAsync(dto);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Password reset successfully", result.Message);
        }

        [Fact]
        public async Task ResetPasswordAsync_ShouldThrowNotFound_WhenUserDoesNotExist()
        {
            // Arrange
            var dto = new ResetPasswordDto(Guid.NewGuid().ToString(), "any-token", "NewP@ssword123");

            _userManagerMock.Setup(x => x.FindByIdAsync(dto.UserId))
                .ReturnsAsync((ApplicationUser)null);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<NotFoundException>(() =>
                _authService.ResetPasswordAsync(dto));

            Assert.Equal("User not found.", ex.Message);
        }

        [Fact]
        public async Task ResetPasswordAsync_ShouldThrowApplicationException_WhenResetFails()
        {
            // Arrange
            var userId = Guid.NewGuid().ToString();
            var user = new ApplicationUser { Id = Guid.Parse(userId) };

            var dto = new ResetPasswordDto(userId, "invalid-token", "weak");

            var identityResult = IdentityResult.Failed(
                new IdentityError { Description = "Invalid token" },
                new IdentityError { Description = "Password does not meet complexity" });

            _userManagerMock.Setup(x => x.FindByIdAsync(dto.UserId))
                .ReturnsAsync(user);

            _userManagerMock.Setup(x => x.ResetPasswordAsync(user, dto.Token, dto.NewPassword))
                .ReturnsAsync(identityResult);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<ApplicationException>(() =>
                _authService.ResetPasswordAsync(dto));

            Assert.Contains("Failed to reset password", ex.Message);
            Assert.Contains("Invalid token", ex.Message);
            Assert.Contains("Password does not meet complexity", ex.Message);
        }
    }
}
