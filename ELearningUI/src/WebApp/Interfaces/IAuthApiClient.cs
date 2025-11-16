using WebApp.DTOs.Auth;

namespace WebApp.Interfaces
{
    public interface IAuthApiClient
    {
        Task<AuthResultDto> RefreshAccessToken(string refreshToken);

        Task<AuthResultDto> Login(LoginDto LoginDto);

        Task Logout(string refreshToken);

        Task RequestResetPassword(string email);

        Task ResetPassword(ResetPasswordDto inputDto);

        Task VerifyRegister(ConfirmEmailDto inputDto);
    }
}
