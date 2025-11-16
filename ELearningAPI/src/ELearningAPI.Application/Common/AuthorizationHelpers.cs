using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Application.Services.Interfaces;

namespace ELearningAPI.Application.Common
{
    public static class AuthorizationHelpers
    {
        public const string Admin = "Admin";

        public static bool HasAccess(this ICurrentUserService currentUser, Guid targetUserId)
        {
            if (currentUser.UserId is not Guid callerId)
                return false;

            // Admin hoặc chính chủ
            return currentUser.Roles.Contains(Admin)
                   || callerId == targetUserId;
        }
    }
}
