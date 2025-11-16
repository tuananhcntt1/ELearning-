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
    public class GetAllUserQuizTests : IAsyncLifetime
    {
        private readonly TestDatabaseFixture _fixture;
        private readonly HttpClient _client;

        // Using actual GUIDs from DataSeed.sql
        private readonly Guid _reactQuizId = new("60ef150b-7052-47dc-b028-922f0ea1a79e"); // React Fundamentals Quiz
        private readonly Guid _pythonQuizId = new("23621125-045f-43f9-b991-a6cb7d6c4213"); // Python Basics Assessment
        private readonly Guid _flutterQuizId = new("a1ca5004-717b-48eb-9e09-6065c7c66262"); // Flutter Setup and First App Quiz
        private Guid _adminId = new("8AB61F63-2938-4055-BAD1-3FD925D9F866"); // Admin user from seed data

        // UserQuiz IDs from DataSeed.sql
        private readonly Guid _perfectScoreUserQuizId = new("a4ecc72a-0948-408c-8982-34390f097274");
        private readonly Guid _partialScoreUserQuizId = new("307e8f9c-7ee7-4842-b9e1-5df280a4b354");
        private readonly Guid _zeroScoreUserQuizId = new("8a437263-3aaa-4ef9-9776-1acbc1e69c54");

        private string _adminAccessToken;

        public GetAllUserQuizTests(TestDatabaseFixture fixture)
        {
            _fixture = fixture;
            _client = _fixture.Client;
        }

        public async Task InitializeAsync()
        {
            await _fixture.ResetDatabaseAsync();

            // Authenticate as admin user (admin@test.com with password Admin123!)
            var (adminAuthResult, id) = await _fixture.GetAuthResponseAndUserIdAsync(username: "admin@elearning.com");
            _adminAccessToken = adminAuthResult.AccessToken;
            //_adminId = id;
        }

        public Task DisposeAsync() => Task.CompletedTask;

        [Fact]
        public async Task GetAll_AsAdmin_ReturnsAllUserQuizzes()
        {
            // Arrange
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _adminAccessToken);
            TestIdentityContext.UserId = _adminId;

            // Act
            var response = await _client.GetAsync("/api/UserQuiz");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<UserQuizDto>>>();
            result.Should().NotBeNull();
            result!.IsSuccess.Should().BeTrue();
            result.Data.Should().NotBeNull();

            var quizzes = result.Data!.ToList();
            quizzes.Should().HaveCount(3); // Based on DataSeed.sql having 3 UserQuiz entries
            quizzes.Should().AllSatisfy(q => q.UserId.Should().Be(_adminId));
        }

        [Fact]
        public async Task GetAll_WithQuizIdFilter_ReturnsOnlyMatchingQuizzes()
        {
            // Arrange
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _adminAccessToken);
            TestIdentityContext.UserId = _adminId;

            // Act - Filter by React quiz ID
            var response = await _client.GetAsync($"/api/UserQuiz?quizId={_reactQuizId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<UserQuizDto>>>();
            result.Should().NotBeNull();
            result!.IsSuccess.Should().BeTrue();

            var quizzes = result.Data!.ToList();
            quizzes.Should().HaveCount(3); // All 3 UserQuiz entries in seed data are for React quiz
            quizzes.Should().AllSatisfy(q => q.QuizId.Should().Be(_reactQuizId));
        }

        [Fact]
        public async Task GetAll_WithCompletedFilter_ReturnsOnlyCompletedQuizzes()
        {
            // Arrange
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _adminAccessToken);
            TestIdentityContext.UserId = _adminId;

            // Act
            var response = await _client.GetAsync("/api/UserQuiz?isCompleted=true");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<UserQuizDto>>>();
            result.Should().NotBeNull();
            result!.IsSuccess.Should().BeTrue();

            var quizzes = result.Data!.ToList();
            quizzes.Should().HaveCount(3); // All 3 UserQuiz entries in seed data are completed
            quizzes.Should().AllSatisfy(q => q.CompletedAt.Should().NotBeNull());
        }

        [Fact]
        public async Task GetAll_WithIncompletedFilter_ReturnsOnlyIncompleteQuizzes()
        {
            // Arrange
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _adminAccessToken);
            TestIdentityContext.UserId = _adminId;

            // Act
            var response = await _client.GetAsync("/api/UserQuiz?isCompleted=false");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<UserQuizDto>>>();
            result.Should().NotBeNull();
            result!.IsSuccess.Should().BeTrue();

            var quizzes = result.Data!.ToList();
            quizzes.Should().HaveCount(0); // All UserQuiz entries in seed data are completed
        }

        [Fact]
        public async Task GetAll_WithPassedFilter_ReturnsOnlyPassedQuizzes()
        {
            // Arrange
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _adminAccessToken);
            TestIdentityContext.UserId = _adminId;

            // Act
            var response = await _client.GetAsync("/api/UserQuiz?isPassed=true");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<UserQuizDto>>>();
            result.Should().NotBeNull();
            result!.IsSuccess.Should().BeTrue();

            var quizzes = result.Data!.ToList();
            quizzes.Should().HaveCount(1); // Only the perfect score quiz passed (score 12 >= passing score 70)
            quizzes.Should().AllSatisfy(q => q.IsPassed.Should().BeTrue());

            // Verify it's the perfect score quiz
            var passedQuiz = quizzes.First();
            passedQuiz.Id.Should().Be(_perfectScoreUserQuizId);
            passedQuiz.Score.Should().Be(12);
            passedQuiz.CorrectAnswers.Should().Be(5);
        }

        [Fact]
        public async Task GetAll_WithFailedFilter_ReturnsOnlyFailedQuizzes()
        {
            // Arrange
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _adminAccessToken);
            TestIdentityContext.UserId = _adminId;

            // Act
            var response = await _client.GetAsync("/api/UserQuiz?isPassed=false");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<UserQuizDto>>>();
            result.Should().NotBeNull();
            result!.IsSuccess.Should().BeTrue();

            var quizzes = result.Data!.ToList();
            quizzes.Should().HaveCount(2); // Partial score and zero score quizzes both failed
            quizzes.Should().AllSatisfy(q => q.IsPassed.Should().BeFalse());

            // Verify we have both failing quizzes
            var quizIds = quizzes.Select(q => q.Id).ToList();
            quizIds.Should().Contain(_partialScoreUserQuizId);
            quizIds.Should().Contain(_zeroScoreUserQuizId);
        }

        [Fact]
        public async Task GetAll_WithLatestAttemptFilter_ReturnsOnlyLatestAttempt()
        {
            // Arrange
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _adminAccessToken);
            TestIdentityContext.UserId = _adminId;

            // Act
            var response = await _client.GetAsync("/api/UserQuiz?latestAttempt=true");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<UserQuizDto>>>();
            result.Should().NotBeNull();
            result!.IsSuccess.Should().BeTrue();

            var quizzes = result.Data!.ToList();
            quizzes.Should().HaveCount(1); // Only one unique quiz (React quiz) so one latest attempt

            // Since all attempts are for the same quiz and have the same StartedAt (@StaticDate),
            // the latest should be determined by the order they were inserted
            var latestQuiz = quizzes.First();
            latestQuiz.QuizId.Should().Be(_reactQuizId);
        }

        [Fact]
        public async Task GetAll_WithMultipleFilters_ReturnsCorrectlyFilteredResults()
        {
            // Arrange
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _adminAccessToken);
            TestIdentityContext.UserId = _adminId;

            // Act - Get completed, passed quizzes for React
            var response = await _client.GetAsync($"/api/UserQuiz?quizId={_reactQuizId}&isCompleted=true&isPassed=true");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<UserQuizDto>>>();
            result.Should().NotBeNull();
            result!.IsSuccess.Should().BeTrue();

            var quizzes = result.Data!.ToList();
            quizzes.Should().HaveCount(1); // Only the perfect score quiz matches all criteria

            var quiz = quizzes.First();
            quiz.QuizId.Should().Be(_reactQuizId);
            quiz.IsPassed.Should().BeTrue();
            quiz.CompletedAt.Should().NotBeNull();
            quiz.Id.Should().Be(_perfectScoreUserQuizId);
        }

        [Fact]
        public async Task GetAll_WithScoreVerification_ReturnsCorrectScores()
        {
            // Arrange
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _adminAccessToken);
            TestIdentityContext.UserId = _adminId;

            // Act
            var response = await _client.GetAsync("/api/UserQuiz");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<UserQuizDto>>>();
            result.Should().NotBeNull();
            result!.IsSuccess.Should().BeTrue();

            var quizzes = result.Data!.ToList();

            // Verify specific scores from DataSeed.sql
            var perfectScoreQuiz = quizzes.First(q => q.Id == _perfectScoreUserQuizId);
            perfectScoreQuiz.Score.Should().Be(12);
            perfectScoreQuiz.CorrectAnswers.Should().Be(5);
            perfectScoreQuiz.IsPassed.Should().BeTrue();

            var partialScoreQuiz = quizzes.First(q => q.Id == _partialScoreUserQuizId);
            partialScoreQuiz.Score.Should().Be(7);
            partialScoreQuiz.CorrectAnswers.Should().Be(3);
            partialScoreQuiz.IsPassed.Should().BeFalse();

            var zeroScoreQuiz = quizzes.First(q => q.Id == _zeroScoreUserQuizId);
            zeroScoreQuiz.Score.Should().Be(0);
            zeroScoreQuiz.CorrectAnswers.Should().Be(0);
            zeroScoreQuiz.IsPassed.Should().BeFalse();
        }

        [Fact]
        public async Task GetAll_WithTimeSpentVerification_ReturnsCorrectTimeSpent()
        {
            // Arrange
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _adminAccessToken);
            TestIdentityContext.UserId = _adminId;

            // Act
            var response = await _client.GetAsync("/api/UserQuiz");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<UserQuizDto>>>();
            result.Should().NotBeNull();
            result!.IsSuccess.Should().BeTrue();

            var quizzes = result.Data!.ToList();

            // All UserQuiz entries in DataSeed.sql have TimeSpentInSeconds = 600
            quizzes.Should().AllSatisfy(q => q.TimeSpentInSeconds.Should().Be(600));
        }

        [Fact]
        public async Task GetAll_Unauthenticated_ReturnsUnauthorized()
        {
            // Arrange - Clear any existing authorization headers and reset identity context
            _client.DefaultRequestHeaders.Authorization = null;
            TestIdentityContext.UserId = Guid.Empty;

            // Act
            var response = await _client.GetAsync("/api/UserQuiz");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task GetAll_NonExistentQuizIdFilter_ReturnsNotFound()
        {
            // Arrange
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _adminAccessToken);
            TestIdentityContext.UserId = _adminId;
            var nonExistentQuizId = Guid.NewGuid();

            // Act
            var response = await _client.GetAsync($"/api/UserQuiz?quizId={nonExistentQuizId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }
    }
}