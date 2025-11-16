using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApp.ViewModels.Auth
{
    public class RegisterInputVm
    {
        public required string Username { get; set; }

        [EmailAddress]
        public required string Email { get; set; }

        [RegularExpression(
            @"^(?=.*[A-Z])(?=.*[a-z]).{8,}$",
            ErrorMessage = "Password must be at least 8 characters long, contain at least one uppercase letter, and one lowercase letter."
        )]
        public required string Password { get; set; }

        [DisplayName("Confirm password")]
        [Compare("Password", ErrorMessage = "Confirm Password must match Password.")]
        [NotMapped]
        public required string ConfirmPassword { get; set; }
    };
}
