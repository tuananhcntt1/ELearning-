using System;
using Microsoft.AspNetCore.Identity;
namespace ELearningAPI.Application.DTOs.User
{
    public record CreateUserDto(string Username, string Email, string Password,string FullName, DateTime? DateOfBirth,string Address, List<string> Roles);    
}
