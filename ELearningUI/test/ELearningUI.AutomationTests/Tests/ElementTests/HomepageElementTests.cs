using ELearningUI.AutomationTest.Drivers;
using ELearningUI.AutomationTests.Pages;
using OpenQA.Selenium;

namespace ELearningUI.AutomationTests.Tests.ElementTests
{
    public class HomepageElementTests: IDisposable
    {
        private readonly IWebDriver _driver;

        private readonly string HomeURL;
        //Set up
        public HomepageElementTests()
        {
            _driver = WebDriverFactory.Create();
            HomeURL = Utils.LocalHostUrlProvider.GetApplicationUrl();
        }
        //Tear down 
        public void Dispose()
        {
            _driver.Quit();
        }

        [Fact]
        public void HomepageElement_ClickHomebutton_RedirectToHomepage()
        {
            //Arrange
            var homepage = new Homepage(_driver);
            homepage.Navigate();

            //Wait for homepage animation to complete
            Thread.Sleep(2000);
            //Action
            homepage.ClickHome();
            //Assert
            Assert.True(_driver.Url.Contains("Home") || _driver.Url.Contains(HomeURL), $"Wrong URL: Actual URL: {_driver.Url}. Expected URL: {HomeURL}");
        }
        [Fact]
        public void HomepageElement_ClickCoursesButton_RedirectToCoursesPage()
        {
            //Arrange
            var homepage = new Homepage(_driver);
            homepage.Navigate();

            //Wait for homepage animation to complete
            Thread.Sleep(2000);
            //Action
            homepage.ClickCourse();
            //Assert
            Assert.Contains("Courses", _driver.Url);
        }
        [Fact]
        public void HomepageElement_ClickCategoriesButton_RedirectToCategoriesPage()
        {
            //Arrange
            var homepage = new Homepage(_driver);
            homepage.Navigate();
            //Wait for homepage animation to complete
            Thread.Sleep(2000);
            //Action
            homepage.ClickCategory();
            //Assert
            Assert.Contains("Categories", _driver.Url);
        }
        [Fact]
        public void HomepageElement_ClickTagsButton_RedirectToTagsPage()
        {
            //Arrange
            var homepage = new Homepage(_driver);
            homepage.Navigate();
            //Wait for homepage animation to complete
            Thread.Sleep(2000);
            //Action
            homepage.ClickTag();
            //Assert
            Assert.Contains("Tags", _driver.Url);
        }
        [Fact]
        public void HomepageElement_ClickContactButton_RedirectToContactPage()
        {
            //Arrange
            var homepage = new Homepage(_driver);
            homepage.Navigate();
            //Wait for homepage animation to complete
            Thread.Sleep(2000);
            //Action
            homepage.ClickContact();
            //Assert
            Assert.Contains("Contacts", _driver.Url);
        }
        [Fact]
        public void HomepageElement_ClickOthersButton_RedirectToOthersPage()
        {
            //Arrange
            var homepage = new Homepage(_driver);
            homepage.Navigate();
            //Wait for homepage animation to complete
            Thread.Sleep(2000);
            //Action
            homepage.ClickOthers();
            //Assert
            Assert.Contains("Others", _driver.Url);
        }
        [Fact]
        public void HomepageElement_ClickLoginButton_RedirectToLoginPage()
        {
            //Arrange
            var homepage = new Homepage(_driver);
            homepage.Navigate();
            //Wait for homepage animation to complete
            Thread.Sleep(2000);
            //Action
            homepage.ClickLogin();
            //Assert
            Assert.Contains("Auth/Login", _driver.Url);
        }
    }
}
