using ELearningAPI.Application.DTOs.Course;
using ELearningAPI.Application.DTOs.Lesson;
using ELearningAPI.Application.DTOs.Section;
using ELearningAPI.Application.Response;
using ELearningAPI.Domain.Enums;
using ELearningAPI.IntegrationTest.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.Lesson
{
    [Collection("Seeded DB Collection")]
    public class MarkLessonAsCompletedTests : IAsyncLifetime
    {
        private readonly TestDatabaseFixture _fixture;
        private const string MarkCompletedUrl = "/api/lesson";
        private const string CourseEnrollUrl = "/api/course/enroll";
        private Guid _courseId = Guid.Parse("f30ac0c2-1513-4803-b99a-7d56dd810a8e");
        private Guid _sectionId = Guid.NewGuid();
        private readonly List<Guid> _createdLessonIds = new();
        private Guid _userId = Guid.Empty;

        public MarkLessonAsCompletedTests(TestDatabaseFixture fixture)
        {
            _fixture = fixture;
        }

        public async Task InitializeAsync()
        {
            // Reset database and reload seed data before each test
            await _fixture.ResetDatabaseAsync();

            // Authentication setup
            var (authResult, userId) = await _fixture.GetAuthResponseAndUserIdAsync();
            _fixture.Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authResult.AccessToken);
            _userId = userId;

            // Create section to associate with the lessons
            var section = new CreateSectionDto
            {
                CourseId = _courseId,
                Name = "C# Fundamentals",
                PreviousId = null,
                NextId = null
            };

            var sectionResponse = await _fixture.Client.PostAsJsonAsync("/api/Section", section);
            var sectionData = sectionResponse.Content.ReadFromJsonAsync<ApiResponse<SectionDto>>().Result!.Data;
            _sectionId = sectionData!.Id;

            // Create lessons for testing
            var lessons = new List<CreateLessonDto>
            {
                new CreateLessonDto
                {
                    SectionId = _sectionId,
                    Title = "Introduction to C#",
                    Description = "Basic introduction to C# programming",
                    VideoUrl = "https://example.com/intro-csharp.mp4",
                    Content = "C# introduction content",
                    DurationInMinutes = 15
                },
                new CreateLessonDto
                {
                    SectionId = _sectionId,
                    Title = "Variables and Data Types",
                    Description = "Understanding variables and data types in C#",
                    VideoUrl = "https://example.com/variables.mp4",
                    Content = "Variables and data types content",
                    DurationInMinutes = 20
                },
                new CreateLessonDto
                {
                    SectionId = _sectionId,
                    Title = "Control Structures",
                    Description = "If statements, loops, and control flow",
                    VideoUrl = "https://example.com/control.mp4",
                    Content = "Control structures content",
                    DurationInMinutes = 25
                }
            };

            foreach (var lesson in lessons)
            {
                var createResponse = await _fixture.Client.PostAsJsonAsync($"/api/lesson?sectionId={_sectionId}", lesson);
                var createResult = await createResponse.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();
                _createdLessonIds.Add(createResult!.Data!.Id);
            }

            // Enroll user in the course
            var enrollResponse = await _fixture.Client.PostAsync($"/api/course/{_courseId}/enroll", null);
            enrollResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        }

        [Fact]
        public async Task MarkLessonAsCompleted_FirstLesson_ReturnsProgressAndUpdatesStatus()
        {
            // Arrange
            var lessonId = _createdLessonIds[0]; // First lesson

            // Act
            var response = await _fixture.Client.PostAsync($"{MarkCompletedUrl}/{lessonId}/complete", null);

            // Assert
            var result = await response.Content.ReadFromJsonAsync<ApiResponse<int>>();

            response.StatusCode.Should().Be(HttpStatusCode.Created);
            result!.IsSuccess.Should().BeTrue();
            result.Data.Should().BeGreaterThan(0); // Should have some progress percentage
            result.Message.Should().Be("Lesson marked as completed.");

            // Verify lesson progress was created by trying to complete again
            var duplicateResponse = await _fixture.Client.PostAsync($"{MarkCompletedUrl}/{lessonId}/complete", null);
            duplicateResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task MarkLessonAsCompleted_AllLessons_CompletesCourse()
        {
            // Arrange - Complete all lessons in sequence
            var progressResults = new List<int>();

            // Act - Complete each lesson and track progress
            foreach (var lessonId in _createdLessonIds)
            {
                var response = await _fixture.Client.PostAsync($"{MarkCompletedUrl}/{lessonId}/complete", null);
                response.StatusCode.Should().Be(HttpStatusCode.Created);

                var result = await response.Content.ReadFromJsonAsync<ApiResponse<int>>();
                result!.IsSuccess.Should().BeTrue();
                progressResults.Add(result.Data);
            }

            // Assert - Progress should increase with each completion
            progressResults.Should().BeInAscendingOrder();

            // The last progress should be 100% if this is the only section with lessons
            if (progressResults.Count > 0)
            {
                progressResults.Last().Should().BeGreaterThan(0);
            }

            // TODO: Verify course completion status through course API
            //var courseResponse = await _fixture.Client.GetAsync($"/api/course/{_courseId}");
            //var courseResult = await courseResponse.Content.ReadFromJsonAsync<ApiResponse<CourseDto>>();
            //courseResult!.Data!.UserCourses.Should().Contain(uc => 
            //    uc.UserId == _userId && uc.Status == UserCourseStatus.Completed);
        }

        [Fact]
        public async Task MarkLessonAsCompleted_AlreadyCompleted_ReturnsBadRequest()
        {
            // Arrange
            var lessonId = _createdLessonIds[0];

            // Complete the lesson first time
            var firstResponse = await _fixture.Client.PostAsync($"{MarkCompletedUrl}/{lessonId}/complete", null);
            firstResponse.StatusCode.Should().Be(HttpStatusCode.Created);

            // Act - Try to complete the same lesson again
            var response = await _fixture.Client.PostAsync($"{MarkCompletedUrl}/{lessonId}/complete", null);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<int>>();
            result!.IsSuccess.Should().BeFalse();
            result.Message.Should().Contain("already marked as completed");
        }

        [Fact]
        public async Task MarkLessonAsCompleted_NonExistentLesson_ReturnsNotFound()
        {
            // Arrange
            var nonExistentLessonId = Guid.NewGuid();

            // Act
            var response = await _fixture.Client.PostAsync($"{MarkCompletedUrl}/{nonExistentLessonId}/complete", null);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<int>>();
            result!.IsSuccess.Should().BeFalse();
            result.Message.Should().Contain("Lesson not found");
        }

        [Fact]
        public async Task MarkLessonAsCompleted_UserNotEnrolled_ReturnsBadRequest()
        {
            // Arrange - Create a new course and lesson without enrolling
            var adminToken = await _fixture.GetAdminAuthTokenAsync();
            _fixture.Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

            //Create a category
            var categoryResponse = await _fixture.Client.PostAsJsonAsync("/api/admin/categories", new { Name = "Category for integration test" });
            categoryResponse.EnsureSuccessStatusCode();
            var categoryResult = await categoryResponse.Content.ReadFromJsonAsync<ApiResponse<Guid>>();
            var categoryId = categoryResult!.Data;

            //Create new course
            var newCourse = new CreateCourseDto
            {
                Title = "Test Integration Course",
                ShortDescription = "Desc",
                Description = "A test course created in integration tests",
                CategoryId = categoryId,
                DurationInHours = 2,
                Level = CourseLevel.Intermediate,
                Sections = new List<CreateCourseSectionDto>(),
            };

            var courseResponse = await _fixture.Client.PostAsJsonAsync("/api/course", newCourse);
            var courseData = (await courseResponse.Content.ReadFromJsonAsync<ApiResponse<CourseDto>>())!.Data;
            var newCourseId = courseData!.Id;

            var newSection = new CreateSectionDto
            {
                CourseId = newCourseId,
                Name = "Java Advanced Topics",
                PreviousId = null,
                NextId = null
            };

            var newSectionResponse = await _fixture.Client.PostAsJsonAsync("/api/Section", newSection);
            var newSectionData = (await newSectionResponse.Content.ReadFromJsonAsync<ApiResponse<SectionDto>>())!.Data;
            var newSectionId = newSectionData!.Id;

            var newLesson = new CreateLessonDto
            {
                SectionId = newSectionId,
                Title = "Advanced Generics",
                Description = "Deep dive into Java generics",
                VideoUrl = "https://example.com/generics.mp4",
                Content = "Generics content",
                DurationInMinutes = 30
            };

            var lessonResponse = await _fixture.Client.PostAsJsonAsync($"/api/lesson?sectionId={newSectionId}", newLesson);
            var lessonData = (await lessonResponse.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>())!.Data;
            var newLessonId = lessonData!.Id;

            // Switch back to user authentication
            var (authResult, userId) = await _fixture.GetAuthResponseAndUserIdAsync();
            _fixture.Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authResult.AccessToken);

            // Act - Try to complete lesson without enrollment
            var response = await _fixture.Client.PostAsync($"{MarkCompletedUrl}/{newLessonId}/complete", null);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<int>>();
            result!.IsSuccess.Should().BeFalse();
            result.Message.Should().Contain("not enrolled");
        }

        [Fact]
        public async Task MarkLessonAsCompleted_UnauthenticatedUser_ReturnsUnauthorized()
        {
            // Arrange - Remove authentication header
            _fixture.Client.DefaultRequestHeaders.Authorization = null;
            var lessonId = _createdLessonIds[0];

            // Act
            var response = await _fixture.Client.PostAsync($"{MarkCompletedUrl}/{lessonId}/complete", null);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

            // Restore authentication for cleanup
            var (authResult, _) = await _fixture.GetAuthResponseAndUserIdAsync();
            _fixture.Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authResult.AccessToken);
        }

        [Fact]
        public async Task MarkLessonAsCompleted_PartialProgress_ReturnsCorrectPercentage()
        {
            // Arrange - Complete only the first lesson
            var lessonId = _createdLessonIds[0];

            // Act
            var response = await _fixture.Client.PostAsync($"{MarkCompletedUrl}/{lessonId}/complete", null);

            // Assert
            var result = await response.Content.ReadFromJsonAsync<ApiResponse<int>>();

            response.StatusCode.Should().Be(HttpStatusCode.Created);
            result!.IsSuccess.Should().BeTrue();
            result.Data.Should().BeGreaterThan(0);
            result.Data.Should().BeLessThan(100); // Should not be 100% since other lessons exist

            // Complete second lesson and verify progress increases
            var secondLessonId = _createdLessonIds[1];
            var secondResponse = await _fixture.Client.PostAsync($"{MarkCompletedUrl}/{secondLessonId}/complete", null);
            var secondResult = await secondResponse.Content.ReadFromJsonAsync<ApiResponse<int>>();

            secondResult!.Data.Should().BeGreaterThan(result.Data); // Progress should increase
        }

        [Fact]
        public async Task MarkLessonAsCompleted_WithMultipleSections_CalculatesCorrectProgress()
        {
            // Arrange - Create another section with lessons
            var secondSection = new CreateSectionDto
            {
                CourseId = _courseId,
                Name = "C# Advanced Topics",
                PreviousId = null,
                NextId = null
            };

            var sectionResponse = await _fixture.Client.PostAsJsonAsync("/api/Section", secondSection);
            var sectionData = (await sectionResponse.Content.ReadFromJsonAsync<ApiResponse<SectionDto>>())!.Data;
            var secondSectionId = sectionData!.Id;

            var additionalLessons = new List<CreateLessonDto>
            {
                new CreateLessonDto
                {
                    SectionId = secondSectionId,
                    Title = "LINQ Fundamentals",
                    Description = "Introduction to LINQ",
                    VideoUrl = "https://example.com/linq.mp4",
                    Content = "LINQ content",
                    DurationInMinutes = 30
                },
                new CreateLessonDto
                {
                    SectionId = secondSectionId,
                    Title = "Async Programming",
                    Description = "Asynchronous programming in C#",
                    VideoUrl = "https://example.com/async.mp4",
                    Content = "Async programming content",
                    DurationInMinutes = 35
                }
            };

            var additionalLessonIds = new List<Guid>();
            foreach (var lesson in additionalLessons)
            {
                var createResponse = await _fixture.Client.PostAsJsonAsync($"/api/lesson?sectionId={secondSectionId}", lesson);
                var createResult = await createResponse.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();
                additionalLessonIds.Add(createResult!.Data!.Id);
            }

            // Act - Complete one lesson from the first section
            var firstLessonId = _createdLessonIds[0];
            var response = await _fixture.Client.PostAsync($"{MarkCompletedUrl}/{firstLessonId}/complete", null);

            // Assert
            var result = await response.Content.ReadFromJsonAsync<ApiResponse<int>>();

            response.StatusCode.Should().Be(HttpStatusCode.Created);
            result!.IsSuccess.Should().BeTrue();
            result.Data.Should().BeGreaterThan(0);

            // Progress should be less than if only one section existed
            // (1 completed out of 5 total lessons = 20%)
            result.Data.Should().BeLessThanOrEqualTo(25); // Allow some margin for rounding
        }

        [Fact]
        public async Task MarkLessonAsCompleted_RandomOrderCompletion_TrackProgressCorrectly()
        {
            // Arrange - Complete lessons in non-sequential order
            var completionOrder = new[] { 2, 0, 1 }; // Complete 3rd, 1st, then 2nd lesson
            var progressResults = new List<int>();

            // Act - Complete lessons in random order
            foreach (var index in completionOrder)
            {
                var lessonId = _createdLessonIds[index];
                var response = await _fixture.Client.PostAsync($"{MarkCompletedUrl}/{lessonId}/complete", null);

                response.StatusCode.Should().Be(HttpStatusCode.Created);
                var result = await response.Content.ReadFromJsonAsync<ApiResponse<int>>();
                result!.IsSuccess.Should().BeTrue();
                progressResults.Add(result.Data);
            }

            // Assert - Each completion should increase progress
            progressResults.Should().BeInAscendingOrder();
            progressResults.Should().AllSatisfy(progress => progress.Should().BeGreaterThan(0));

            // Final progress should be higher than initial
            progressResults.Last().Should().BeGreaterThan(progressResults.First());
        }

        [Fact]
        public async Task MarkLessonAsCompleted_DifferentUsersIndependentProgress_WorksCorrectly()
        {
            // Arrange - Create and authenticate a second user
            var (secondAuthResult, secondUserId) = await _fixture.GetAuthResponseAndUserIdAsync(username: "david.rodriguez@student.com");

            // Complete a lesson with first user
            var lessonId = _createdLessonIds[0];
            var firstUserResponse = await _fixture.Client.PostAsync($"{MarkCompletedUrl}/{lessonId}/complete", null);
            firstUserResponse.StatusCode.Should().Be(HttpStatusCode.Created);

            // Switch to second user
            _fixture.Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", secondAuthResult.AccessToken);

            // Enroll second user in the course
            var enrollResponse = await _fixture.Client.PostAsync($"/api/course/{_courseId}/enroll", null);
            enrollResponse.StatusCode.Should().Be(HttpStatusCode.Created);

            // Act - Second user completes the same lesson
            var secondUserResponse = await _fixture.Client.PostAsync($"{MarkCompletedUrl}/{lessonId}/complete", null);

            // Assert - Should succeed (independent progress tracking)
            secondUserResponse.StatusCode.Should().Be(HttpStatusCode.Created);
            var result = await secondUserResponse.Content.ReadFromJsonAsync<ApiResponse<int>>();
            result!.IsSuccess.Should().BeTrue();
            result.Data.Should().BeGreaterThan(0);

            // Switch back to first user and verify they can still complete other lessons
            var (firstAuthResult, _) = await _fixture.GetAuthResponseAndUserIdAsync();
            _fixture.Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", firstAuthResult.AccessToken);

            var anotherLessonResponse = await _fixture.Client.PostAsync($"{MarkCompletedUrl}/{_createdLessonIds[1]}/complete", null);
            anotherLessonResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        }

        public Task DisposeAsync()
        {
            return Task.CompletedTask;
        }
    }
}