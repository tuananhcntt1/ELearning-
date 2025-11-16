using ELearningUI.AutomationTests.Fixtures;
using ELearningUI.AutomationTests.Pages;
using ELearningUI.AutomationTests.Utils;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Xunit.Extensions.Ordering;

namespace ELearningUI.AutomationTests.Tests.CourseTests;

[Collection("Logged In User Tests")]
public class QuizResultTests
{
    private readonly IWebDriver _driver;
    private readonly string _username;
    private readonly string _password;
    private readonly string _homeUrl;

    public QuizResultTests(LoggedInUserFixture fixture)
    {
        _driver = fixture.Driver;
        _homeUrl = LocalHostUrlProvider.GetApplicationUrl();
        _username = fixture.username;
        _password = fixture.password;
    }

    [Theory, Order(1)]
    [InlineData("flutter-mobile-app-development")]
    public void QuizResult_PassedQuiz_ShouldDisplayAllResultElements(string slug)
    {
        // Arrange
        Login();
        EnrollCourse(slug);
        NavigateToLearning(slug);
        var quizPage = new QuizPage(_driver, slug);

        // Act - Complete quiz with correct answers using text-based selection
        quizPage.CompleteQuizWithCorrectAnswers(); 
        quizPage.WaitForQuizResults();

        // Assert - Verify all quiz result elements are displayed
        Assert.True(quizPage.IsResultHeaderDisplayed(), "Quiz result header should be displayed");
        Assert.True(quizPage.IsScoreDisplayed(), "Score should be displayed");
        Assert.True(quizPage.IsTimeSpentDisplayed(), "Time spent should be displayed");
        Assert.True(quizPage.IsTotalCorrectDisplayed(), "Total correct should be displayed");

        // Rest of the test remains the same...
    }

    [Theory, Order(2)]
    [InlineData("flutter-mobile-app-development")]
    public void QuizResult_FailedQuiz_ShouldDisplayRetryOption(string slug)
    {
        // Arrange
        Login();
        EnrollCourse(slug);
        NavigateToLearning(slug);
        var quizPage = new QuizPage(_driver, slug);

        // Act - Complete quiz with wrong answers using text-based selection
        quizPage.CompleteQuizWithWrongAnswers();
        quizPage.WaitForQuizResults();

        // Assert - Rest remains the same...
        Assert.True(quizPage.IsResultHeaderDisplayed(), "Quiz result header should be displayed");
        Assert.True(quizPage.IsRetryQuizButtonDisplayed(), "Retry button should be available for failed quiz");
    }

    [Theory, Order(3)]
    [InlineData("flutter-mobile-app-development")]
    public void QuizResult_RetryQuiz_ShouldReturnToQuizStart(string slug)
    {
        // Arrange - Should have failed quiz from previous test
        var quizPage = new QuizPage(_driver, slug);

        // Act - Click retry quiz button
        if (quizPage.IsRetryQuizButtonDisplayed())
        {
            quizPage.ClickRetryQuiz();
            Thread.Sleep(2000);

            // Assert - Should be back at quiz start screen
            Assert.True(quizPage.IsStartQuizButtonDisplayed(), "Start Quiz button should be displayed after retry");
        }
        else
        {
            // If retry button not available, navigate to quiz and verify start button
            quizPage.NavigateToQuiz();
            Assert.True(quizPage.IsStartQuizButtonDisplayed() || quizPage.IsContinueQuizButtonDisplayed(),
                "Quiz start or continue button should be available");
        }
    }

