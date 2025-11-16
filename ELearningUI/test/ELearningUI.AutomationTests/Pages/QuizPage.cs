using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace ELearningUI.AutomationTests.Pages
{
    public class QuizPage
    {
        private readonly IWebDriver _driver;
        private readonly string _slug;

        public QuizPage(IWebDriver driver, string slug)
        {
            _driver = driver;
            _slug = slug;
        }

        #region Quiz Navigation Elements
        private IWebElement QuizElement => _driver.FindElement(By.XPath("//li[contains(@class, 'course-learn--component') and contains(@onclick, 'HandleCourseLearnQuiz')]"));
        #endregion

        #region Quiz Start/Continue Elements
        private IWebElement StartQuizButton => _driver.FindElement(By.XPath("//button[contains(text(), 'Start Quiz')]"));
        private IWebElement ContinueQuizButton => _driver.FindElement(By.XPath("//button[contains(text(), 'Continue Quiz')]"));
        #endregion

        #region Quiz Taking Elements
        private IList<IWebElement> QuizQuestions => _driver.FindElements(By.ClassName("quiz-question-title"));
        private IWebElement TimerDisplay => _driver.FindElement(By.Id("timer-display"));
        private IWebElement SubmitQuizButton => _driver.FindElement(By.ClassName("quiz-submit-btn"));
        #endregion

        #region Quiz Result Elements - FIXED XPaths based on actual HTML
        private IWebElement ResultHeader => _driver.FindElement(By.XPath("//div[@class='quiz-header' and text()='Quiz Result']"));
        private IWebElement ScoreElement => _driver.FindElement(By.XPath("//div[@class='quiz-details']//div[contains(., 'Score:')]"));
        private IWebElement StatusElement => _driver.FindElement(By.XPath("//div[@class='quiz-details']//div[contains(., 'Status:')]"));
        private IWebElement TimeSpentElement => _driver.FindElement(By.XPath("//div[@class='quiz-details']//div[contains(., 'Time Spent:')]"));
        private IWebElement TotalCorrectElement => _driver.FindElement(By.XPath("//div[@class='quiz-details']//div[contains(., 'Total Correct:')]"));
        #endregion

        #region Review Answer Elements
        private IWebElement ReviewContainer => _driver.FindElement(By.XPath("//div[@class='quiz-container-wrapper']//div[@class='quiz-container']"));
        private IWebElement ScoreSummary => _driver.FindElement(By.XPath("//div[@class='quiz-score-summary text-end']"));
        private IWebElement ReviewScoreElement => _driver.FindElement(By.XPath("//div[@class='quiz-score-summary text-end']//div[contains(., 'Score:')]"));
        private IWebElement ReviewStatusElement => _driver.FindElement(By.XPath("//div[@class='quiz-score-summary text-end']//div[contains(., 'Status:')]"));
        #endregion

        #region Action Buttons - FIXED XPaths based on actual HTML
        private IWebElement ReviewAnswerButton => _driver.FindElement(By.XPath("//button[contains(text(), 'Review Answer')]"));
        private IWebElement RetryQuizButton => _driver.FindElement(By.XPath("//button[contains(text(), 'Retry Quiz')]"));
        private IWebElement BackButton => _driver.FindElement(By.XPath("//button[contains(@class, 'btn-back')]"));
        #endregion

        #region Navigation Actions
        public void NavigateToQuiz()
        {
            WaitForPageLoad();
            QuizElement.Click();
            Thread.Sleep(1000);
        }
        #endregion

        #region Quiz Flow Actions
        public void StartQuiz()
        {
            WaitForPageLoad();
            StartQuizButton.Click();
            WaitForQuizToLoad();
        }

        public void ContinueQuiz()
        {
            WaitForPageLoad();
            ContinueQuizButton.Click();
            WaitForQuizToLoad();
        }

        public void ClickQuizActionButton()
        {
            WaitForPageLoad();
            try
            {
                if (IsContinueQuizButtonDisplayed())
                    ContinueQuizButton.Click();
                else
                    StartQuizButton.Click();

                WaitForQuizToLoad();
            }
            catch (NoSuchElementException)
            {
                throw new NoSuchElementException("No quiz action button found");
            }
        }
        public void SubmitQuiz()
        {
            SubmitQuizButton.Click();
        }
        #endregion

        #region Quiz Result Actions
        public void ClickReviewAnswer()
        {
            ReviewAnswerButton.Click();
            Thread.Sleep(2000);
        }

        public void ClickRetryQuiz()
        {
            RetryQuizButton.Click();
            Thread.Sleep(2000);
        }

        public void ClickBackButton()
        {
            BackButton.Click();
            Thread.Sleep(2000);
        }
        #endregion

        #region Complete Quiz Workflows
        public void CompleteQuizWithPattern(int[] answerPattern)
        {
            NavigateToQuiz();
            ClickQuizActionButton();

            for (int i = 0; i < answerPattern.Length && i < GetQuestionCount(); i++)
            {
                AnswerQuestion(i, answerPattern[i]);
            }

            SubmitQuiz();
        }




        public void CompleteQuizWithNoAnswers()
        {
            NavigateToQuiz();
            ClickQuizActionButton();
            SubmitQuiz();
        }
        #endregion

        #region Verification Methods - Quiz Taking
        public bool IsStartQuizButtonDisplayed() => IsElementDisplayed(() => StartQuizButton);
        public bool IsContinueQuizButtonDisplayed() => IsElementDisplayed(() => ContinueQuizButton);
        public bool IsTimerDisplayed() => IsElementDisplayed(() => TimerDisplay);
        public bool AreQuizQuestionsDisplayed() => QuizQuestions.Count > 0;
        public int GetQuestionCount() => QuizQuestions.Count;
        public string GetTimerText() => TimerDisplay.Text;
        #endregion

        #region Verification Methods - Quiz Result
        public bool IsResultHeaderDisplayed() => IsElementDisplayed(() => ResultHeader);
        public bool IsScoreDisplayed() => IsElementDisplayed(() => ScoreElement);
        public bool IsReviewAnswerButtonDisplayed() => IsElementDisplayed(() => ReviewAnswerButton);
        public bool IsRetryQuizButtonDisplayed() => IsElementDisplayed(() => RetryQuizButton);

        // FIXED: Better text extraction with fallback
        public string GetScoreText()
        {
            try
            {
                return ScoreElement.Text;
            }
            catch (NoSuchElementException)
            {
                // Fallback to more specific selector
                var scoreElements = _driver.FindElements(By.XPath("//div[@class='quiz-details']//div[contains(text(), 'Score:') or contains(., 'Score:')]"));
                return scoreElements.FirstOrDefault()?.Text ?? "";
            }
        }

        public string GetStatusText()
        {
            try
            {
                return StatusElement.Text;
            }
            catch (NoSuchElementException)
            {
                // Fallback to more specific selectors
                var statusElements = _driver.FindElements(By.XPath("//div[@class='quiz-details']//div[contains(text(), 'Status:') or contains(., 'Status:')]"));
                if (statusElements.Count > 0)
                    return statusElements.First().Text;

                // Alternative: check span elements for status
                var spanElements = _driver.FindElements(By.XPath("//div[@class='quiz-details']//span[contains(text(), 'Passed') or contains(text(), 'Failed')]"));
                return spanElements.FirstOrDefault()?.Text ?? "";
            }
        }

        public string GetTimeSpentText()
        {
            try
            {
                return TimeSpentElement.Text;
            }
            catch (NoSuchElementException)
            {
                var timeElements = _driver.FindElements(By.XPath("//div[@class='quiz-details']//div[contains(text(), 'Time Spent:') or contains(., 'Time Spent:')]"));
                return timeElements.FirstOrDefault()?.Text ?? "";
            }
        }

        public string GetTotalCorrectText()
        {
            try
            {
                return TotalCorrectElement.Text;
            }
            catch (NoSuchElementException)
            {
                var correctElements = _driver.FindElements(By.XPath("//div[@class='quiz-details']//div[contains(text(), 'Total Correct:') or contains(., 'Total Correct:')]"));
                return correctElements.FirstOrDefault()?.Text ?? "";
            }
        }

        public bool IsTimeSpentDisplayed() => IsElementDisplayed(() => TimeSpentElement);
        public bool IsTotalCorrectDisplayed() => IsElementDisplayed(() => TotalCorrectElement);

        public bool IsQuizPassed()
        {
            var statusText = GetStatusText();
            return statusText.Contains("Passed");
        }

        public bool IsQuizFailed()
        {
            var statusText = GetStatusText();
            return statusText.Contains("Failed");
        }
        #endregion

        #region Verification Methods - Review Answer
        public bool IsReviewContainerDisplayed() => IsElementDisplayed(() => ReviewContainer);
        public bool IsBackButtonDisplayed() => IsElementDisplayed(() => BackButton);
        public bool IsScoreSummaryDisplayed() => IsElementDisplayed(() => ScoreSummary);

        public string GetReviewScoreText() => ReviewScoreElement.Text;
        public string GetReviewStatusText() => ReviewStatusElement.Text;

        public bool AreVisualIndicatorsDisplayed()
        {
            var correctOptions = _driver.FindElements(By.XPath("//div[contains(@style, 'background-color: #6FC17A')]"));
            var incorrectOptions = _driver.FindElements(By.XPath("//div[contains(@style, 'background-color: #FF3131')]"));
            return correctOptions.Count > 0 || incorrectOptions.Count > 0;
        }

        public int GetCorrectIndicatorCount()
        {
            return _driver.FindElements(By.XPath("//div[contains(@style, 'background-color: #6FC17A')]")).Count;
        }

        public int GetIncorrectIndicatorCount()
        {
            return _driver.FindElements(By.XPath("//div[contains(@style, 'background-color: #FF3131')]")).Count;
        }
        #endregion

        #region Helper Methods
        private bool IsElementDisplayed(Func<IWebElement> elementGetter)
        {
            try
            {
                return elementGetter().Displayed;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }

        private void WaitForPageLoad()
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            try
            {
                wait.Until(driver => !driver.FindElement(By.CssSelector(".loader-wrapper")).Displayed);
            }
            catch (NoSuchElementException) { }
            Thread.Sleep(500);
        }

        private void WaitForQuizToLoad()
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            wait.Until(driver => driver.FindElements(By.ClassName("quiz-question-title")).Count > 0);
        }

        public void WaitForQuizResults()
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
            wait.Until(driver => driver.FindElements(By.XPath("//div[@class='quiz-header' and text()='Quiz Result']")).Count > 0);
        }

        public void CompleteQuizWithCorrectAnswers()
        {
            NavigateToQuiz();
            ClickQuizActionButton();

            // Define question-answer mappings for Flutter quiz
            var questionAnswerMap = new Dictionary<string, string>
    {
        { "What programming language is used to develop Flutter apps?", "Dart" },
        { "Which command creates a new Flutter project?", "flutter create project_name" },
        { "What is a Widget in Flutter?", "A basic building block of the Flutter UI." },
        { "Which platforms can Flutter apps run on?", "iOS, Android, Web, Desktop (Windows, macOS, Linux)" }
    };

            AnswerQuestionsByMatching(questionAnswerMap);
            SubmitQuiz();
        }

        public void CompleteQuizWithWrongAnswers()
        {
            NavigateToQuiz();
            ClickQuizActionButton();

            // Define question-answer mappings with wrong answers for Flutter quiz
            var questionAnswerMap = new Dictionary<string, string>
    {
        { "What programming language is used to develop Flutter apps?", "Java" },
        { "Which command creates a new Flutter project?", "flutter new project_name" },
        { "What is a Widget in Flutter?", "A command used to generate files." },
        { "Which platforms can Flutter apps run on?", "Only Android and iOS" }
    };

            AnswerQuestionsByMatching(questionAnswerMap);
            SubmitQuiz();
        }

        private void AnswerQuestionsByMatching(Dictionary<string, string> questionAnswerMap)
        {
            // Get all question elements
            var questionElements = _driver.FindElements(By.ClassName("quiz-question-title"));

            for (int qIndex = 0; qIndex < questionElements.Count; qIndex++)
            {
                var questionText = questionElements[qIndex].Text.Trim();

                var cleanQuestionText = System.Text.RegularExpressions.Regex.Replace(questionText, @"^\d+\.\s*", "");

                // Find matching answer for this question
                var matchingAnswer = questionAnswerMap.FirstOrDefault(qa =>
                    cleanQuestionText.Contains(qa.Key) || qa.Key.Contains(cleanQuestionText));

                if (!matchingAnswer.Equals(default(KeyValuePair<string, string>)))
                {
                    try
                    {
                        AnswerQuestionByText(qIndex, matchingAnswer.Value);
                        Console.WriteLine($"Question {qIndex + 1}: '{cleanQuestionText}' -> Answered: '{matchingAnswer.Value}'");
                    }
                    catch (NoSuchElementException ex)
                    {
                        Console.WriteLine($"Failed to answer question {qIndex + 1}: {ex.Message}");
                        // Try partial matching as fallback
                        TryPartialAnswerMatching(qIndex, matchingAnswer.Value);
                    }
                }
                else
                {
                    Console.WriteLine($"No answer mapping found for question: '{cleanQuestionText}'");
                    // Log available answers for debugging
                    var labels = _driver.FindElements(By.XPath($"//label[starts-with(@for, 'q{qIndex}_a')]"));
                    var availableAnswers = labels.Select(l => l.Text.Trim()).ToArray();
                    Console.WriteLine($"Available answers: [{string.Join(", ", availableAnswers)}]");
                }
            }
        }

        private void TryPartialAnswerMatching(int questionIndex, string targetAnswer)
        {
            var labels = _driver.FindElements(By.XPath($"//label[starts-with(@for, 'q{questionIndex}_a')]"));

            // Try to find answer that contains key parts of the target
            foreach (var label in labels)
            {
                var answerText = label.Text.Trim();

                // For "Dart", just check if it contains "Dart"
                if (targetAnswer.Contains("Dart") && answerText.Contains("Dart"))
                {
                    ClickAnswerLabel(label);
                    Console.WriteLine($"Partial match found: '{answerText}' for target '{targetAnswer}'");
                    return;
                }

                // For "flutter create", check if it contains both words
                if (targetAnswer.Contains("flutter create") && answerText.Contains("flutter create"))
                {
                    ClickAnswerLabel(label);
                    Console.WriteLine($"Partial match found: '{answerText}' for target '{targetAnswer}'");
                    return;
                }

                // For "building block", check key words
                if (targetAnswer.Contains("building block") && answerText.Contains("building block"))
                {
                    ClickAnswerLabel(label);
                    Console.WriteLine($"Partial match found: '{answerText}' for target '{targetAnswer}'");
                    return;
                }

                // For platforms, check if contains multiple platform names
                if (targetAnswer.Contains("iOS") && targetAnswer.Contains("Android") &&
                    answerText.Contains("iOS") && answerText.Contains("Android"))
                {
                    ClickAnswerLabel(label);
                    Console.WriteLine($"Partial match found: '{answerText}' for target '{targetAnswer}'");
                    return;
                }
            }

            Console.WriteLine($"No partial match found for: '{targetAnswer}'");
        }

        private void ClickAnswerLabel(IWebElement label)
        {
            string labelFor = label.GetAttribute("for");
            var radioButton = _driver.FindElement(By.Id(labelFor));
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", radioButton);
            Thread.Sleep(300);
        }

        public void AnswerQuestionByText(int questionIndex, string answerText)
        {
            // Find all labels for this question using the correct pattern
            var labels = _driver.FindElements(By.XPath($"//label[starts-with(@for, 'q{questionIndex}_a')]"));

            // First try exact match
            for (int i = 0; i < labels.Count; i++)
            {
                if (labels[i].Text.Trim().Equals(answerText.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    ClickAnswerLabel(labels[i]);
                    return;
                }
            }

            // Then try contains match
            for (int i = 0; i < labels.Count; i++)
            {
                var labelText = labels[i].Text.Trim();
                if (labelText.Contains(answerText.Trim(), StringComparison.OrdinalIgnoreCase) ||
                    answerText.Trim().Contains(labelText, StringComparison.OrdinalIgnoreCase))
                {
                    ClickAnswerLabel(labels[i]);
                    Console.WriteLine($"Used partial match: '{labelText}' for target '{answerText}'");
                    return;
                }
            }

            // Debug: Print available answer texts if not found
            var availableAnswers = labels.Select(l => l.Text.Trim()).ToArray();
            throw new NoSuchElementException($"Answer text '{answerText}' not found for question {questionIndex}. Available answers: [{string.Join(", ", availableAnswers)}]");
        }


        public void CompleteQuizWithAnswerTexts(string[] answerTexts)
        {
            NavigateToQuiz();
            ClickQuizActionButton();

            for (int i = 0; i < answerTexts.Length && i < GetQuestionCount(); i++)
            {
                AnswerQuestionByText(i, answerTexts[i]);
            }

            SubmitQuiz();
        }
        public void AnswerQuestion(int questionIndex, int answerIndex)
        {
            var radioButtons = _driver.FindElements(By.CssSelector($"input[name='Answers[{questionIndex}].SelectedAnswerId']"));

            if (radioButtons.Count > answerIndex)
            {
                ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", radioButtons[answerIndex]);
                Thread.Sleep(300);
            }
            else
            {
                throw new NoSuchElementException($"Answer index {answerIndex} not found for question {questionIndex}");
            }
        }
        #endregion
    }
}