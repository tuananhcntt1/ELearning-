using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Infrastructure.Identity;
using ELearningAPI.UnitTest.Helpers.MockData;
using Microsoft.IdentityModel.Tokens;

namespace ELearningAPI.UnitTest.Helpers.Service
{
    public static class TokenService
    {
        public static string CreateRefreshToken(ApplicationUser user, out DateTime expires)
        {
            var keyBytes = Encoding.UTF8.GetBytes(AuthenticationDataHelper.TestSettings["Jwt:Key"]!);
            var signingKey = new SymmetricSecurityKey(keyBytes);
            var creds = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var nowDays = DateTime.UtcNow;
            expires = nowDays.AddDays(7);

            var jwt = new JwtSecurityToken(
                issuer: AuthenticationDataHelper.TestSettings["Jwt:Issuer"],
                audience: AuthenticationDataHelper.TestSettings["Jwt:Audience"],
                claims: claims,
                notBefore: nowDays,
                expires: expires,
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(jwt);
        }
    }
}
