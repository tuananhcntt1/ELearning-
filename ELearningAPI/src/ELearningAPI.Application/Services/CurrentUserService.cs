using System.Security.Claims;
using ELearningAPI.Application.Services.Interfaces;
using Microsoft.AspNetCore.Http;

namespace ELearningAPI.Application.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public Guid? UserId
        {
            get
            {
                var userId = _httpContextAccessor.HttpContext?.User.FindFirstValue(
                    ClaimTypes.NameIdentifier
                );
                return userId != null ? Guid.Parse(userId) : null;
            }
        }
        public IEnumerable<string> Roles
        {
            get
            {
                return _httpContextAccessor
                        .HttpContext?.User.FindAll(ClaimTypes.Role)
                        .Select(c => c.Value) ?? Enumerable.Empty<string>();
            }
        }
    }
}
