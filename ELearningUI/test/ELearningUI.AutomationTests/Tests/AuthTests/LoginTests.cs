using ELearningUI.AutomationTests.Fixtures;
using ELearningUI.AutomationTests.Pages;
using ELearningUI.AutomationTests.Utils;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace ELearningUI.AutomationTests.Tests.AuthTests;

[Collection("Registered User Tests")]
public class LoginTests : IAsyncLifetime
{
    private readonly IWebDriver _driver;
    private readonly string username;
    private readonly string password;
    private readonly string HomeUrl;
    public LoginTests(RegisteredUserFixture fixture)
    {
        HomeUrl = LocalHostUrlProvider.GetApplicationUrl();
        _driver = fixture.Driver;
        username = fixture.username;
        password = fixture.password;
    }

    [Fact]
    public void Login_WithValidCredentials_ReturnToHomepage()
    {
        //Arrange
        var loginPage = new LoginPage(_driver);
        
        //Action
        loginPage.Login(username, password);

        //Assert URL
        string expectedURL = HomeUrl;
        Assert.Contains(expectedURL, _driver.Url);
    }

    [Fact]
    public void Login_WithWrongPassword_ReturnErrorMessage()
    {
        //Arrange
        var loginPage = new LoginPage(_driver);

        //Action
        loginPage.Login(username, Guid.NewGuid().ToString());

        //Wait for the error toast to appear
        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(5));
        var toast = wait.Until(driver =>
            driver.FindElement(By.CssSelector(".toast.toast-error .toast-message")));

        //Assert the message content
        string errorMessage = $"Failed to log in. Invalid username or password.";
        Assert.Contains(errorMessage, toast.Text);

        //Assert URL
        string expectedURL = "Auth/Login";
        Assert.Contains(expectedURL, _driver.Url);
    }

    [Fact]
    public void Login_MissingPasswordField_ErrorRequiredPassword()
    {
        
        //Arrange
        var loginPage = new LoginPage(_driver);

        //Action
        loginPage.Login(username, null);

        //Assert error message
        var PasswordError = _driver.FindElement(By.Id("Password-error")); //*[@id="Password-error"]
        string expectedErrorMessage = "Password is required.";
        Assert.Contains(expectedErrorMessage, PasswordError.Text);

        //Assert URL
        string expectedURL = "Auth/Login";
        Assert.Contains(expectedURL, _driver.Url);
    }

    public Task InitializeAsync()
    {
        //In case the session is already logged in
        var loginPage = new LoginPage(_driver);

        try
        {
            var LoginButton = _driver.FindElement(By.Id("login-btn"));
        }
        catch
        {
            loginPage.Logout();
        }
        loginPage.Navigate();

        return Task.CompletedTask;
    }

    public Task DisposeAsync()
    {
        return Task.CompletedTask;
    }
}
