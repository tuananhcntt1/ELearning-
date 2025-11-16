using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using WebApp.Consts;
using WebApp.DTOs.Auth;
using WebApp.Exceptions.ApiClient;
using WebApp.Interfaces;
using WebApp.Services;

namespace ELearningUI.UnitTest.Services
{
    public class AuthServiceTests
    {
        private readonly Mock<IAuthApiClient> _authApiClientMock = new();
        private readonly Mock<IHttpContextAccessor> _httpContextAccessorMock = new();
        private readonly AuthService _authService;

        public AuthServiceTests()
        {
            _authService = new AuthService(_authApiClientMock.Object, _httpContextAccessorMock.Object);
        }

        private ClaimsPrincipal CreatePrincipalWithTokens(string accessToken, string refreshToken)
        {
            var claims = new List<Claim>
        {
            new("sub", "user1"),
            new(AuthConsts.AccessTokenClaimName, accessToken),
            new(AuthConsts.RefreshTokenClaimName, refreshToken)
        };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            return new ClaimsPrincipal(identity);
        }

        private string CreateJwt(string sub)
        {
            var token = new JwtSecurityToken(claims: new[] { new Claim("sub", sub) });
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        [Fact]
        public void GetAccessToken_WithClaim_ReturnsAccessToken()
        {
            var accessToken = "access123";
            var principal = CreatePrincipalWithTokens(accessToken, "refresh123");
            var context = new DefaultHttpContext { User = principal };

            _httpContextAccessorMock.Setup(x => x.HttpContext).Returns(context);

            var result = _authService.GetAccessToken();

            Assert.Equal(accessToken, result);
        }

        [Fact]
        public void GetAccessToken_WithoutHttpContext_ReturnsNull()
        {
            _httpContextAccessorMock.Setup(x => x.HttpContext).Returns((HttpContext?)null);

            var result = _authService.GetAccessToken();

            Assert.Null(result);
        }

        [Fact]
        public void GetRefreshToken_WithClaim_ReturnsRefreshToken()
        {
            var refreshToken = "refresh123";
            var principal = CreatePrincipalWithTokens("access123", refreshToken);
            var context = new DefaultHttpContext { User = principal };

            _httpContextAccessorMock.Setup(x => x.HttpContext).Returns(context);

            var result = _authService.GetRefreshToken();

            Assert.Equal(refreshToken, result);
        }

        [Fact]
        public async Task Login_WithValidTokens_ReturnsClaimsPrincipal()
        {
            var dto = new LoginDto("user", "pass");
            var resultDto = new AuthResultDto(CreateJwt("user"), "refresh123", 3600);

            _authApiClientMock.Setup(x => x.Login(dto)).ReturnsAsync(resultDto);

            var principal = await _authService.Login(dto);

            Assert.Equal("user", principal.FindFirst(ClaimTypes.Name)?.Value);
            Assert.Equal(resultDto.AccessToken, principal.FindFirst(AuthConsts.AccessTokenClaimName)?.Value);
            Assert.Equal(resultDto.RefreshToken, principal.FindFirst(AuthConsts.RefreshTokenClaimName)?.Value);
        }

        [Fact]
        public async Task Login_WithEmptyAccessToken_ThrowsApiResponseBodyException()
        {
            var dto = new LoginDto("user", "pass");
            var resultDto = new AuthResultDto("", "refresh123", 3600);

            _authApiClientMock.Setup(x => x.Login(dto)).ReturnsAsync(resultDto);

            await Assert.ThrowsAsync<ApiResponseBodyException>(() => _authService.Login(dto));
        }

        [Fact]
        public async Task Login_WithEmptyRefreshToken_ThrowsApiResponseBodyException()
        {
            var dto = new LoginDto("user", "pass");
            var resultDto = new AuthResultDto(CreateJwt("user"), "", 3600);

            _authApiClientMock.Setup(x => x.Login(dto)).ReturnsAsync(resultDto);

            await Assert.ThrowsAsync<ApiResponseBodyException>(() => _authService.Login(dto));
        }

        [Fact]
        public async Task Logout_CallsApiClientLogout()
        {
            var refreshToken = "refresh123";
            _authApiClientMock.Setup(x => x.Logout(refreshToken)).Returns(Task.CompletedTask).Verifiable();

            await _authService.Logout(refreshToken);

            _authApiClientMock.Verify();
        }

        [Fact]
        public async Task RefreshAccessToken_WithValidToken_UpdatesCookieAndReturnsAccessToken()
        {
            var context = new DefaultHttpContext();

            // ✅ Mock the authentication service (no need for AddCookie())
            var authServiceMock = new Mock<IAuthenticationService>();
            authServiceMock
                .Setup(x => x.SignInAsync(
                    context,
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    It.IsAny<ClaimsPrincipal>(),
                    It.IsAny<AuthenticationProperties>()
                ))
                .Returns(Task.CompletedTask)
                .Verifiable();

            var services = new ServiceCollection();
            services.AddSingleton<IAuthenticationService>(authServiceMock.Object);
            context.RequestServices = services.BuildServiceProvider();

            // Set user with refresh token
            var existingPrincipal = CreatePrincipalWithTokens("oldAccess", "refresh123");
            context.User = existingPrincipal;

            _httpContextAccessorMock.Setup(x => x.HttpContext).Returns(context);

            var newAccessToken = CreateJwt("user");
            var newRefreshToken = "newRefresh";
            var resultDto = new AuthResultDto(newAccessToken, newRefreshToken, 3600);

            _authApiClientMock
                .Setup(x => x.RefreshAccessToken("refresh123"))
                .ReturnsAsync(resultDto);

            var result = await _authService.RefreshAccessToken();

            Assert.Equal(newAccessToken, result);
            authServiceMock.Verify(); 
        }


        [Fact]
        public async Task RefreshAccessToken_WithoutRefreshToken_ThrowsUnauthorized()
        {
            var context = new DefaultHttpContext(); // No refresh token in claims
            context.User = new ClaimsPrincipal();

            _httpContextAccessorMock.Setup(x => x.HttpContext).Returns(context);

            var exception = await Assert.ThrowsAsync<ApiUnauthorizedException>(() => _authService.RefreshAccessToken());
            Assert.Contains("Session expired", exception.Message);
        }

        [Fact]
        public async Task RefreshAccessToken_WithEmptyTokens_ThrowsApiResponseBodyException()
        {
            var principal = CreatePrincipalWithTokens("oldAccess", "refresh123");
            var context = new DefaultHttpContext { User = principal };

            _httpContextAccessorMock.Setup(x => x.HttpContext).Returns(context);

            var resultDto = new AuthResultDto("", "", 3600);
            _authApiClientMock.Setup(x => x.RefreshAccessToken("refresh123")).ReturnsAsync(resultDto);

            await Assert.ThrowsAsync<ApiResponseBodyException>(() => _authService.RefreshAccessToken());
        }

        [Fact]
        public async Task RefreshAccessToken_WithNullHttpContext_ThrowsUnauthorized()
        {
            _httpContextAccessorMock.Setup(x => x.HttpContext).Returns((HttpContext?)null);

            await Assert.ThrowsAsync<ApiUnauthorizedException>(() => _authService.RefreshAccessToken());
        }
    }

}
