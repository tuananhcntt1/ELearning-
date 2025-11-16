namespace WebApp.DTOs.Auth
{
    public record ResetPasswordDto(string UserId, string Token, string NewPassword);
}
