using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELearningAPI.Application.DTOs.User
{
    public record UserDto(
      Guid Id = default,
      string? UserName = null,
      string? Email = null,
      string? FullName = null,
      DateTime? DateOfBirth = null,
      string? Address = null,
      DateTime CreatedDate = default,
      Guid CreatedBy = default,
      DateTime? LastModified = null,
      Guid? LastModifiedBy = null,
      IList<string>? Roles = null
  );


}
