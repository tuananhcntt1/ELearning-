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
    public class GetByIdUserQuizTests : IAsyncLifetime
    {
        private readonly TestDatabaseFixture _fixture;
        private readonly HttpClient _client;

        // Using actual GUIDs from DataSeed.sql
        private readonly Guid _reactQuizId = new("60ef150b-7052-47dc-b028-922f0ea1a79e"); // React Fundamentals Quiz
        private readonly Guid _adminId = new("8ab61f63-2938-4055-bad1-3fd925d9f866"); // Admin user from seed data

        // Course IDs from DataSeed.sql
        private readonly Guid _reactCourseId = new("f30ac0c2-1513-4803-b99a-7d56dd810a8e"); // Complete React Developer Course
        private readonly Guid _pythonCourseId = new("45b55cd1-cd86-4b38-9eb4-d82276c347af"); // Python for Data Science Masterclass
        private readonly Guid _flutterCourseId = new("b33a8260-073c-46a6-b907-c2dc327a91a5"); // Flutter Mobile App Development

        // UserQuiz IDs from DataSeed.sql
        private readonly Guid _perfectScoreUserQuizId = new("a4ecc72a-0948-408c-8982-34390f097274"); // Perfect score attempt
        private readonly Guid _partialScoreUserQuizId = new("307e8f9c-7ee7-4842-b9e1-5df280a4b354"); // Partial score attempt
        private readonly Guid _zeroScoreUserQuizId = new("8a437263-3aaa-4ef9-9776-1acbc1e69c54"); // Zero score attempt

        // Quiz question IDs from DataSeed.sql (React Quiz)
        private readonly Guid _reactQ1Id = new("2f8d7fae-1aa3-4f86-9db9-ff7f7f273130"); // "What is JSX in React?"
        private readonly Guid _reactQ2Id = new("03aea975-2e43-4eef-a6d6-f750db12d43a"); // "Which method is used to render a React component?"
        private readonly Guid _reactQ3Id = new("2faae5ec-9d25-4d16-b0fa-b2d5ebf43a64"); // "What are props in React?"
        private readonly Guid _reactQ4Id = new("7112d7b3-1d0f-4c0f-a896-ad7d9aa488a6"); // "How do you create a functional component in React?"
        private readonly Guid _reactQ5Id = new("a255ad14-f995-428a-b132-ed7fc3e212e1"); // "What is the virtual DOM?"

        private string _adminAccessToken;

        public GetByIdUserQuizTests(TestDatabaseFixture fixture)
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
        public async Task GetById_ExistingPerfectScoreUserQuiz_ReturnsDetailedResults()
        {
            // Arrange & Act
            var response = await _client.GetAsync($"/api/UserQuiz/{_perfectScoreUserQuizId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<UserQuizResultDto>>();
            result.Should().NotBeNull();
            result!.IsSuccess.Should().BeTrue();
            result.Data.Should().NotBeNull();

            var userQuizResult = result.Data!;
            userQuizResult.UserQuizId.Should().Be(_perfectScoreUserQuizId);
            userQuizResult.UserId.Should().Be(_adminId);
            userQuizResult.QuizId.Should().Be(_reactQuizId);
            userQuizResult.Score.Should().Be(12); // Perfect score from DataSeed.sql
            userQuizResult.CorrectAnswers.Should().Be(5);
            userQuizResult.TotalQuestions.Should().Be(5);
            userQuizResult.IsPassed.Should().BeTrue();
            userQuizResult.TimeSpentInSeconds.Should().Be(600);
            userQuizResult.CompletedAt.Should().NotBe(DateTime.MinValue);
            userQuizResult.QuizQuestionResults.Should().HaveCount(5);
        }

        [Fact]
        public async Task GetById_ExistingPartialScoreUserQuiz_ReturnsDetailedResults()
        {
            // Arrange & Act
            var response = await _client.GetAsync($"/api/UserQuiz/{_partialScoreUserQuizId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<UserQuizResultDto>>();
            result.Should().NotBeNull();
            result!.IsSuccess.Should().BeTrue();
            result.Data.Should().NotBeNull();

            var userQuizResult = result.Data!;
            userQuizResult.UserQuizId.Should().Be(_partialScoreUserQuizId);
            userQuizResult.UserId.Should().Be(_adminId);
            userQuizResult.QuizId.Should().Be(_reactQuizId);
            userQuizResult.Score.Should().Be(7); // Partial score from DataSeed.sql
            userQuizResult.CorrectAnswers.Should().Be(3);
            userQuizResult.TotalQuestions.Should().Be(5);
            userQuizResult.IsPassed.Should().BeFalse(); // Score 7 < passing score 70
            userQuizResult.TimeSpentInSeconds.Should().Be(600);
            userQuizResult.CompletedAt.Should().NotBe(DateTime.MinValue);
            userQuizResult.QuizQuestionResults.Should().HaveCount(5);
        }

        [Fact]
        public async Task GetById_ExistingZeroScoreUserQuiz_ReturnsDetailedResults()
        {
            // Arrange & Act
            var response = await _client.GetAsync($"/api/UserQuiz/{_zeroScoreUserQuizId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<UserQuizResultDto>>();
            result.Should().NotBeNull();
            result!.IsSuccess.Should().BeTrue();
            result.Data.Should().NotBeNull();

            var userQuizResult = result.Data!;
            userQuizResult.UserQuizId.Should().Be(_zeroScoreUserQuizId);
            userQuizResult.UserId.Should().Be(_adminId);
            userQuizResult.QuizId.Should().Be(_reactQuizId);
            userQuizResult.Score.Should().Be(0); // Zero score from DataSeed.sql
            userQuizResult.CorrectAnswers.Should().Be(0);
            userQuizResult.TotalQuestions.Should().Be(5);
            userQuizResult.IsPassed.Should().BeFalse();
            userQuizResult.TimeSpentInSeconds.Should().Be(600);
            userQuizResult.CompletedAt.Should().NotBe(DateTime.MinValue);
            userQuizResult.QuizQuestionResults.Should().HaveCount(5);
        }

        [Fact]
        public async Task GetById_VerifyQuestionResultsStructure_ContainsAllAnswerOptions()
        {
            // Arrange & Act
            var response = await _client.GetAsync($"/api/UserQuiz/{_perfectScoreUserQuizId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<UserQuizResultDto>>();
            var userQuizResult = result!.Data!;

            // Verify each question result has complete structure
            foreach (var questionResult in userQuizResult.QuizQuestionResults)
            {
                questionResult.QuestionId.Should().NotBeEmpty();
                questionResult.QuizId.Should().Be(_reactQuizId);
                questionResult.Question.Should().NotBeNullOrEmpty();
                questionResult.Points.Should().BeGreaterThan(0);
                questionResult.QuizAnswers.Should().HaveCount(4); // Each question has 4 answer options

                // Verify answer options structure
                foreach (var answerResult in questionResult.QuizAnswers)
                {
                    answerResult.AnswerId.Should().NotBeEmpty();
                    answerResult.QuestionId.Should().Be(questionResult.QuestionId);
                    answerResult.AnswerText.Should().NotBeNullOrEmpty();
                    // IsCorrect and IsSelected are boolean properties that can be true or false
                }

                // Verify that exactly one answer is marked as correct for each question
                questionResult.QuizAnswers.Count(a => a.IsCorrect).Should().Be(1);
            }
        }

    


        [Fact]
        public async Task GetById_IncompleteUserQuiz_ReturnsWithMinCompletedAt()
        {
            // Arrange - Create a new incomplete quiz
            var userQuizId = await StartQuizAsync(_reactQuizId);

            // Act
            var response = await _client.GetAsync($"/api/UserQuiz/{userQuizId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<UserQuizResultDto>>();
            result.Should().NotBeNull();
            result!.IsSuccess.Should().BeTrue();
            result.Data.Should().NotBeNull();

            var userQuizResult = result.Data!;
            userQuizResult.UserQuizId.Should().Be(userQuizId);
            userQuizResult.QuizId.Should().Be(_reactQuizId);
            userQuizResult.Score.Should().Be(0); // Not yet submitted
            userQuizResult.CorrectAnswers.Should().Be(0);
            userQuizResult.TotalQuestions.Should().Be(5);
            userQuizResult.IsPassed.Should().BeFalse();
            userQuizResult.CompletedAt.Should().Be(DateTime.MinValue); // Not completed yet
            userQuizResult.QuizQuestionResults.Should().HaveCount(5);

            // All questions should show no selected answers
            foreach (var questionResult in userQuizResult.QuizQuestionResults)
            {
                questionResult.IsCorrect.Should().BeFalse();
                questionResult.EarnedPoints.Should().Be(0);
                questionResult.QuizAnswers.Should().AllSatisfy(a => a.IsSelected.Should().BeFalse());
            }
        }

        [Fact]
        public async Task GetById_NonExistentUserQuiz_ReturnsNotFound()
        {
            // Arrange
            var nonExistentUserQuizId = Guid.NewGuid();

            // Act
            var response = await _client.GetAsync($"/api/UserQuiz/{nonExistentUserQuizId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var errorResult = await response.Content.ReadFromJsonAsync<ApiResponse>();
            errorResult.Should().NotBeNull();
            errorResult!.IsSuccess.Should().BeFalse();
        }

        [Fact]
        public async Task GetById_Unauthenticated_ReturnsUnauthorized()
        {
            // Arrange - Clear auth headers
            _client.DefaultRequestHeaders.Authorization = null;
            TestIdentityContext.UserId = Guid.Empty;

            // Act
            var response = await _client.GetAsync($"/api/UserQuiz/{_perfectScoreUserQuizId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task GetById_ValidGuidFormat_ParsesCorrectly()
        {
            // Arrange - Test with different valid GUID formats
            var guidWithHyphens = _perfectScoreUserQuizId.ToString();
            var guidWithoutHyphens = _perfectScoreUserQuizId.ToString("N");
            var guidUppercase = _perfectScoreUserQuizId.ToString().ToUpper();

            // Act & Assert - Standard format with hyphens
            var response1 = await _client.GetAsync($"/api/UserQuiz/{guidWithHyphens}");
            response1.StatusCode.Should().Be(HttpStatusCode.OK);

            // Act & Assert - Format without hyphens should work too
            var response2 = await _client.GetAsync($"/api/UserQuiz/{guidWithoutHyphens}");
            response2.StatusCode.Should().Be(HttpStatusCode.OK);

            // Act & Assert - Uppercase format
            var response3 = await _client.GetAsync($"/api/UserQuiz/{guidUppercase}");
            response3.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task GetById_InvalidGuidFormat_ReturnsBadRequest()
        {
            // Arrange
            var invalidGuid = "invalid-guid-format";

            // Act
            var response = await _client.GetAsync($"/api/UserQuiz/{invalidGuid}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task GetById_EmptyGuid_ReturnsNotFound()
        {
            // Arrange
            var emptyGuid = Guid.Empty;

            // Act
            var response = await _client.GetAsync($"/api/UserQuiz/{emptyGuid}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task GetById_VerifyQuizQuestionPointValues_MatchSeedData()
        {
            // Arrange & Act
            var response = await _client.GetAsync($"/api/UserQuiz/{_perfectScoreUserQuizId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<UserQuizResultDto>>();
            var userQuizResult = result!.Data!;

            // Verify point values from DataSeed.sql
            var q1Result = userQuizResult.QuizQuestionResults.First(q => q.QuestionId == _reactQ1Id);
            var q2Result = userQuizResult.QuizQuestionResults.First(q => q.QuestionId == _reactQ2Id);
            var q3Result = userQuizResult.QuizQuestionResults.First(q => q.QuestionId == _reactQ3Id);
            var q4Result = userQuizResult.QuizQuestionResults.First(q => q.QuestionId == _reactQ4Id);
            var q5Result = userQuizResult.QuizQuestionResults.First(q => q.QuestionId == _reactQ5Id);

            // Based on DataSeed.sql point values
            q1Result.Points.Should().Be(2); // "What is JSX in React?" = 2 points
            q2Result.Points.Should().Be(2); // "Which method is used to render a React component?" = 2 points
            q3Result.Points.Should().Be(2); // "What are props in React?" = 2 points
            q4Result.Points.Should().Be(3); // "How do you create a functional component in React?" = 3 points
            q5Result.Points.Should().Be(3); // "What is the virtual DOM?" = 3 points

            // Verify total possible points
            var totalPossiblePoints = userQuizResult.QuizQuestionResults.Sum(q => q.Points);
            totalPossiblePoints.Should().Be(12); // 2+2+2+3+3
        }

        [Fact]
        public async Task GetById_VerifyQuestionTexts_MatchSeedData()
        {
            // Arrange & Act
            var response = await _client.GetAsync($"/api/UserQuiz/{_perfectScoreUserQuizId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<UserQuizResultDto>>();
            var userQuizResult = result!.Data!;

            // Verify question texts from DataSeed.sql
            var q1Result = userQuizResult.QuizQuestionResults.First(q => q.QuestionId == _reactQ1Id);
            var q2Result = userQuizResult.QuizQuestionResults.First(q => q.QuestionId == _reactQ2Id);
            var q3Result = userQuizResult.QuizQuestionResults.First(q => q.QuestionId == _reactQ3Id);
            var q4Result = userQuizResult.QuizQuestionResults.First(q => q.QuestionId == _reactQ4Id);
            var q5Result = userQuizResult.QuizQuestionResults.First(q => q.QuestionId == _reactQ5Id);

            q1Result.Question.Should().Be("What is JSX in React?");
            q2Result.Question.Should().Be("Which method is used to render a React component?");
            q3Result.Question.Should().Be("What are props in React?");
            q4Result.Question.Should().Be("How do you create a functional component in React?");
            q5Result.Question.Should().Be("What is the virtual DOM?");
        }

        [Fact]
        public async Task GetById_VerifyAnswerTexts_ContainExpectedContent()
        {
            // Arrange & Act
            var response = await _client.GetAsync($"/api/UserQuiz/{_perfectScoreUserQuizId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<UserQuizResultDto>>();
            var userQuizResult = result!.Data!;

            // Verify Q1 answer texts contain expected React concepts
            var q1Result = userQuizResult.QuizQuestionResults.First(q => q.QuestionId == _reactQ1Id);
            q1Result.QuizAnswers.Should().Contain(a => a.AnswerText.Contains("syntax extension"));
            q1Result.QuizAnswers.Should().Contain(a => a.AnswerText.Contains("programming language"));
            q1Result.QuizAnswers.Should().Contain(a => a.AnswerText.Contains("CSS framework"));
            q1Result.QuizAnswers.Should().Contain(a => a.AnswerText.Contains("database"));

            // Verify Q2 answer texts contain expected React methods
            var q2Result = userQuizResult.QuizQuestionResults.First(q => q.QuestionId == _reactQ2Id);
            q2Result.QuizAnswers.Should().Contain(a => a.AnswerText.Contains("ReactDOM.render"));
            q2Result.QuizAnswers.Should().Contain(a => a.AnswerText.Contains("React.render"));
            q2Result.QuizAnswers.Should().Contain(a => a.AnswerText.Contains("component.render"));
            q2Result.QuizAnswers.Should().Contain(a => a.AnswerText.Contains("render.component"));
        }

    }
}