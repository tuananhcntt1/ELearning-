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
using Microsoft.IdentityModel.JsonWebTokens;
using Moq;
using System.Net;
using System.Security.Claims;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.AuthServices
{
    public class AuthService_RefreshToken_UnitTests
    {
        private readonly Mock<UserManager<ApplicationUser>> _userManagerMock;
        private readonly Mock<SignInManager<ApplicationUser>> _signInManagerMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IConfiguration> _configMock;
        private readonly Mock<IEmailService> _emailServiceMock;
        private readonly Mock<IEmailTemplateService> _emailTemplateServiceMock;
        private readonly Mock<IOptions<FrontendSettings>> _frontendSettingsMock;

        private readonly AuthService _authService;

        public AuthService_RefreshToken_UnitTests()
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

            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _configMock = new Mock<IConfiguration>();
            _configMock.Setup(x => x["Jwt:Key"]).Returns("testkeytestkeytestkeytestkeytestkey");
            _configMock.Setup(x => x["Jwt:Issuer"]).Returns("https://localhost");
            _configMock.Setup(x => x["Jwt:Audience"]).Returns("https://localhost");
            _configMock.Setup(x => x["Jwt:AccessTokenExpiryMinutes"]).Returns("15");
            _configMock.Setup(x => x["Jwt:RefreshTokenExpiryDays"]).Returns("7");
            _configMock.Setup(x => x["Jwt:ValidateIssuer"]).Returns("false");
            _configMock.Setup(x => x["Jwt:ValidateAudience"]).Returns("false");
            _configMock.Setup(x => x["Jwt:ClockSkewMinutes"]).Returns("1");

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

        private string GenerateValidRefreshToken(Guid userId)
        {
            var key = System.Text.Encoding.UTF8.GetBytes(_configMock.Object["Jwt:Key"]);
            var creds = new Microsoft.IdentityModel.Tokens.SigningCredentials(
                new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(key),
                Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var now = DateTime.UtcNow;
            var exp = now.AddDays(7);

            var token = new System.IdentityModel.Tokens.Jwt.JwtSecurityToken(
                issuer: _configMock.Object["Jwt:Issuer"],
                audience: _configMock.Object["Jwt:Audience"],
                claims: claims,
                notBefore: now,
                expires: exp,
                signingCredentials: creds
            );
            return new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler().WriteToken(token);
        }

        [Fact]
        public async Task RefreshTokenAsync_NullOrEmptyToken_ThrowsBadRequest()
        {
            await Assert.ThrowsAsync<BadRequestException>(() => _authService.RefreshTokenAsync(null));
            await Assert.ThrowsAsync<BadRequestException>(() => _authService.RefreshTokenAsync(""));
            await Assert.ThrowsAsync<BadRequestException>(() => _authService.RefreshTokenAsync("   "));
        }

        [Fact]
        public async Task RefreshTokenAsync_InvalidToken_ThrowsUnauthorized()
        {
            // Not a JWT
            await Assert.ThrowsAsync<UnauthorizedException>(() => _authService.RefreshTokenAsync("notajwt"));
        }

        [Fact]
        public async Task RefreshTokenAsync_MissingUserIdClaim_ThrowsUnauthorized()
        {
            // Create a token with no NameIdentifier claim
            var key = System.Text.Encoding.UTF8.GetBytes(_configMock.Object["Jwt:Key"]);
            var creds = new Microsoft.IdentityModel.Tokens.SigningCredentials(
                new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(key),
                Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256);

            var now = DateTime.UtcNow;
            var exp = now.AddDays(7);

            var token = new System.IdentityModel.Tokens.Jwt.JwtSecurityToken(
                issuer: _configMock.Object["Jwt:Issuer"],
                audience: _configMock.Object["Jwt:Audience"],
                claims: new List<Claim> { new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()) },
                notBefore: now,
                expires: exp,
                signingCredentials: creds
            );
            var badToken = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler().WriteToken(token);

            await Assert.ThrowsAsync<UnauthorizedException>(() => _authService.RefreshTokenAsync(badToken));
        }

        [Fact]
        public async Task RefreshTokenAsync_UserNotFound_ThrowsNotFound()
        {
            var userId = Guid.NewGuid();
            var refreshToken = GenerateValidRefreshToken(userId);

            _userManagerMock.Setup(x => x.FindByIdAsync(userId.ToString()))
                .ReturnsAsync((ApplicationUser)null);

            await Assert.ThrowsAsync<NotFoundException>(() => _authService.RefreshTokenAsync(refreshToken));
        }

        [Fact]
        public async Task RefreshTokenAsync_StoredTokenMismatch_ThrowsBadRequest()
        {
            var userId = Guid.NewGuid();
            var refreshToken = GenerateValidRefreshToken(userId);
            var user = new ApplicationUser { Id = userId, UserName = "user" };

            _userManagerMock.Setup(x => x.FindByIdAsync(userId.ToString()))
                .ReturnsAsync(user);
            _userManagerMock.Setup(x => x.GetAuthenticationTokenAsync(user, "MyApp", "RefreshToken"))
                .ReturnsAsync("different-token");

            await Assert.ThrowsAsync<BadRequestException>(() => _authService.RefreshTokenAsync(refreshToken));
        }

        [Fact]
        public async Task RefreshTokenAsync_Success_ReturnsNewTokens()
        {
            var userId = Guid.NewGuid();
            var refreshToken = GenerateValidRefreshToken(userId);
            var user = new ApplicationUser { Id = userId, UserName = "user" };

            _userManagerMock.Setup(x => x.FindByIdAsync(userId.ToString()))
                .ReturnsAsync(user);
            _userManagerMock.Setup(x => x.GetAuthenticationTokenAsync(user, "MyApp", "RefreshToken"))
                .ReturnsAsync(refreshToken);
            _userManagerMock.Setup(x => x.GetRolesAsync(user)).ReturnsAsync(new List<string> { "User" });
            _userManagerMock.Setup(x => x.RemoveAuthenticationTokenAsync(user, "MyApp", "RefreshToken"))
                .ReturnsAsync(IdentityResult.Success);
            _userManagerMock.Setup(x => x.SetAuthenticationTokenAsync(user, "MyApp", "RefreshToken", It.IsAny<string>()))
                .ReturnsAsync(IdentityResult.Success);
            _userManagerMock.Setup(x => x.UpdateAsync(user)).ReturnsAsync(IdentityResult.Success);

            var result = await _authService.RefreshTokenAsync(refreshToken);

            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
            Assert.Equal("Tokens refreshed for user user", result.Message);
            Assert.Equal(HttpStatusCode.Created, result.StatusCode);
            Assert.NotNull(result.Data);
            Assert.False(string.IsNullOrWhiteSpace(result.Data.AccessToken));
            Assert.False(string.IsNullOrWhiteSpace(result.Data.RefreshToken));
            Assert.True(result.Data.ExpiresInSeconds > 0);
        }
    }
}