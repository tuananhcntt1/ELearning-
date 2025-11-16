using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebApp.DTOs.Enums;

namespace WebApp.ViewModels.User
{
    public class UpdateUserForAdminVm
    {
        // --- Read-only Display Fields ---
        public Guid Id { get; set; }

        public DateTime CreatedDate { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime? LastModified { get; set; }

        public Guid? LastModifiedBy { get; set; }

        public string? Username { get; set; }

        public string? Email { get; set; }

        public string FullName { get; set; } = string.Empty;

        public DateTime? DateOfBirth { get; set; }

        public string Address { get; set; } = string.Empty;

        public List<string> Roles { get; set; } = new();

        public Dictionary<string, string> AvailableRoles { get; set; } =
            new()
            {
                { UserRole.User.ToString(), "User" },
                { UserRole.Admin.ToString(), "Admin" }
            };

        public string? OriginalTitle { get; set; }
    }
}