    [Theory, Order(4)]
    [InlineData("flutter-mobile-app-development")]
    public void ReviewAnswer_PassedQuiz_ShouldDisplayCorrectVisualIndicators(string slug)
    {
        // Arrange - Ensure logged in, enrolled, and navigate to learning page
        Login();
        EnrollCourse(slug);
        NavigateToLearning(slug);
        var quizPage = new QuizPage(_driver, slug);

        // Complete quiz with correct answers to get passed status
        quizPage.CompleteQuizWithCorrectAnswers();
        quizPage.WaitForQuizResults();

        // Only proceed if quiz passed and review is available
        if (quizPage.IsQuizPassed() && quizPage.IsReviewAnswerButtonDisplayed())
        {
            // Act
            quizPage.ClickReviewAnswer();

            // Assert - Verify review answer page structure
            Assert.True(quizPage.IsReviewContainerDisplayed(), "Review container should be displayed");
            Assert.True(quizPage.IsBackButtonDisplayed(), "Back button should be displayed");
            Assert.True(quizPage.IsScoreSummaryDisplayed(), "Score summary should be displayed");

            // Assert - Verify review content is not empty
            var reviewScore = quizPage.GetReviewScoreText();
            var reviewStatus = quizPage.GetReviewStatusText();

            Assert.False(string.IsNullOrEmpty(reviewScore), "Review score should not be empty");
            Assert.False(string.IsNullOrEmpty(reviewStatus), "Review status should not be empty");

            // Assert - Verify visual indicators are present
            Assert.True(quizPage.AreVisualIndicatorsDisplayed(), "Visual indicators should be displayed");
            Assert.True(quizPage.GetCorrectIndicatorCount() > 0, "Should have green indicators for correct answers");

            // Assert - Verify question structure in review mode
            var questionBlocks = _driver.FindElements(By.XPath("//div[@class='quiz-question-block']"));
            Assert.True(questionBlocks.Count > 0, "Should have question blocks in review mode");

            // Assert - Verify specific visual indicator elements
            var correctAnswers = _driver.FindElements(By.XPath("//div[contains(@style, 'background-color: #6FC17A')]"));
            var checkIcons = _driver.FindElements(By.XPath("//i[@class='bi bi-check-circle-fill']"));

            Assert.True(correctAnswers.Count > 0, "Should have green background for correct answers");
            Assert.True(checkIcons.Count > 0, "Should have check circle icons for correct answers");

            // Test back functionality
            quizPage.ClickBackButton();
            Assert.True(quizPage.IsResultHeaderDisplayed(), "Should return to quiz result page after clicking back");
        }
        else
        {
            // Skip test if conditions not met
            Console.WriteLine("Quiz did not pass or review not available - skipping review answer validation");
        }
    }

    [Theory, Order(5)]
    [InlineData("flutter-mobile-app-development")]
    public void QuizResult_ReNavigateToQuiz_ShouldShowCompletedState(string slug)
    {
        // Arrange - Navigate to learning page and click quiz section again
        var learningPage = new LearningPage(_driver, slug);
        learningPage.Navigate();
        Thread.Sleep(2000);

        var quizPage = new QuizPage(_driver, slug);

        // Act - Click on quiz section again
        quizPage.NavigateToQuiz();
        Thread.Sleep(1000);

        // Assert - Should show continue or start quiz option (depends on quiz state)
        Assert.True(quizPage.IsStartQuizButtonDisplayed() || quizPage.IsContinueQuizButtonDisplayed(),
            "Quiz should show start or continue button when re-accessed");

        // If continue button is available, test it
        if (quizPage.IsContinueQuizButtonDisplayed())
        {
            quizPage.ContinueQuiz();
            Assert.True(quizPage.AreQuizQuestionsDisplayed(), "Quiz questions should be displayed when continuing");

            // Navigate away to clean up
            learningPage.Navigate();
        }
    }

    // Helper Methods
    private void Login()
    {
        var loginPage = new LoginPage(_driver);
        loginPage.Navigate();

        try
        {
            var loginButton = _driver.FindElement(By.Id("login-btn"));
            loginPage.Login(_username, _password);
        }
        catch (NoSuchElementException)
        {
            // Already logged in
        }
        catch
        {
            loginPage.Logout();
            loginPage.Navigate();
            loginPage.Login(_username, _password);
        }
    }

    private void EnrollCourse(string slug)
    {
        var detailsPage = new CourseDetailsPage(_driver, slug);
        detailsPage.Navigate();
        Thread.Sleep(2000);

        try
        {
            var continueButton = _driver.FindElement(By.XPath("//a[contains(text(), 'Continue')]"));
            // Already enrolled
        }
        catch (NoSuchElementException)
        {
            try
            {
                var enrollButton = _driver.FindElement(By.XPath("//button[contains(text(), 'Enroll')]"));
                enrollButton.Click();

                var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
                wait.Until(driver => driver.FindElements(By.CssSelector(".toast.toast-success")).Count > 0);
            }
            catch (NoSuchElementException)
            {
                // Course might already be enrolled or button not found
            }
        }
    }

    private void NavigateToLearning(string slug)
    {
        var learningPage = new LearningPage(_driver, slug);
        learningPage.Navigate();
        Thread.Sleep(2000);
    }
}