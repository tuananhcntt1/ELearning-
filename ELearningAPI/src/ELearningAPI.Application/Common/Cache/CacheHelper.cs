using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using ELearningAPI.Domain.Enums;

namespace ELearningAPI.Application.Common.Cache
{
    public static class CacheHelper
    {
        // Generates a hashed cache key from a query object by serializing it to JSON
        // and applying SHA256. Useful for caching paginated/filter queries.
        public static string ToQueryCacheKey<T>(T queryDto)
            where T : class
        {
            var json = JsonSerializer.Serialize(queryDto, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            });
            var hashBytes = System.Security.Cryptography.SHA256.HashData(Encoding.UTF8.GetBytes(json));
            var hashKey = Convert.ToHexString(hashBytes)[..12];

            return hashKey;
        }

        // Appends role to a base cache key
        public static string WithRole(this string baseKey, UserRole role)
        {
            return $"{baseKey}:{role.ToString().ToLowerInvariant()}";
        }

        // Appends role and userId to the cache key
        public static string WithRoleAndUser(this string baseKey, UserRole role, Guid userId)
        {
            return $"{baseKey}:{role.ToString().ToLowerInvariant()}:{userId}";
        }

        // Appends only userId (no role)
        public static string WithUser(this string baseKey, Guid userId)
        {
            return $"{baseKey}:{userId}";
        }
    }
}
