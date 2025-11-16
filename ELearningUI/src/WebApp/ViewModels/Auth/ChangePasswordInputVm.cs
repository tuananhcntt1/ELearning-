using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApp.ViewModels.Auth
{
    public class ChangePasswordInputVm
    {
        public required string Username { get; set; }

        [DisplayName("Current password")]
        public string CurrentPassword { get; set; } = string.Empty;

        [DisplayName("New password")]
        [RegularExpression(
            @"^(?=.*[A-Z])(?=.*[a-z]).{8,}$",
            ErrorMessage = "Password must be at least 8 characters long, contain at least one uppercase letter, and one lowercase letter."
        )]
        public string NewPassword { get; set; } = string.Empty;

        [DisplayName("Confirm password")]
        [Compare("NewPassword", ErrorMessage = "Confirm password must match new password.")]
        [NotMapped]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
