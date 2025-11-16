using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningUI.AutomationTests.Fixtures;
using ELearningUI.AutomationTests.Pages;
using ELearningUI.AutomationTests.Utils;
using OpenQA.Selenium;

namespace ELearningUI.AutomationTests.Tests.CourseTests
{
    [Collection("Visitor Tests")]
    public class CourseDetailsTests 
    {
        private readonly IWebDriver _driver;
        public CourseDetailsTests(BaseUserFixture fixture)
        {
            _driver = fixture.Driver;
        }

        [Fact]
        public void CourseDetailElement_ExistTitle()
        {
            //Arrange
            var slug = "flutter-mobile-app-development";
            var courseDetail = new CourseDetailsPage(_driver, slug);
            courseDetail.Navigate();

            //Wait for homepage animation to complete
            Thread.Sleep(2000);

            //Assert
            Assert.True(courseDetail.Title.Displayed, "Title is not displayed.");
        }

        [Fact]
        public void CourseDetailElement_ExistInstructorName()
        {
            //Arrange
            var slug = "flutter-mobile-app-development";
            var courseDetail = new CourseDetailsPage(_driver, slug);
            courseDetail.Navigate();

            //Wait for homepage animation to complete
            Thread.Sleep(2000);

            //Assert
            Assert.True(courseDetail.InstructorName.Displayed, "Instructor name is not displayed.");
        }

        [Fact]
        public void CourseDetailElement_ExistCourseDescription()
        {
            //Arrange
            var slug = "flutter-mobile-app-development";
            var courseDetail = new CourseDetailsPage(_driver, slug);
            courseDetail.Navigate();

            //Wait for homepage animation to complete
            Thread.Sleep(2000);

            //Assert
            Assert.True(courseDetail.CourseDescription.Displayed, "Course description is not displayed.");
        }

        [Fact]
        public void CourseDetailElement_ExistCourseCategory()
        {
            //Arrange
            var slug = "flutter-mobile-app-development";
            var courseDetail = new CourseDetailsPage(_driver, slug);
            courseDetail.Navigate();

            //Wait for homepage animation to complete
            Thread.Sleep(2000);

            //Assert
            Assert.True(courseDetail.CourseCategory.Displayed, "Course category is not displayed.");
        }

        [Fact]
        public void CourseDetailElement_ExistCourseTags()
        {
            //Arrange
            var slug = "flutter-mobile-app-development";
            var courseDetail = new CourseDetailsPage(_driver, slug);
            courseDetail.Navigate();

            //Wait for homepage animation to complete
            Thread.Sleep(2000);

            //Assert
            Assert.True(courseDetail.CourseTags.Displayed, "Course tags are not displayed.");
        }

        [Fact]
        public void CourseDetailElement_ExistCurriculumButtonExist()
        {
            //Arrange
            var slug = "flutter-mobile-app-development";
            var courseDetail = new CourseDetailsPage(_driver, slug);
            courseDetail.Navigate();

            //Wait for homepage animation to complete
            Thread.Sleep(2000);

            //Assert
            Assert.True(courseDetail.CurriculumButton.Displayed, "Curriculum button is not displayed.");
        }

        [Fact]
        public void CourseDetailElement_ExistQuiz()
        {
            //Arrange
            var slug = "flutter-mobile-app-development";
            var courseDetail = new CourseDetailsPage(_driver, slug);
            courseDetail.Navigate();

            //Wait for homepage animation to complete
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView({ behavior: 'auto', block: 'center' });", courseDetail.CurriculumButton);
            Thread.Sleep(2000);
            courseDetail.ClickCurriculum();

            //Assert
            Assert.True(courseDetail.Quiz.Displayed, "Quiz section is not displayed.");
        }

        [Fact]
        public void CourseDetailElement_CheckingDoubleChangingTab()
        {
            //Arrange
            var slug = "flutter-mobile-app-development";
            var courseDetail = new CourseDetailsPage(_driver, slug);
            courseDetail.Navigate();

            //Wait for homepage animation to complete
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView({ behavior: 'auto', block: 'center' });", courseDetail.CurriculumButton);
            Thread.Sleep(1000);
            courseDetail.ClickCurriculum();
            Thread.Sleep(1000);
            courseDetail.ClickOverview();
            Thread.Sleep(1000);

            //Assert
            Assert.True(courseDetail.CourseTags.Displayed, "Course tags are not displayed.");
        }
    }
}
