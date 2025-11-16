using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELearningAPI.Application.Services.Interfaces
{
    public interface IRoleService
    {
        bool IsUserInRole(Guid userId, string roleName);
        IEnumerable<string> GetRoles(Guid userId);
        Task UpdateRolesAsync(Guid userId, IEnumerable<string> newRoles, CancellationToken cancellation);
    }

}
