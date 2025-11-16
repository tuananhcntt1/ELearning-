using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using ELearningAPI.Application.DTOs.Lesson;
using ELearningAPI.Application.Response;
using ELearningAPI.IntegrationTest.Fixtures;
using FluentAssertions;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.Lesson
{
    [Collection("Seeded DB Collection")]
    public class GetBySlugLessonTests : IAsyncLifetime
    {
        private readonly TestDatabaseFixture _fixture;
        private const string LessonUrl = "/api/lesson/";

        public GetBySlugLessonTests(TestDatabaseFixture fixture)
        {
            _fixture = fixture;
        }

        public async Task InitializeAsync()
        {
            // Reset database and reload seed data before each test
            await _fixture.ResetDatabaseAsync();

            // Authentication setup
            var (authResult, _) = await _fixture.GetAuthResponseAndUserIdAsync();
            _fixture.Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authResult.AccessToken);
        }

        [Fact]
        public async Task GetLessonBySlug_WhenLessonExists_ReturnsOkWithFullDetails()
        {
            // Arrange
            var lessonSlug = "introduction-to-react";

            // Act
            var response = await _fixture.Client.GetAsync(LessonUrl + $"{lessonSlug}");

            // Assert
            var content = await response.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            content.Should().NotBeNull();
            content!.IsSuccess.Should().BeTrue();
            content.Data.Should().NotBeNull();
        }

        [Fact]
        public async Task GetLessonBySlug_WhenLessonDoesNotExist_ReturnsNotFound()
        {
            // Arrange
            var notExistedLessonSlug = Guid.NewGuid();

            // Act
            var response = await _fixture.Client.GetAsync(LessonUrl + $"{notExistedLessonSlug}");

            // Assert
            var content = await response.Content.ReadFromJsonAsync<ApiResponse>();

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
            content.Should().NotBeNull();
            content!.IsSuccess.Should().BeFalse();
        }

        public Task DisposeAsync()
        {
            return Task.CompletedTask;
        }

    }
}

