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
    public class StartQuizTests : IAsyncLifetime
    {
        private readonly TestDatabaseFixture _fixture;
        private readonly HttpClient _client;

        // Using actual GUIDs from DataSeed.sql
        private readonly Guid _reactQuizId = new("60ef150b-7052-47dc-b028-922f0ea1a79e"); // React Fundamentals Quiz
        private readonly Guid _pythonQuizId = new("23621125-045f-43f9-b991-a6cb7d6c4213"); // Python Basics Assessment
        private readonly Guid _flutterQuizId = new("a1ca5004-717b-48eb-9e09-6065c7c66262"); // Flutter Setup and First App Quiz
        private readonly Guid _flutterEmptyQuizId = new("4180f445-65c3-4ca2-ac5f-fea184fad54b"); // Flutter Empty Quiz
        private readonly Guid _adminId = new("8ab61f63-2938-4055-bad1-3fd925d9f866"); // Admin user from seed data

        // Course IDs from DataSeed.sql
        private readonly Guid _reactCourseId = new("f30ac0c2-1513-4803-b99a-7d56dd810a8e"); // Complete React Developer Course
        private readonly Guid _pythonCourseId = new("45b55cd1-cd86-4b38-9eb4-d82276c347af"); // Python for Data Science Masterclass
        private readonly Guid _flutterCourseId = new("b33a8260-073c-46a6-b907-c2dc327a91a5"); // Flutter Mobile App Development

        private string _adminAccessToken;

        public StartQuizTests(TestDatabaseFixture fixture)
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

            

            // Enroll in Flutter course
            var flutterEnrollResponse = await _client.PostAsync($"/api/Course/{_flutterCourseId}/enroll", null);
            flutterEnrollResponse.EnsureSuccessStatusCode();
        }

        [Fact]
        public async Task StartQuiz_ValidRequest_ReturnsUserQuizStartDto()
        {
            // Arrange
            var createDto = new CreateUserQuizDto
            {
                QuizId = _reactQuizId // Use Python quiz - no existing attempts
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/UserQuiz/start", createDto);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<UserQuizStartDto>>();
            result.Should().NotBeNull();
            result!.IsSuccess.Should().BeTrue();
            result.Data.Should().NotBeNull();

            var userQuizStart = result.Data!;
            userQuizStart.UserQuizId.Should().NotBeEmpty();
            userQuizStart.QuizId.Should().Be(_reactQuizId);
            userQuizStart.StartedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
        }

        [Fact]
        public async Task StartQuiz_DifferentQuizzes_CreatesMultipleAttempts()
        {
            // Arrange & Act - Start Python quiz (no existing attempts)
            var pythonDto = new CreateUserQuizDto { QuizId = _reactQuizId };
            var pythonResponse = await _client.PostAsJsonAsync("/api/UserQuiz/start", pythonDto);

            // Act - Start Flutter quiz (no existing attempts)
            var flutterDto = new CreateUserQuizDto { QuizId = _flutterQuizId };
            var flutterResponse = await _client.PostAsJsonAsync("/api/UserQuiz/start", flutterDto);

            // Assert
            pythonResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            flutterResponse.StatusCode.Should().Be(HttpStatusCode.OK);

            var pythonResult = await pythonResponse.Content.ReadFromJsonAsync<ApiResponse<UserQuizStartDto>>();
            var flutterResult = await flutterResponse.Content.ReadFromJsonAsync<ApiResponse<UserQuizStartDto>>();

            pythonResult!.Data!.QuizId.Should().Be(_reactQuizId);
            flutterResult!.Data!.QuizId.Should().Be(_flutterQuizId);
            pythonResult.Data.UserQuizId.Should().NotBe(flutterResult.Data.UserQuizId);
        }

        [Fact]
        public async Task StartQuiz_WithExistingCompletedAttempts_AllowsNewAttempt()
        {
            // Arrange
            // The seed data has completed UserQuiz entries for React quiz
            // This should allow starting a new attempt since they are completed
            var createDto = new CreateUserQuizDto { QuizId = _reactQuizId };

            // Act
            var response = await _client.PostAsJsonAsync("/api/UserQuiz/start", createDto);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<UserQuizStartDto>>();
            result.Should().NotBeNull();
            result!.IsSuccess.Should().BeTrue();
            result.Data.Should().NotBeNull();
            result.Data!.QuizId.Should().Be(_reactQuizId);
        }

        [Fact]
        public async Task StartQuiz_WithExistingIncompleteAttempt_ThrowsBadRequestException()
        {
            // Arrange
            var createDto = new CreateUserQuizDto { QuizId = _reactQuizId };

            // Act - Start first attempt
            var firstResponse = await _client.PostAsJsonAsync("/api/UserQuiz/start", createDto);
            firstResponse.StatusCode.Should().Be(HttpStatusCode.OK);

            // Act - Try to start second attempt for same quiz (should fail because first is incomplete)
            var secondResponse = await _client.PostAsJsonAsync("/api/UserQuiz/start", createDto);

            // Assert
            secondResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var errorResult = await secondResponse.Content.ReadFromJsonAsync<ApiResponse>();
            errorResult.Should().NotBeNull();
            errorResult!.IsSuccess.Should().BeFalse();
            errorResult.Message.Should().Contain("incomplete quiz attempt");
        }

        [Fact]
        public async Task StartQuiz_NonExistentQuiz_ThrowsBadRequest()
        {
            // Arrange
            var createDto = new CreateUserQuizDto
            {
                QuizId = Guid.NewGuid() // Non-existent quiz ID
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/UserQuiz/start", createDto);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var errorResult = await response.Content.ReadFromJsonAsync<ApiResponse>();
            errorResult.Should().NotBeNull();
            errorResult!.IsSuccess.Should().BeFalse();
        }

        [Fact]
        public async Task StartQuiz_Unauthenticated_ReturnsUnauthorized()
        {
            // Arrange - Clear auth headers
            _client.DefaultRequestHeaders.Authorization = null;
            TestIdentityContext.UserId = Guid.Empty;

            var createDto = new CreateUserQuizDto { QuizId = _reactQuizId };

            // Act
            var response = await _client.PostAsJsonAsync("/api/UserQuiz/start", createDto);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

    

        [Fact]
        public async Task StartQuiz_EmptyQuiz_ReturnsValidResponse()
        {
            // Arrange
            var createDto = new CreateUserQuizDto { QuizId = _flutterEmptyQuizId };

            // Act
            var response = await _client.PostAsJsonAsync("/api/UserQuiz/start", createDto);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<UserQuizStartDto>>();
            result.Should().NotBeNull();
            result!.IsSuccess.Should().BeTrue();
            result.Data.Should().NotBeNull();
            result.Data!.QuizId.Should().Be(_flutterEmptyQuizId);
        }

        [Fact]
        public async Task StartQuiz_NullDto_ReturnsBadRequest()
        {
            // Arrange & Act
            var response = await _client.PostAsJsonAsync("/api/UserQuiz/start", (CreateUserQuizDto?)null);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task StartQuiz_EmptyQuizId_ReturnsBadRequest()
        {
            // Arrange
            var createDto = new CreateUserQuizDto { QuizId = Guid.Empty };

            // Act
            var response = await _client.PostAsJsonAsync("/api/UserQuiz/start", createDto);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }


        [Fact]
        public async Task StartQuiz_ValidRequest_CreatesUserQuizInDatabase()
        {
            // Arrange
            var createDto = new CreateUserQuizDto { QuizId = _reactQuizId };

            // Act
            var response = await _client.PostAsJsonAsync("/api/UserQuiz/start", createDto);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<UserQuizStartDto>>();
            var userQuizId = result!.Data!.UserQuizId;

            // Verify the UserQuiz was created by fetching it
            var getResponse = await _client.GetAsync($"/api/UserQuiz/{userQuizId}");
            getResponse.StatusCode.Should().Be(HttpStatusCode.OK);

            var getUserQuizResult = await getResponse.Content.ReadFromJsonAsync<ApiResponse<UserQuizResultDto>>();
            getUserQuizResult!.Data!.UserQuizId.Should().Be(userQuizId);
            getUserQuizResult.Data.QuizId.Should().Be(_reactQuizId);
            getUserQuizResult.Data.CompletedAt.Should().Be(DateTime.MinValue); // Not completed yet
        }

        [Fact]
        public async Task StartQuiz_SuccessMessage_ReturnsCorrectMessage()
        {
            // Arrange
            var createDto = new CreateUserQuizDto { QuizId = _flutterQuizId };

            // Act
            var response = await _client.PostAsJsonAsync("/api/UserQuiz/start", createDto);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<UserQuizStartDto>>();
            result.Should().NotBeNull();
            result!.IsSuccess.Should().BeTrue();
            result.Message.Should().Be("Quiz started successfully");
        }

        [Fact]
        public async Task StartQuiz_UserNotEnrolledInCourse_ThrowsBadRequestException()
        {
            // Arrange - User not taking in flutter course
            var createDto = new CreateUserQuizDto { QuizId = _pythonQuizId };

            // Act
            var response = await _client.PostAsJsonAsync("/api/UserQuiz/start", createDto);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var errorResult = await response.Content.ReadFromJsonAsync<ApiResponse>();
            errorResult.Should().NotBeNull();
            errorResult!.IsSuccess.Should().BeFalse();
            errorResult.Message.Should().Contain("not enrolled in this course");
        }

    }
}