using System.ComponentModel.DataAnnotations;

namespace WebApp.ViewModels.Auth
{
    public class ForgotPasswordInputVm
    {
        [EmailAddress]
        public required string Email { get; set; }
    };
}
