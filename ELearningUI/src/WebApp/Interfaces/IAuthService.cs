using System.Security.Claims;
using WebApp.DTOs.Auth;

namespace WebApp.Interfaces
{
    public interface IAuthService
    {
        string? GetAccessToken();

        string? GetRefreshToken();

        Task<string> RefreshAccessToken();

        Task<ClaimsPrincipal> Login(LoginDto LoginDto);

        Task Logout(string refreshToken);

        Task RequestResetPassword(string email);

        Task ResetPassword(ResetPasswordDto inputDto);

        Task VerifyRegistration(ConfirmEmailDto inputDto);
    }
}
