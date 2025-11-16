namespace WebApp.DTOs.Auth
{
    public record AuthResultDto(string? AccessToken, string? RefreshToken, int ExpiresInSeconds);
}
