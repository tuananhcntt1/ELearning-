using ELearningUI.AutomationTests.Fixtures;
using ELearningUI.AutomationTests.Pages;
using ELearningUI.AutomationTests.Utils;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace ELearningUI.AutomationTests.Tests.CourseTests;

[Collection("Logged In User Tests")]
public class EnrollCourseTests 
{
    private readonly IWebDriver _driver;
    private readonly string username;
    private readonly string password;
    private readonly string HomeUrl;
    public EnrollCourseTests(LoggedInUserFixture fixture)
    {
        _driver = fixture.Driver;
        HomeUrl = LocalHostUrlProvider.GetApplicationUrl();
        username = fixture.username;
        password = fixture.password;
        //fixture.RegisterAccount();
    }

    [Theory]
    [InlineData("angular-enterprise-development")]
    [InlineData("flutter-mobile-app-development")]
    public void Enroll_NotLoggedIn_VerifyLoginToEnrollButton(string slug)
    {
        //Arrange
        var detailsPage = new CourseDetailsPage(_driver,slug);
        detailsPage.Navigate();
        Thread.Sleep(5000);
        //Assert Button text
        string expectedText = "Login To Enroll";
        string actuallText = detailsPage.DefaultEnrollBtn.Text;
        Assert.Contains(expectedText, actuallText);

        //Assert Button click action
        detailsPage.DefaultEnrollBtn.Click();
        Assert.Contains("/Auth/Login", _driver.Url);
    }

    [Theory]
    [InlineData("angular-enterprise-development")]
    [InlineData("flutter-mobile-app-development")]
    public void Enroll_LoggedIn_VerifyEnrollButton(string slug)
    {
        //Arrange
        Thread.Sleep(5000);
        Login();
        var detailsPage = new CourseDetailsPage(_driver,slug);
        detailsPage.Navigate();
        Thread.Sleep(5000);
        //Assert Button text
        string expectedText = "Enroll";
        string actuallText = detailsPage.EnrollBtn.Text;
        Assert.Contains(expectedText, actuallText);

        //Assert Button click action
        detailsPage.EnrollBtn.Click();
        //Wait for the success toast to appear
        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(5));
        var toast = wait.Until(driver =>
            driver.FindElement(By.CssSelector(".toast.toast-success .toast-message")));
        
        Assert.Contains("Enrolled successfully", toast.Text);

        Assert.Contains($"Courses/Details/{slug}", _driver.Url);
        string AfterEnrolledText = detailsPage.AfterEnrollBtn.Text;
        Assert.Contains("Continue",AfterEnrolledText);
    }

    [Theory]
    [InlineData("angular-enterprise-development")]
    [InlineData("flutter-mobile-app-development")]
    public void Enroll_LoggedInContinueCourse_VerifyContinueButton(string slug)
    {
        //Arrange
        Thread.Sleep(5000);
        Login();
        var detailsPage = new CourseDetailsPage(_driver, slug);
        detailsPage.Navigate();
        Thread.Sleep(2000);

        //Action Enroll Course
        detailsPage.EnrollBtn.Click();  
        //Assert Button click action
        string AfterEnrolledText = detailsPage.AfterEnrollBtn.Text;
        Assert.Contains("Continue", AfterEnrolledText);

        //Action continue the course
        detailsPage.Navigate();
        detailsPage.AfterEnrollBtn.Click();
        Assert.Contains($"Courses/Learn/{slug}", _driver.Url);
        _driver.Navigate().Back();
    }

    internal void Login()
    {
        //Arrange
        var loginPage = new LoginPage(_driver);
        loginPage.Navigate();
        //In case the session is already logged in
        try
        {
            var LoginButton = _driver.FindElement(By.Id("login-btn"));
        }
        catch
        {
            loginPage.Logout();
        }
        loginPage.Navigate();

        //Action
        loginPage.Login(username, password);
    }
}
