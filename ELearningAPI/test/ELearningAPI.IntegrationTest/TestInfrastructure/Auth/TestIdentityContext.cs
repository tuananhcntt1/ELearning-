using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELearningAPI.IntegrationTest.TestInfrastructure.Auth
{
    public class TestIdentityContext
    {
        public static Guid UserId { get; set; } = Guid.Empty;
        public static string UserName { get; set; } = "testuser";
    }
}
