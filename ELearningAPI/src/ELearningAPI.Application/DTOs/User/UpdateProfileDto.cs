using System;

namespace ELearningAPI.Application.DTOs.User
{
    public record UpdateProfileDto(string? FullName, DateTime? DateOfBirth, string? Address);
}
