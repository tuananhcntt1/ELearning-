namespace WebApp.DTOs.Auth
{
    public record ConfirmEmailDto(Guid UserId, string Token);
}
