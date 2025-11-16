using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using WebApp.Consts;
using WebApp.DTOs.Auth;
using WebApp.Exceptions.ApiClient;
using WebApp.Interfaces;

namespace WebApp.Services
{
    public class AuthService : IAuthService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IAuthApiClient _authApiClient;

        public AuthService(IAuthApiClient authApiClient, IHttpContextAccessor accessor)
        {
            _httpContextAccessor = accessor;
            _authApiClient = authApiClient;
        }

        public string? GetAccessToken() =>
            _httpContextAccessor.HttpContext?.User.FindFirst(AuthConsts.AccessTokenClaimName)?.Value;

        public string? GetRefreshToken() =>
            _httpContextAccessor.HttpContext?.User.FindFirst(AuthConsts.RefreshTokenClaimName)?.Value;

        /// <summary>
        /// Refresh access token using refresh token in cookie then save the new access token in cookie.
        /// </summary>
        /// <returns>New access token</returns>
        public async Task<string> RefreshAccessToken()
        {
            var refreshToken = GetRefreshToken();

            if (string.IsNullOrEmpty(refreshToken))
                throw new ApiUnauthorizedException("Session expired. Please log in again.");

            AuthResultDto resultDto = await _authApiClient.RefreshAccessToken(refreshToken);

            if (string.IsNullOrEmpty(resultDto.AccessToken) || string.IsNullOrEmpty(resultDto.RefreshToken))
            {
                throw new ApiResponseBodyException("Access token or refresh token is null or empty.");
            }

            string newAccessToken = resultDto.AccessToken;
            string newRefreshToken = resultDto.RefreshToken;

            HttpContext? httpContext = _httpContextAccessor.HttpContext;
            if (httpContext != null)
            {
                ClaimsPrincipal claimsPrincipal = CreateClaimsPrincipalFromTokens(newAccessToken, newRefreshToken);
                await httpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    claimsPrincipal,
                    new AuthenticationProperties { IsPersistent = true }
                );
            }

            return newAccessToken;
        }

        private static ClaimsPrincipal CreateClaimsPrincipalFromTokens(string accessToken, string refreshToken)
        {
            var jwtHandler = new JwtSecurityTokenHandler();
            IEnumerable<Claim> extractedClaims = jwtHandler.ReadJwtToken(accessToken).Claims;

            List<Claim> claims = extractedClaims.ToList();

            Claim subClaim = extractedClaims.First(c => c.Type == "sub");
            claims.Add(new Claim(ClaimTypes.Name, subClaim.Value));

            claims.Add(new Claim(AuthConsts.AccessTokenClaimName, accessToken));
            claims.Add(new Claim(AuthConsts.RefreshTokenClaimName, refreshToken));

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            return new ClaimsPrincipal(identity);
        }

        public async Task<ClaimsPrincipal> Login(LoginDto inputDto)
        {
            AuthResultDto resultDto = await _authApiClient.Login(inputDto);

            if (string.IsNullOrEmpty(resultDto.AccessToken) || string.IsNullOrEmpty(resultDto.RefreshToken))
            {
                throw new ApiResponseBodyException("Access token or refresh token is null or empty.");
            }

            return CreateClaimsPrincipalFromTokens(resultDto.AccessToken, resultDto.RefreshToken);
        }

        public async Task Logout(string refreshToken)
        {
            await _authApiClient.Logout(refreshToken);
        }

        public async Task RequestResetPassword(string email)
        {
            await _authApiClient.RequestResetPassword(email);
        }

        public async Task ResetPassword(ResetPasswordDto inputDto)
        {
            await _authApiClient.ResetPassword(inputDto);
        }

        public async Task VerifyRegistration(ConfirmEmailDto inputDto)
        {
            await _authApiClient.VerifyRegister(inputDto);
        }
    }
}
