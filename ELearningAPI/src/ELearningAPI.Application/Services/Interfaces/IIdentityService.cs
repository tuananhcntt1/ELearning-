using ELearningAPI.Application.DTOs.Auth;
using ELearningAPI.Application.Response;

namespace ELearningAPI.Application.Services.Interfaces;
public interface IIdentityService
{
    Task SetLockoutAsync(Guid userId, bool enableLockout, DateTimeOffset? lockoutEnd);
    Task<ApiResponse> DeleteUserAsync(Guid userId, CancellationToken cancellation = default);
    Task<RegisterDto?> GetUserByIdAsync(Guid userId, CancellationToken cancellation = default);
    Task SetEmailConfirmedAsync(Guid userId, bool confirmed, CancellationToken cancellation = default);

}