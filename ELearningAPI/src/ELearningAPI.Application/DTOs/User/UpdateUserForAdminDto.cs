using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELearningAPI.Application.DTOs.User
{
    public record UpdateUserForAdminDto(string? FullName, DateTime? DateOfBirth, string? Address, IList<string>? Roles);
   
}
