using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace ELearningUI.AutomationTests.Pages
{
    public class LearningPage
    {
        private readonly IWebDriver _driver;
        private readonly string _url;
        public LearningPage(IWebDriver driver, string slug)
        {
            _driver = driver;
            _url = Utils.LocalHostUrlProvider.GetApplicationUrl() + $"/Courses/Learn/{slug}";
        }
        //Elements
        private IWebElement FirstLessonNavigate => _driver.FindElement(By.XPath("/html/body/div/main/div[2]/div[2]/div[2]/div[2]/div/div[1]/ul/li[1]"));
        private IWebElement DetailPopup => _driver.FindElement(By.XPath("//*[@id=\"course-lesson-study--container\"]/div/label/label/i"));
        private IWebElement CompleteButton => _driver.FindElement(By.Id("course-lesson-button-complete"));
        private IWebElement ExitCourseButton => _driver.FindElement(By.XPath("/html/body/div/main/div[2]/div[1]/div[2]/div/a"));

        //Actions
        public void Navigate() => _driver.Navigate().GoToUrl(_url);
        public void OpenFirstLesson() {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(2));

            // Wait for loader to disappear
            wait.Until(driver => !driver.FindElement(By.CssSelector(".loader-wrapper")).Displayed);
            FirstLessonNavigate.Click();
        }
        public void OpenLessonDetail() {
            Thread.Sleep(1000);
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            var element = wait.Until(driver => driver.FindElement(By.XPath("//*[@id=\"course-lesson-study--container\"]/div/label/label/i")).Displayed);
            DetailPopup.Click();
        }
        public void LessonComplete(){
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            var element = wait.Until(driver => driver.FindElement(By.Id("course-lesson-button-complete")).Displayed);
            CompleteButton.Click();
        }        
        public void ExitCourse(){
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(2));

            // Wait for loader to disappear
            wait.Until(driver => !driver.FindElement(By.CssSelector(".loader-wrapper")).Displayed);
    
            var element = wait.Until(driver => driver.FindElement(By.XPath("/html/body/div/main/div[2]/div[1]/div[2]/div/a")));
            ExitCourseButton.Click();
        }
        public bool IsHasVideoScreen()
        {
            try
            {
                _driver.FindElement(By.XPath("//*[@id=\"youtube-player\"]"));
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}
