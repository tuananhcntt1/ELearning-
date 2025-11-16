using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Enums;
using ELearningAPI.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace ELearningAPI.Infrastructure.Services
{
    public class IdentityRoleService(UserManager<ApplicationUser> userManager) : IRoleService
    {
        public bool IsUserInRole(Guid userId, string roleName)
        {
            var user = userManager.Users.FirstOrDefault(u => u.Id == userId);
            if (user == null) return false;
            return userManager.IsInRoleAsync(user, roleName).GetAwaiter().GetResult();
        }

        public IEnumerable<string> GetRoles(Guid userId)
        {
            var user = userManager.FindByIdAsync(userId.ToString()).GetAwaiter().GetResult();
            if (user == null) return Enumerable.Empty<string>();
            return userManager.GetRolesAsync(user).GetAwaiter().GetResult();
        }

        public async Task UpdateRolesAsync(Guid userId, IEnumerable<string> newRoles, CancellationToken cancellation)
        {
            var user = await userManager.FindByIdAsync(userId.ToString())
                ?? throw new KeyNotFoundException("User not found.");

            var validRoles = Enum.GetNames(typeof(UserRole))
                                 .Select(r => r.ToLowerInvariant())
                                 .ToHashSet();

            var invalid = newRoles
                .Where(r => !validRoles.Contains(r.Trim().ToLowerInvariant()))
                .ToList();

            if (invalid.Any())
                throw new ValidationException($"Invalid role(s): {string.Join(", ", invalid)}");

            var currentRoles = await userManager.GetRolesAsync(user);
            var removeResult = await userManager.RemoveFromRolesAsync(user, currentRoles);
            if (!removeResult.Succeeded)
                throw new ApplicationException($"Failed to remove existing roles: {string.Join(", ", removeResult.Errors.Select(e => e.Description))}");

            var addResult = await userManager.AddToRolesAsync(user, newRoles);
            if (!addResult.Succeeded)
                throw new ApplicationException($"Failed to add new roles: {string.Join(", ", addResult.Errors.Select(e => e.Description))}");
        }

    }
}
