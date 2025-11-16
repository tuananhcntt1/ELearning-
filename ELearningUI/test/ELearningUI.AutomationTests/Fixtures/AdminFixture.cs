using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELearningUI.AutomationTests.Fixtures
{
    public class AdminFixture : LoggedInUserFixture
    {
        public AdminFixture() : base() 
        {
            username = "admin@elearning.com";
        }
    }
}
