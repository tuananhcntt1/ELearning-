using ELearningUI.AutomationTest.Drivers;
using ELearningUI.AutomationTest.Pages;
using ELearningUI.AutomationTests.Utils;
using OpenQA.Selenium;
namespace ELearningUI.AutomationTests.Fixtures;

public class BaseUserFixture : IDisposable
{
    public IWebDriver Driver { get; private set; }
    public string username { get; protected set; }
    public string password { get; protected set; }

    public BaseUserFixture()
    {
        Driver = WebDriverFactory.Create();
        username = "username_" + Guid.NewGuid().ToString("N");
        password = "Admin123!";
    }

    public void Dispose()
    {
        Driver.Quit();
    }
}
