using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;

namespace ELearningUI.AutomationTests.Pages
{
    public class CourseDetailsPage
    {
        private readonly IWebDriver _driver;
        private readonly string _url;
        public CourseDetailsPage(IWebDriver driver, string slug)
        {
            _driver = driver;
            _url = AutomationTests.Utils.LocalHostUrlProvider.GetApplicationUrl() + $"/Courses/Details/{slug}";
        }

        //Elements
        public IWebElement Title => _driver.FindElement(By.XPath("/html/body/div[3]/main/section/div/div/div[1]/div[1]/h3"));
        public IWebElement InstructorName => _driver.FindElement(By.XPath("/html/body/div[3]/main/section/div/div/div[1]/div[1]/div/div/div/span"));
        public IWebElement CourseDescription => _driver.FindElement(By.XPath("/html/body/div[3]/main/section/div/div/div[1]/div[2]/div/div[1]"));
        public IWebElement CourseCategory => _driver.FindElement(By.XPath("/html/body/div[3]/main/section/div/div/div[2]/div/ul/li[3]"));
        public IWebElement CourseTags => _driver.FindElement(By.XPath("/html/body/div[3]/main/section/div/div/div[2]/div/ul/li[4]/div"));
        public IWebElement CurriculumButton => _driver.FindElement(By.XPath("/html/body/div[3]/main/section/div/div/div[1]/div[2]/ul/li[2]/a"));
        public IWebElement OverviewButton => _driver.FindElement(By.XPath("/html/body/div[3]/main/section/div/div/div[1]/div[2]/ul/li[1]/a"));
        public IWebElement Quiz => _driver.FindElement(By.XPath("/html/body/div[3]/main/section/div/div/div[1]/div[2]/div/div[2]/div/div[1]/ul/li[3]"));
        public IWebElement EnrollBtn => _driver.FindElement(By.Id("enrollBtn"));
        public IWebElement DefaultEnrollBtn => _driver.FindElement(By.Id("default-enrollBtn"));
        public IWebElement AfterEnrollBtn => _driver.FindElement(By.Id("after-enrolledBtn"));
        //Page actions
        public void Navigate() => _driver.Navigate().GoToUrl(_url);

        public void ClickCurriculum() => CurriculumButton.Click();

        public void ClickOverview() => OverviewButton.Click();
    }
}
