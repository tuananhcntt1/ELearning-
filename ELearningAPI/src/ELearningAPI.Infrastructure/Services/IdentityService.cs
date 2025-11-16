using ELearningAPI.Application.DTOs.Auth;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Response;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using System.Net;

namespace ELearningAPI.Infrastructure.Services
{
    public class IdentityService(UserManager<ApplicationUser> userManager) : IIdentityService
    {
        private readonly UserManager<ApplicationUser> _userManager = userManager;
        public async Task<RegisterDto?> GetUserByIdAsync(Guid userId, CancellationToken cancellation = default)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null) return null;

            return new RegisterDto(
                Username: user.UserName!,
                Email: user.Email!,
                Password: user.PasswordHash!
            );
        }
        public async Task SetLockoutAsync(Guid userId, bool enableLockout, DateTimeOffset? lockoutEnd)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString())
                ?? throw new NotFoundException("User not found.");

            await _userManager.SetLockoutEnabledAsync(user, enableLockout);
            if (lockoutEnd.HasValue)
                await _userManager.SetLockoutEndDateAsync(user, lockoutEnd.Value);
        }
        public async Task<ApiResponse> DeleteUserAsync(Guid userId, CancellationToken cancellation = default)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
                return ApiResponse.ErrorResponse(
                    $"User '{userId}' not found.",
                    HttpStatusCode.NotFound);

            var roles = await _userManager.GetRolesAsync(user);
            if (roles.Any())
            {
                var rr = await _userManager.RemoveFromRolesAsync(user, roles);
                if (!rr.Succeeded)
                {
                    var e = string.Join("; ", rr.Errors.Select(x => x.Description));
                    return ApiResponse.ErrorResponse(
                        $"Failed to remove roles: {e}",
                        HttpStatusCode.InternalServerError);
                }
            }

            var dr = await _userManager.DeleteAsync(user);
            if (!dr.Succeeded)
            {
                var e = string.Join("; ", dr.Errors.Select(x => x.Description));
                return ApiResponse.ErrorResponse(
                    $"Failed to delete user: {e}",
                    HttpStatusCode.InternalServerError);
            }

            return ApiResponse.SuccessResponse("User deleted from Identity.");
        }

        public async Task SetEmailConfirmedAsync(Guid userId, bool confirmed, CancellationToken cancellation = default)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString()) ?? throw new NotFoundException("User not found.");
            user.EmailConfirmed = confirmed;
            await _userManager.UpdateAsync(user);
        }
    }
}
