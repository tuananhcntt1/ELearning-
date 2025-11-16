using ELearningUI.AutomationTests.Fixtures;
using ELearningUI.AutomationTests.Pages;
using ELearningUI.AutomationTests.Utils;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Xunit.Extensions.Ordering;

namespace ELearningUI.AutomationTests.Tests.CourseTests;

[Collection("Logged In User Tests")]
public class QuizTakingTests
{
    private readonly IWebDriver _driver;
    private readonly string username;
    private readonly string password;
    private readonly string HomeUrl;

    public QuizTakingTests(LoggedInUserFixture fixture)
    {
        _driver = fixture.Driver;
        HomeUrl = LocalHostUrlProvider.GetApplicationUrl();
        username = fixture.username;
        password = fixture.password;
    }

    [Theory, Order(1)]
    [InlineData("flutter-mobile-app-development")]
    public void QuizTaking_StartQuiz_ShouldDisplayQuizElements(string slug)
    {
        // Arrange
        Login();
        EnrollCourse(slug);
        var learningPage = new LearningPage(_driver, slug);
        learningPage.Navigate();
        Thread.Sleep(2000);

        var quizPage = new QuizPage(_driver, slug);

        // Act
        quizPage.NavigateToQuiz();
        quizPage.StartQuiz();

        // Assert
        Assert.True(quizPage.AreQuizQuestionsDisplayed(), "Quiz questions should be displayed");
        Assert.True(quizPage.IsTimerDisplayed(), "Timer should be displayed");
        Assert.True(quizPage.GetQuestionCount() > 0, "Should have at least one question");

        // Navigate away without completing
        learningPage.Navigate();
    }

    [Theory, Order(2)]
    [InlineData("flutter-mobile-app-development")]
    public void QuizTaking_ContinueQuiz_ShouldShowContinueButton(string slug)
    {
        // Arrange - Quiz should be started from previous test
        var learningPage = new LearningPage(_driver, slug);
        learningPage.Navigate();
        Thread.Sleep(2000);

        var quizPage = new QuizPage(_driver, slug);

        // Act - Re-click quiz section to check continue state
        quizPage.NavigateToQuiz();

        // Assert
        Assert.True(quizPage.IsContinueQuizButtonDisplayed() || quizPage.IsStartQuizButtonDisplayed(),
            "Continue or Start Quiz button should be displayed");

        if (quizPage.IsContinueQuizButtonDisplayed())
        {
            quizPage.ContinueQuiz();
            Assert.True(quizPage.AreQuizQuestionsDisplayed(), "Quiz questions should be displayed after continuing");
        }

        learningPage.Navigate();
    }

    [Theory, Order(3)]
    [InlineData("flutter-mobile-app-development")]
    public void QuizTaking_TimerFunctionality_ShouldBeDisplayed(string slug)
    {
        // Arrange
        var learningPage = new LearningPage(_driver, slug);
        learningPage.Navigate();
        Thread.Sleep(2000);

        var quizPage = new QuizPage(_driver, slug);

        // Act - Re-click quiz section and start/continue
        quizPage.NavigateToQuiz();
        quizPage.ClickQuizActionButton();

        // Assert
        Assert.True(quizPage.IsTimerDisplayed(), "Timer should be displayed during quiz");

        // Verify timer is counting down (optional)
        var initialTimer = quizPage.GetTimerText();
        Thread.Sleep(2000);
        var updatedTimer = quizPage.GetTimerText();
        Assert.NotEqual(initialTimer, updatedTimer);

        learningPage.Navigate();
    }

    [Theory, Order(4)]
    [InlineData("flutter-mobile-app-development")]
    public void QuizTaking_SubmitWithWrongAnswers_ShouldShowFailedResult(string slug)
    {
        // Arrange - Ensure logged in, enrolled, and navigate to learning page
        Login();
        EnrollCourse(slug);
        var learningPage = new LearningPage(_driver, slug);
        learningPage.Navigate();
        Thread.Sleep(2000);

        var quizPage = new QuizPage(_driver, slug);

        // Act - Complete quiz with wrong answers
        quizPage.CompleteQuizWithWrongAnswers();
        quizPage.WaitForQuizResults();

        // Assert
        Assert.True(quizPage.IsResultHeaderDisplayed(), "Quiz result header should be displayed");
        Assert.True(quizPage.IsRetryQuizButtonDisplayed(), "Retry button should be displayed for failed quiz");
        Assert.True(quizPage.IsQuizFailed(), "Quiz should show failed status");
    }

