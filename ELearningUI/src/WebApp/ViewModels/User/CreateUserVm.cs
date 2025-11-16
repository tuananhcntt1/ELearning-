using System.ComponentModel.DataAnnotations;
using WebApp.DTOs.Enums;

namespace WebApp.ViewModels.User
{
    public class CreateUserVm
    {
        public string Username { get; set; } = string.Empty;

        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [RegularExpression(
            @"^(?=.*[A-Z])(?=.*[a-z]).{8,}$",
            ErrorMessage = "Password must be at least 8 characters long, contain at least one uppercase letter, and one lowercase letter."
        )]
        public string Password { get; set; } = string.Empty;

        public string? FullName { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }

        public string? Address { get; set; }

        public List<UserRole> Roles { get; set; } = new();

        // For rendering roles in a select list in the form
        public Dictionary<string, string> AvailableRoles { get; set; } =
            new()
            {
                { UserRole.User.ToString(), "User" },
                { UserRole.Admin.ToString(), "Admin" }
            };

    }
}
