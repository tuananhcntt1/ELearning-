using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningUI.AutomationTest.Pages;
using ELearningUI.AutomationTests.Pages;
using ELearningUI.AutomationTests.Utils;

namespace ELearningUI.AutomationTests.Fixtures
{
    public class LoggedInUserFixture : RegisteredUserFixture
    {
        public LoggedInUserFixture() : base() 
        {
            SignInAccount();
        }
        private void SignInAccount()
        {
            var loginPage = new LoginPage(Driver);
            Driver.Navigate().GoToUrl(LocalHostUrlProvider.GetApplicationUrl() + "/Auth/Login");
            loginPage.Navigate();
            loginPage.Login(username, password);
        }
    }
}