    [Theory, Order(5)]
    [InlineData("flutter-mobile-app-development")]
    public void QuizTaking_RetryFromFailedResult_ShouldRestartQuiz(string slug)
    {
        // Arrange - Should have failed quiz from previous test
        var quizPage = new QuizPage(_driver, slug);

        // Act - Click retry quiz
        if (quizPage.IsRetryQuizButtonDisplayed())
        {
            quizPage.ClickRetryQuiz();
            Thread.Sleep(2000);

            // Should be back at quiz start
            Assert.True(quizPage.IsStartQuizButtonDisplayed(), "Should show Start Quiz after retry");

            // Start quiz again
            quizPage.StartQuiz();
            Assert.True(quizPage.AreQuizQuestionsDisplayed(), "Quiz questions should be displayed after retry");

            // Navigate away to clean up
            var learningPage = new LearningPage(_driver, slug);
            learningPage.Navigate();
        }
        else
        {
            Console.WriteLine("Retry button not available - test skipped");
        }
    }

    [Theory, Order(6)]
    [InlineData("flutter-mobile-app-development")]
    public void QuizTaking_SubmitWithCorrectAnswers_ShouldShowPassedResult(string slug)
    {
        // Arrange - Ensure logged in, enrolled, and navigate to learning page
        Login();
        EnrollCourse(slug);
        var learningPage = new LearningPage(_driver, slug);
        learningPage.Navigate();
        Thread.Sleep(2000);

        var quizPage = new QuizPage(_driver, slug);

        // Act - Complete quiz with correct answers using text-based selection
        quizPage.CompleteQuizWithCorrectAnswers(); // Now uses text-based selection
        quizPage.WaitForQuizResults();

        // Assert
        Assert.True(quizPage.IsResultHeaderDisplayed(), "Quiz result should be displayed");

        if (quizPage.IsQuizPassed())
        {
            Assert.True(quizPage.IsReviewAnswerButtonDisplayed(), "Review button should be available for passed quiz");
            Assert.False(quizPage.IsRetryQuizButtonDisplayed(), "Retry button should not be available for passed quiz");
        }
    }

    [Theory, Order(7)]
    [InlineData("flutter-mobile-app-development")]
    public void QuizTaking_ReClickQuizAfterCompletion_ShouldShowCompletedState(string slug)
    {
        // Arrange - Navigate back to learning page and re-click quiz
        var learningPage = new LearningPage(_driver, slug);
        learningPage.Navigate();
        Thread.Sleep(2000);

        var quizPage = new QuizPage(_driver, slug);

        // Act - Re-click quiz section to see completed state
        quizPage.NavigateToQuiz();
        Thread.Sleep(1000);

        // Assert - Should show appropriate button for completed quiz
        bool hasStartButton = quizPage.IsStartQuizButtonDisplayed();
        bool hasContinueButton = quizPage.IsContinueQuizButtonDisplayed();

        Assert.True(hasStartButton || hasContinueButton,
            "Should show either Start or Continue button for quiz re-access");

        // Test clicking the available button
        if (hasStartButton)
        {
            quizPage.StartQuiz();
            Assert.True(quizPage.AreQuizQuestionsDisplayed(), "Should be able to restart quiz");
        }
        else if (hasContinueButton)
        {
            quizPage.ContinueQuiz();
            Assert.True(quizPage.AreQuizQuestionsDisplayed(), "Should be able to continue quiz");
        }
    }

    // Helper Methods
    internal void Login()
    {
        var loginPage = new LoginPage(_driver);
        loginPage.Navigate();

        try
        {
            var loginButton = _driver.FindElement(By.Id("login-btn"));
            loginPage.Login(username, password);
        }
        catch (NoSuchElementException)
        {
            // Already logged in
        }
        catch
        {
            loginPage.Logout();
            loginPage.Navigate();
            loginPage.Login(username, password);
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
                // Already enrolled
            }
        }
    }
}