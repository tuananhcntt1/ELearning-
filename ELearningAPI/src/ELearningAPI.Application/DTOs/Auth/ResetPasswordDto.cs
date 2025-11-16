using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELearningAPI.Application.DTOs.Auth
{
    
    public record ResetPasswordDto (string UserId, string Token,string NewPassword);
}
