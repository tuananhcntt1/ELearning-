// IAuthService.cs
using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using ELearningAPI.Application.DTOs.Auth;
using ELearningAPI.Application.Response;

namespace ELearningAPI.Application.Services.Interfaces
{
    public interface IAuthService
    {
        /// <returns>New user’s ID</returns>
        Task<ApiResponse<Guid>> RegisterAsync(RegisterDto dto, CancellationToken ct = default);

        /// <returns>Access + refresh tokens, roles, errors</returns>
        Task<ApiResponse<AuthResultDto>> LoginAsync(LoginDto dto, CancellationToken ct = default);

        /// <summary>
        /// Refreshes both access and refresh tokens.
        /// </summary>
        Task<ApiResponse<AuthResultDto>> RefreshTokenAsync(
            string refreshToken,
            CancellationToken ct = default
        );

        /// <summary>
        /// Revoke (blacklist) the given refresh token.
        /// </summary>
        Task<ApiResponse> LogoutAsync(
            string refreshToken,
            CancellationToken ct = default);

        /// <returns>Email confirmation token</returns>
        Task<ApiResponse<string>> GenerateEmailConfirmationTokenAsync(
            Guid userId,
            CancellationToken ct = default
        );

        /// <summary>
        /// Confirms a user's email by token.
        /// </summary>
        Task<ApiResponse> ConfirmEmailAsync(ConfirmEmailDto dto, CancellationToken ct = default);

        /// <returns>Password reset token</returns>
        Task<ApiResponse<string>> GeneratePasswordResetTokenAsync(string email, CancellationToken ct = default);

        /// <summary>
        /// Resets a user's password using a reset token.
        /// </summary>
        Task<ApiResponse> ResetPasswordAsync(ResetPasswordDto dto, CancellationToken ct = default);

        Task<ApiResponse> ChangePasswordAsync(
            string userId,
            ChangePasswordDto dto,
            CancellationToken ct = default
        );
        // ==== External login (e.g., Google, Facebook) ====

        // /// <returns>Access + refresh tokens, roles, errors</returns>
        // Task<AuthResultDto> ExternalLoginAsync(ExternalAuthDto dto, CancellationToken ct = default);
    }
}
