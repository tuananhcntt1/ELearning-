using System.ComponentModel;

namespace WebApp.ViewModels.Auth
{
    public class LoginInputVm
    {
        public required string Username { get; set; }

        public required string Password { get; set; }
    }
}
