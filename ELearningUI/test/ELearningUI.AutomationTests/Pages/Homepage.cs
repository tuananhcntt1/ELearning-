using OpenQA.Selenium;

namespace ELearningUI.AutomationTests.Pages
{
    public class Homepage
    {
        private readonly IWebDriver _driver;
        private readonly string _url;
        public Homepage(IWebDriver driver)
        {
            _driver = driver;
            _url = Utils.LocalHostUrlProvider.GetApplicationUrl();
        }

        //Elements
        private IWebElement HomeButton => _driver.FindElement(By.XPath("/html/body/div[2]/div[2]/div/nav/div/ul/li[1]/a"));
        private IWebElement CourseButton => _driver.FindElement(By.XPath("/html/body/div[2]/div[2]/div/nav/div/ul/li[2]/a"));
        private IWebElement CategoryButton => _driver.FindElement(By.XPath("/html/body/div[2]/div[2]/div/nav/div/ul/li[3]/a"));
        private IWebElement TagButton => _driver.FindElement(By.XPath("/html/body/div[2]/div[2]/div/nav/div/ul/li[4]/a"));
        private IWebElement ContactButton => _driver.FindElement(By.XPath("/html/body/div[2]/div[2]/div/nav/div/ul/li[5]/a"));
        private IWebElement OthersButton => _driver.FindElement(By.XPath("/html/body/div[2]/div[2]/div/nav/div/ul/li[6]/a"));
        private IWebElement LoginButton => _driver.FindElement(By.Id("login-btn"));

        //Page actions
        public void Navigate() => _driver.Navigate().GoToUrl(_url);

        public void ClickHome() => HomeButton.Click();
        public void ClickCourse() => CourseButton.Click();
        public void ClickCategory() => CategoryButton.Click();
        public void ClickTag() => TagButton.Click();
        public void ClickContact() => ContactButton.Click();
        public void ClickOthers() => OthersButton.Click();
        public void ClickLogin() => LoginButton.Click();
    }
}
