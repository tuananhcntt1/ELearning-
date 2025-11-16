using WebApp.Consts;
using WebApp.DTOs.Auth;
using WebApp.Interfaces;

namespace WebApp.ApiClients
{
    public class AuthApiClient : BaseApiClient, IAuthApiClient
    {
        public AuthApiClient(HttpClient httpClient, IConfiguration config)
            : base(httpClient, config) { }

        public async Task<AuthResultDto> RefreshAccessToken(string refreshToken)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, "auth/refresh")
            {
                Headers = { { AuthConsts.RefreshTokenHeaderName, refreshToken } },
            };
            using HttpResponseMessage response = await _httpClient.SendAsync(request);
            return await GetResultData<AuthResultDto>(response);
        }

        public async Task<AuthResultDto> Login(LoginDto inputDto)
        {
            return await PostAsync<LoginDto, AuthResultDto>($"auth/login", inputDto);
        }

        public async Task Logout(string refreshToken)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, "auth/logout")
            {
                Headers = { { AuthConsts.RefreshTokenHeaderName, refreshToken } },
            };
            using HttpResponseMessage response = await _httpClient.SendAsync(request);
            await EnsureSuccess(response);
        }

        public async Task RequestResetPassword(string email)
        {
            await PostWithNoResultDataAsync("auth/password/forgot", email);
        }

        public async Task ResetPassword(ResetPasswordDto inputDto)
        {
            await PostWithNoResultDataAsync("auth/password/reset", inputDto);
        }

        public async Task VerifyRegister(ConfirmEmailDto inputDto)
        {
            await PostWithNoResultDataAsync("auth/confirm-email", inputDto);
        }
    }
}
