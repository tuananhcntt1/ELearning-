namespace WebApp.DTOs.User
{
    public record UpdateProfileDto(string FullName, DateTime? DateOfBirth, string Address);
}
