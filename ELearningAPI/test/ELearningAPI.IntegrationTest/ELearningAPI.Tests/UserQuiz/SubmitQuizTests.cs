using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using ELearningAPI.Application.DTOs.UserQuiz;
using ELearningAPI.Application.Response;
using ELearningAPI.IntegrationTest.Fixtures;
using ELearningAPI.IntegrationTest.TestInfrastructure.Auth;
using FluentAssertions;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.UserQuiz
{
    [Collection("Seeded DB Collection")]
    public class SubmitQuizTests : IAsyncLifetime
    {
        private readonly TestDatabaseFixture _fixture;
        private readonly HttpClient _client;

        // Using actual GUIDs from DataSeed.sql
        private readonly Guid _reactQuizId = new("60ef150b-7052-47dc-b028-922f0ea1a79e"); // React Fundamentals Quiz
        private readonly Guid _pythonQuizId = new("23621125-045f-43f9-b991-a6cb7d6c4213"); // Python Basics Assessment
        private readonly Guid _flutterQuizId = new("a1ca5004-717b-48eb-9e09-6065c7c66262"); // Flutter Setup and First App Quiz
        private readonly Guid _adminId = new("8ab61f63-2938-4055-bad1-3fd925d9f866"); // Admin user from seed data

        // Course IDs from DataSeed.sql
        private readonly Guid _reactCourseId = new("f30ac0c2-1513-4803-b99a-7d56dd810a8e"); // Complete React Developer Course
        private readonly Guid _pythonCourseId = new("45b55cd1-cd86-4b38-9eb4-d82276c347af"); // Python for Data Science Masterclass
        private readonly Guid _flutterCourseId = new("b33a8260-073c-46a6-b907-c2dc327a91a5"); // Flutter Mobile App Development

        // Quiz question IDs from DataSeed.sql (React Quiz)
        private readonly Guid _reactQ1Id = new("2f8d7fae-1aa3-4f86-9db9-ff7f7f273130"); // "What is JSX in React?"
        private readonly Guid _reactQ2Id = new("03aea975-2e43-4eef-a6d6-f750db12d43a"); // "Which method is used to render a React component?"
        private readonly Guid _reactQ3Id = new("2faae5ec-9d25-4d16-b0fa-b2d5ebf43a64"); // "What are props in React?"
        private readonly Guid _reactQ4Id = new("7112d7b3-1d0f-4c0f-a896-ad7d9aa488a6"); // "How do you create a functional component in React?"
        private readonly Guid _reactQ5Id = new("a255ad14-f995-428a-b132-ed7fc3e212e1"); // "What is the virtual DOM?"

        // Quiz answer IDs from DataSeed.sql (React Quiz - Correct Answers)
        private readonly Guid _reactQ1CorrectAnswer = new("44bdc8dd-0043-4240-ae0c-4cb6f6ff3dfb"); // JSX correct answer
        private readonly Guid _reactQ2CorrectAnswer = new("1bb40e16-3c43-4f60-8208-fda33fdb2861"); // ReactDOM.render() correct answer
        private readonly Guid _reactQ3CorrectAnswer = new("e29c88fd-f151-4245-8458-b03c28a77ded"); // Props correct answer
        private readonly Guid _reactQ4CorrectAnswer = new("db98b9ac-1c53-4dc1-a86e-5e300a4862b3"); // Functional component correct answer
        private readonly Guid _reactQ5CorrectAnswer = new("9b24a589-3bda-4749-b410-5cc1bb7b9de5"); // Virtual DOM correct answer

        // Quiz answer IDs from DataSeed.sql (React Quiz - Wrong Answers)
        private readonly Guid _reactQ1WrongAnswer = new("644e806f-ec92-4996-8141-793519d1ce16"); // JSX wrong answer
        private readonly Guid _reactQ2WrongAnswer = new("cc504f04-1991-45ff-9438-77d5ef3e760f"); // Render wrong answer
        private readonly Guid _reactQ3WrongAnswer = new("fb89967b-43f3-4de8-b467-6d6469256d08"); // Props wrong answer
        private readonly Guid _reactQ4WrongAnswer = new("dbc614f1-5073-4a73-bd6e-34d70e52d2a3"); // Functional component wrong answer
        private readonly Guid _reactQ5WrongAnswer = new("9ad17cf3-9046-4480-9cb1-b6fa57955017"); // Virtual DOM wrong answer

        private string _adminAccessToken;

        public SubmitQuizTests(TestDatabaseFixture fixture)
        {
            _fixture = fixture;
            _client = _fixture.Client;
        }

        public async Task InitializeAsync()
        {
            await _fixture.ResetDatabaseAsync();

            // Authenticate as admin user (admin@test.com with password Admin123!)
            var (adminAuthResult, _) = await _fixture.GetAuthResponseAndUserIdAsync();
            _adminAccessToken = adminAuthResult.AccessToken;

            // Set up authentication header
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _adminAccessToken);
            TestIdentityContext.UserId = _adminId;

            // Enroll admin in all courses using the API endpoint
            await EnrollUserInCoursesAsync();
        }

        public Task DisposeAsync() => Task.CompletedTask;

        private async Task EnrollUserInCoursesAsync()
        {
            // Enroll in React course
            var reactEnrollResponse = await _client.PostAsync($"/api/Course/{_reactCourseId}/enroll", null);
            reactEnrollResponse.EnsureSuccessStatusCode();

            // Enroll in Python course
            var pythonEnrollResponse = await _client.PostAsync($"/api/Course/{_pythonCourseId}/enroll", null);
            pythonEnrollResponse.EnsureSuccessStatusCode();

            // Enroll in Flutter course
            var flutterEnrollResponse = await _client.PostAsync($"/api/Course/{_flutterCourseId}/enroll", null);
            flutterEnrollResponse.EnsureSuccessStatusCode();
        }

        private async Task<Guid> StartQuizAsync(Guid quizId)
        {
            var createDto = new CreateUserQuizDto { QuizId = quizId };
            var response = await _client.PostAsJsonAsync("/api/UserQuiz/start", createDto);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<UserQuizStartDto>>();
            return result!.Data!.UserQuizId;
        }

        [Fact]
        public async Task SubmitQuiz_AllCorrectAnswers_ReturnsSuccessWithPerfectScore()
        {
            // Arrange
            var userQuizId = await StartQuizAsync(_reactQuizId);

            var submissionDto = new UserQuizSubmissionDto
            {
                UserQuizId = userQuizId,
                TimeSpentInSeconds = 600,
                Answers = new List<QuizAnswerSubmissionDto>
                {
                    new() { QuestionId = _reactQ1Id, SelectedAnswerId = _reactQ1CorrectAnswer },
                    new() { QuestionId = _reactQ2Id, SelectedAnswerId = _reactQ2CorrectAnswer },
                    new() { QuestionId = _reactQ3Id, SelectedAnswerId = _reactQ3CorrectAnswer },
                    new() { QuestionId = _reactQ4Id, SelectedAnswerId = _reactQ4CorrectAnswer },
                    new() { QuestionId = _reactQ5Id, SelectedAnswerId = _reactQ5CorrectAnswer }
                }
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/UserQuiz/submit", submissionDto);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<UserQuizResultWithProgressDto>>();
            result.Should().NotBeNull();
            result!.IsSuccess.Should().BeTrue();
            result.Message.Should().Be("Quiz submitted successfully");
            result.Data.Should().NotBeNull();

            var quizResult = result.Data!;
            quizResult.UserQuizId.Should().Be(userQuizId);
            quizResult.QuizId.Should().Be(_reactQuizId);
            quizResult.Score.Should().Be(12); // Total points: 2+2+2+3+3
            quizResult.CorrectAnswers.Should().Be(5);
            quizResult.TotalQuestions.Should().Be(5);
            quizResult.TimeSpentInSeconds.Should().Be(600);
            quizResult.QuizQuestionResults.Should().HaveCount(5);
            quizResult.QuizQuestionResults.Should().AllSatisfy(q => q.IsCorrect.Should().BeTrue());
        }

        [Fact]
        public async Task SubmitQuiz_PartialCorrectAnswers_ReturnsSuccessWithPartialScore()
        {
            // Arrange
            var userQuizId = await StartQuizAsync(_reactQuizId);

            var submissionDto = new UserQuizSubmissionDto
            {
                UserQuizId = userQuizId,
                TimeSpentInSeconds = 450,
                Answers = new List<QuizAnswerSubmissionDto>
                {
                    new() { QuestionId = _reactQ1Id, SelectedAnswerId = _reactQ1CorrectAnswer }, // Correct (2 points)
                    new() { QuestionId = _reactQ2Id, SelectedAnswerId = _reactQ2CorrectAnswer }, // Correct (2 points)
                    new() { QuestionId = _reactQ3Id, SelectedAnswerId = _reactQ3WrongAnswer },   // Wrong (0 points)
                    new() { QuestionId = _reactQ4Id, SelectedAnswerId = _reactQ4CorrectAnswer }, // Correct (3 points)
                    new() { QuestionId = _reactQ5Id, SelectedAnswerId = _reactQ5WrongAnswer }    // Wrong (0 points)
                }
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/UserQuiz/submit", submissionDto);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<UserQuizResultWithProgressDto>>();
            result.Should().NotBeNull();
            result!.IsSuccess.Should().BeTrue();
            result.Data.Should().NotBeNull();

            var quizResult = result.Data!;
            quizResult.Score.Should().Be(7); // 2+2+0+3+0
            quizResult.CorrectAnswers.Should().Be(3);
            quizResult.IsPassed.Should().BeFalse(); // Score 7 < passing score 70
            quizResult.TimeSpentInSeconds.Should().Be(450);

            // Check individual question results
            var q1Result = quizResult.QuizQuestionResults.First(q => q.QuestionId == _reactQ1Id);
            q1Result.IsCorrect.Should().BeTrue();
            q1Result.EarnedPoints.Should().Be(2);

            var q3Result = quizResult.QuizQuestionResults.First(q => q.QuestionId == _reactQ3Id);
            q3Result.IsCorrect.Should().BeFalse();
            q3Result.EarnedPoints.Should().Be(0);
        }

        [Fact]
        public async Task SubmitQuiz_AllWrongAnswers_ReturnsSuccessWithZeroScore()
        {
            // Arrange
            var userQuizId = await StartQuizAsync(_reactQuizId);

            var submissionDto = new UserQuizSubmissionDto
            {
                UserQuizId = userQuizId,
                TimeSpentInSeconds = 300,
                Answers = new List<QuizAnswerSubmissionDto>
                {
                    new() { QuestionId = _reactQ1Id, SelectedAnswerId = _reactQ1WrongAnswer },
                    new() { QuestionId = _reactQ2Id, SelectedAnswerId = _reactQ2WrongAnswer },
                    new() { QuestionId = _reactQ3Id, SelectedAnswerId = _reactQ3WrongAnswer },
                    new() { QuestionId = _reactQ4Id, SelectedAnswerId = _reactQ4WrongAnswer },
                    new() { QuestionId = _reactQ5Id, SelectedAnswerId = _reactQ5WrongAnswer }
                }
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/UserQuiz/submit", submissionDto);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<UserQuizResultWithProgressDto>>();
            result.Should().NotBeNull();
            result!.IsSuccess.Should().BeTrue();
            result.Data.Should().NotBeNull();

            var quizResult = result.Data!;
            quizResult.Score.Should().Be(0);
            quizResult.CorrectAnswers.Should().Be(0);
            quizResult.IsPassed.Should().BeFalse();
            quizResult.QuizQuestionResults.Should().AllSatisfy(q => q.IsCorrect.Should().BeFalse());
        }

        [Fact]
        public async Task SubmitQuiz_EmptyAnswers_ReturnsBadRequest()
        {
            // Arrange
            var userQuizId = await StartQuizAsync(_reactQuizId);

            var submissionDto = new UserQuizSubmissionDto
            {
                UserQuizId = userQuizId,
                TimeSpentInSeconds = 60,
                Answers = new List<QuizAnswerSubmissionDto>() // No answers provided
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/UserQuiz/submit", submissionDto);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task SubmitQuiz_PartialAnswers_ReturnsSuccessWithPartialScore()
        {
            // Arrange
            var userQuizId = await StartQuizAsync(_reactQuizId);

            var submissionDto = new UserQuizSubmissionDto
            {
                UserQuizId = userQuizId,
                TimeSpentInSeconds = 200,
                Answers = new List<QuizAnswerSubmissionDto>
                {
                    new() { QuestionId = _reactQ1Id, SelectedAnswerId = _reactQ1CorrectAnswer }, // Correct (2 points)
                    new() { QuestionId = _reactQ3Id, SelectedAnswerId = _reactQ3CorrectAnswer }  // Correct (2 points)
                    // Questions 2, 4, and 5 not answered
                }
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/UserQuiz/submit", submissionDto);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<UserQuizResultWithProgressDto>>();
            result.Should().NotBeNull();
            result!.IsSuccess.Should().BeTrue();
            result.Data.Should().NotBeNull();

            var quizResult = result.Data!;
            quizResult.Score.Should().Be(4); // 2+2
            quizResult.CorrectAnswers.Should().Be(2);
            quizResult.IsPassed.Should().BeFalse();

            // Check that unanswered questions are marked as incorrect
            var unansweredQuestion = quizResult.QuizQuestionResults.First(q => q.QuestionId == _reactQ2Id);
            unansweredQuestion.IsCorrect.Should().BeFalse();
            unansweredQuestion.EarnedPoints.Should().Be(0);
        }

        [Fact]
        public async Task SubmitQuiz_NonExistentUserQuiz_ReturnsBadRequest()
        {
            // Arrange
            var nonExistentUserQuizId = Guid.NewGuid();
            var submissionDto = new UserQuizSubmissionDto
            {
                UserQuizId = nonExistentUserQuizId,
                TimeSpentInSeconds = 300,
                Answers = new List<QuizAnswerSubmissionDto>()
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/UserQuiz/submit", submissionDto);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var errorResult = await response.Content.ReadFromJsonAsync<ApiResponse>();
            errorResult.Should().NotBeNull();
            errorResult!.IsSuccess.Should().BeFalse();
            errorResult.Message.Should().Contain("not found");
        }

        [Fact]
        public async Task SubmitQuiz_AlreadyCompleted_ReturnsBadRequest()
        {
            // Arrange
            var userQuizId = await StartQuizAsync(_reactQuizId);

            var submissionDto = new UserQuizSubmissionDto
            {
                UserQuizId = userQuizId,
                TimeSpentInSeconds = 300,
                Answers = new List<QuizAnswerSubmissionDto>
                {
                    new() { QuestionId = _reactQ1Id, SelectedAnswerId = _reactQ1CorrectAnswer }
                }
            };

            // Act - Submit quiz first time
            var firstResponse = await _client.PostAsJsonAsync("/api/UserQuiz/submit", submissionDto);
            firstResponse.EnsureSuccessStatusCode();

            // Act - Try to submit the same quiz again
            var secondResponse = await _client.PostAsJsonAsync("/api/UserQuiz/submit", submissionDto);

            // Assert
            secondResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var errorResult = await secondResponse.Content.ReadFromJsonAsync<ApiResponse>();
            errorResult.Should().NotBeNull();
            errorResult!.IsSuccess.Should().BeFalse();
            errorResult.Message.Should().Contain("already been completed");
        }

        [Fact]
        public async Task SubmitQuiz_Unauthenticated_ReturnsUnauthorized()
        {
            // Arrange - Clear auth headers
            _client.DefaultRequestHeaders.Authorization = null;
            TestIdentityContext.UserId = Guid.Empty;

            var submissionDto = new UserQuizSubmissionDto
            {
                UserQuizId = Guid.NewGuid(),
                TimeSpentInSeconds = 300,
                Answers = new List<QuizAnswerSubmissionDto>()
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/UserQuiz/submit", submissionDto);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task SubmitQuiz_NullDto_ReturnsBadRequest()
        {
            // Arrange & Act
            var response = await _client.PostAsJsonAsync("/api/UserQuiz/submit", (UserQuizSubmissionDto?)null);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task SubmitQuiz_InvalidQuestionId_ReturnsBadRequest()
        {
            // Arrange
            var userQuizId = await StartQuizAsync(_reactQuizId);

            var submissionDto = new UserQuizSubmissionDto
            {
                UserQuizId = userQuizId,
                TimeSpentInSeconds = 300,
                Answers = new List<QuizAnswerSubmissionDto>
                {
                    new() { QuestionId = Guid.NewGuid(), SelectedAnswerId = _reactQ1CorrectAnswer }, // Invalid question ID
                    new() { QuestionId = _reactQ1Id, SelectedAnswerId = _reactQ1CorrectAnswer }       // Valid question
                }
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/UserQuiz/submit", submissionDto);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task SubmitQuiz_InvalidAnswerId_HandlesGracefully()
        {
            // Arrange
            var userQuizId = await StartQuizAsync(_reactQuizId);

            var submissionDto = new UserQuizSubmissionDto
            {
                UserQuizId = userQuizId,
                TimeSpentInSeconds = 300,
                Answers = new List<QuizAnswerSubmissionDto>
                {
                    new() { QuestionId = _reactQ1Id, SelectedAnswerId = Guid.NewGuid() }, // Invalid answer ID
                    new() { QuestionId = _reactQ2Id, SelectedAnswerId = _reactQ2CorrectAnswer }  // Valid answer
                }
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/UserQuiz/submit", submissionDto);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<UserQuizResultWithProgressDto>>();
            result.Should().NotBeNull();
            result!.IsSuccess.Should().BeTrue();
            result.Data.Should().NotBeNull();

            var quizResult = result.Data!;
            quizResult.Score.Should().Be(2); // Only the valid answer should be scored
            quizResult.CorrectAnswers.Should().Be(1);
        }

        [Fact]
        public async Task SubmitQuiz_VerifyQuestionResultDetails_ContainsAllAnswerOptions()
        {
            // Arrange
            var userQuizId = await StartQuizAsync(_reactQuizId);

            var submissionDto = new UserQuizSubmissionDto
            {
                UserQuizId = userQuizId,
                TimeSpentInSeconds = 300,
                Answers = new List<QuizAnswerSubmissionDto>
                {
                    new() { QuestionId = _reactQ1Id, SelectedAnswerId = _reactQ1CorrectAnswer }
                }
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/UserQuiz/submit", submissionDto);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<UserQuizResultWithProgressDto>>();
            var quizResult = result!.Data!;

            // Verify question result details
            var q1Result = quizResult.QuizQuestionResults.First(q => q.QuestionId == _reactQ1Id);
            q1Result.QuizAnswers.Should().HaveCount(4); // Each question should have 4 answer options

            // Verify that the selected answer is marked as selected
            var selectedAnswer = q1Result.QuizAnswers.First(a => a.AnswerId == _reactQ1CorrectAnswer);
            selectedAnswer.IsSelected.Should().BeTrue();
            selectedAnswer.IsCorrect.Should().BeTrue();

            // Verify that other answers are not selected
            var unselectedAnswers = q1Result.QuizAnswers.Where(a => a.AnswerId != _reactQ1CorrectAnswer);
            unselectedAnswers.Should().AllSatisfy(a => a.IsSelected.Should().BeFalse());
        }

        [Fact]
        public async Task SubmitQuiz_ValidSubmission_UpdatesDatabaseCorrectly()
        {
            // Arrange
            var userQuizId = await StartQuizAsync(_reactQuizId);

            var submissionDto = new UserQuizSubmissionDto
            {
                UserQuizId = userQuizId,
                TimeSpentInSeconds = 500,
                Answers = new List<QuizAnswerSubmissionDto>
                {
                    new() { QuestionId = _reactQ1Id, SelectedAnswerId = _reactQ1CorrectAnswer },
                    new() { QuestionId = _reactQ2Id, SelectedAnswerId = _reactQ2CorrectAnswer }
                }
            };

            // Act
            var submitResponse = await _client.PostAsJsonAsync("/api/UserQuiz/submit", submissionDto);
            submitResponse.EnsureSuccessStatusCode();

            // Verify by fetching the submitted quiz
            var getResponse = await _client.GetAsync($"/api/UserQuiz/{userQuizId}");
            getResponse.StatusCode.Should().Be(HttpStatusCode.OK);

            var getUserQuizResult = await getResponse.Content.ReadFromJsonAsync<ApiResponse<UserQuizResultDto>>();
            getUserQuizResult!.Data!.UserQuizId.Should().Be(userQuizId);
            getUserQuizResult.Data.Score.Should().Be(4); // 2+2
            getUserQuizResult.Data.CorrectAnswers.Should().Be(2);
            getUserQuizResult.Data.TimeSpentInSeconds.Should().Be(500);
            getUserQuizResult.Data.CompletedAt.Should().NotBe(DateTime.MinValue);
        }

        [Fact]
        public async Task SubmitQuiz_WithLearningProgress_ReturnsProgressInformation()
        {
            // Arrange
            var userQuizId = await StartQuizAsync(_reactQuizId);

            var submissionDto = new UserQuizSubmissionDto
            {
                UserQuizId = userQuizId,
                TimeSpentInSeconds = 600,
                Answers = new List<QuizAnswerSubmissionDto>
                {
                    new() { QuestionId = _reactQ1Id, SelectedAnswerId = _reactQ1CorrectAnswer },
                    new() { QuestionId = _reactQ2Id, SelectedAnswerId = _reactQ2CorrectAnswer },
                    new() { QuestionId = _reactQ3Id, SelectedAnswerId = _reactQ3CorrectAnswer },
                    new() { QuestionId = _reactQ4Id, SelectedAnswerId = _reactQ4CorrectAnswer },
                    new() { QuestionId = _reactQ5Id, SelectedAnswerId = _reactQ5CorrectAnswer }
                }
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/UserQuiz/submit", submissionDto);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<UserQuizResultWithProgressDto>>();
            result.Should().NotBeNull();
            result!.IsSuccess.Should().BeTrue();
            result.Data.Should().NotBeNull();

            var quizResult = result.Data!;
            quizResult.LearningProgress.Should().BeGreaterThanOrEqualTo(0);
            quizResult.LearningProgress.Should().BeLessThanOrEqualTo(100);

            // Since this is completing one section of the React course, 
            // the learning progress should be > 0 but likely < 100 unless all sections are complete
        }
    }
}