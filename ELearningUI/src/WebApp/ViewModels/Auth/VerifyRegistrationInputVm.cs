namespace WebApp.ViewModels.Auth
{
    public class VerifyRegistrationInputVm
    {
        public required Guid UserId { get; set; }

        public required string Token { get; set; }
    };
}
