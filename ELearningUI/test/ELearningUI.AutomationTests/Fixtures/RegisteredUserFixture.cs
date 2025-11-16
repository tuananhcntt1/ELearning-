using ELearningUI.AutomationTest.Pages;
using ELearningUI.AutomationTests.Utils;

namespace ELearningUI.AutomationTests.Fixtures
{
    public class RegisteredUserFixture : BaseUserFixture
    {
        public RegisteredUserFixture() : base()
        {
            RegisterAccount();
        }

        public void RegisterAccount()
        {
            var registerPage = new RegisterPage(Driver);
            Driver.Navigate().GoToUrl(LocalHostUrlProvider.GetApplicationUrl() + "/Auth/Register");
            registerPage.Navigate();
            registerPage.FillForm(username, password, password, username + "@example.com");
            registerPage.SubmitForm();
        }
    }
}
