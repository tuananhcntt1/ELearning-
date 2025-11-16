using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Infrastructure.Identity;
using Microsoft.IdentityModel.Tokens;

namespace ELearningAPI.UnitTest.Helpers.MockData
{
    public static class AuthenticationDataHelper
    {
        public static string REFRESH_TOKEN = "TestRefreshToken";
        public static string TOKEN = "TestToken";
        public static string LOGIN_PROVIDER = "MyApp";
        public static string TOKEN_NAME = "RefreshToken";
        public static string USER_ID = "fas001030-0220-5124-cd12-210dh0j0h543";

        public static ApplicationUser APPLICATION_USER = new ApplicationUser { UserName = "TestApplicationUser" };

        public static Dictionary<string, string> TestSettings { get; } = new Dictionary<string, string>
        {
            { "Jwt:Key", "YourSuperSecretKey123!@fdsafasdfsdaf#$%^&*()" },
            { "Jwt:Audience", "https://localhost:5285" },
            { "Jwt:Issuer", "https://localhost:5285" }
        };
    }
}
