using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using ELearningAPI.Application.Response;
using ELearningAPI.IntegrationTest.Fixtures;
using FluentAssertions;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.Course
{
    [Collection("Seeded DB Collection")]
    public class CourseEnrollTests
    {
        private readonly HttpClient _client;
        private readonly TestDatabaseFixture _fixture;
        private const string NotEnrolledCourseId = "f30ac0c2-1513-4803-b99a-7d56dd810a8e";

        public CourseEnrollTests(TestDatabaseFixture fixture)
        {
            _fixture = fixture;
            _client = fixture.Client;
        }

        [Fact]
        public async Task EnrollCourse_WhenCourseIdIsValidAndUserIsAuthenticated_ReturnCreated()
        {
            // Arrange
            await _fixture.ResetDatabaseAsync();

            var token = await _fixture.GetAuthTokenAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var courseId = NotEnrolledCourseId;

            // Act
            var response = await _client.PostAsync($"/api/course/{courseId}/enroll", null);
            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Created);

            var body = await DeserializeResponse(response);
            body.IsSuccess.Should().BeTrue();
            body.StatusCode.Should().Be(HttpStatusCode.Created);
            body.Message.Should().NotBeNullOrWhiteSpace();
        }

        [Fact]
        public async Task EnrollCourse_WhenCourseDoesNotExist_ReturnNotFound()
        {
            // Arrange
            await _fixture.ResetDatabaseAsync();
            var token = await _fixture.GetAuthTokenAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var nonExistentCourseId = Guid.NewGuid();

            // Act
            var response = await _client.PostAsync($"/api/course/{nonExistentCourseId}/enroll", null);
            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var body = await DeserializeResponse(response);
            body.IsSuccess.Should().BeFalse();
            body.StatusCode.Should().Be(HttpStatusCode.NotFound);
            body.Message.ToString().Should().Contain("not found");
        }

        [Fact]
        public async Task EnrollCourse_WhenAlreadyEnrolled_ReturnBadRequest()
        {
            // Arrange
            await _fixture.ResetDatabaseAsync();
            var token = await _fixture.GetAuthTokenAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var courseId = NotEnrolledCourseId;

            // First enrollment
            await _client.PostAsync($"/api/course/{courseId}/enroll", null);

            // Second attempt
            var response = await _client.PostAsync($"/api/course/{courseId}/enroll", null);
            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var body = await DeserializeResponse(response);
            body.IsSuccess.Should().BeFalse();
            body.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            body.Message.ToString().Should().Contain("already enrolled");
        }

        [Fact]
        public async Task EnrollCourse_WhenUserIsNotAuthenticated_ReturnUnauthorized()
        {
            // Arrange
            await _fixture.ResetDatabaseAsync();

            _client.DefaultRequestHeaders.Authorization = null;

            var courseId = NotEnrolledCourseId;

            // Act
            var response = await _client.PostAsync($"/api/course/{courseId}/enroll", null);
            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        }

        private static async Task<ApiResponse> DeserializeResponse(HttpResponseMessage response)
        {
            var stream = await response.Content.ReadAsStreamAsync();
            return await JsonSerializer.DeserializeAsync<ApiResponse>(stream, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }
    }
}
