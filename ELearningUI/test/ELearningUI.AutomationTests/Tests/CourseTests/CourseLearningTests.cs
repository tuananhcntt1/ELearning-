using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningUI.AutomationTest.Pages;
using ELearningUI.AutomationTests.Fixtures;
using ELearningUI.AutomationTests.Pages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Xunit.Extensions.Ordering;

namespace ELearningUI.AutomationTests.Tests.CourseTests
{
    [Collection("Registered User Tests")]
    public class CourseLearningTests
    {
        private readonly IWebDriver _driver;
        private readonly string username;
        private readonly string password;
        private const string  SLUG_EXITTEST = "full-stack-javascript-development";
        private const string  SLUG_LEARNINGTEST = "flutter-mobile-app-development";
        public CourseLearningTests(RegisteredUserFixture fixture)
        {
            _driver = fixture.Driver;
            username = fixture.username;
            password = fixture.password;
        }
        [Fact]
        public void CourseLearning_NavigateSelectAndCompletedCourse_ReturnCompleteSuccess()
        {
            Thread.Sleep(1000);
            login();
            enrollCourse(SLUG_LEARNINGTEST);
            //Learning page
            var learningPage = new LearningPage(_driver, SLUG_LEARNINGTEST);

            learningPage.Navigate();

            learningPage.OpenFirstLesson();

            //Action
            learningPage.OpenLessonDetail();
            learningPage.LessonComplete();

            Thread.Sleep(1000);
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(5));
            var toast = wait.Until(driver =>
                driver.FindElement(By.CssSelector(".toast.toast-success .toast-message")));

            //Assert the message content
            Assert.Contains("Complete Lesson successfully!", toast.Text);
            Assert.True(learningPage.IsHasVideoScreen());
        }

        [Fact]
        public void CourseLearning_NavigateAndExitCourse_ReturnRedirectToCoursePage()
        {
            login();
            enrollCourse(SLUG_EXITTEST);
            //Learning page
            var learningPage = new LearningPage(_driver, SLUG_EXITTEST);

            learningPage.Navigate();
            learningPage.ExitCourse();


            //Assert
            string expectedURL = "Courses/Details/full-stack-javascript-development";
            Assert.Contains(expectedURL, _driver.Url);
        }
        private void login()
        {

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
            loginPage.Login(username, password);
        }

        private void enrollCourse(string slug)
        {
            var detailsPage = new CourseDetailsPage(_driver, slug);
            detailsPage.Navigate();
            detailsPage.EnrollBtn.Click();
            Thread.Sleep(2000);
        }
    }
}
