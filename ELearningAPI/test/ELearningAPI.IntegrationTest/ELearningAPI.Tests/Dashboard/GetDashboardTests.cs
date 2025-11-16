using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using ELearningAPI.Application.DTOs.Dashboard;
using ELearningAPI.Application.Response;
using ELearningAPI.IntegrationTest.Fixtures;
using FluentAssertions;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.Dashboard
{
    [Collection("ReadOnly DB Collection")]
    public class GetDashboardTests : IAsyncLifetime
    {
        private readonly TestSeededDatabaseFixture _fixture;
        private readonly HttpClient _client;

        public GetDashboardTests(TestSeededDatabaseFixture fixture)
        {
            _fixture = fixture;
            _client = fixture.Client;
        }

        public Task InitializeAsync()
        {
            _client.DefaultRequestHeaders.Clear();

            return Task.CompletedTask;
        }

        public Task DisposeAsync() => Task.CompletedTask;

        [Fact]
        public async Task GetDashboard_WithAdminToken_Returns200WithExpectedFields()
        {
            // Arrange
            var token = await _fixture.GetAdminAuthTokenAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await _client.GetAsync("/api/admin/dashboards");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var content = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var parsed = JsonSerializer.Deserialize<ApiResponse<DashboardDto>>(content, options);

            parsed.Should().NotBeNull();
            parsed!.IsSuccess.Should().BeTrue();
            parsed.Data.Should().NotBeNull();


            parsed.Data!.TotalUsers.Should().BeGreaterThanOrEqualTo(0);
            parsed.Data.TotalCourses.Should().BeGreaterThanOrEqualTo(0);
            parsed.Data.TotalEnrollements.Should().BeGreaterThanOrEqualTo(0);
            parsed.Data.TotalLessons.Should().BeGreaterThanOrEqualTo(0);
            (parsed.Data.TotalQuizzes > 0 || parsed.Data.NewEnrollementsLast24h > 0).Should().BeTrue();
        }

        [Fact]
        public async Task GetDashboard_WithoutToken_Returns401()
        {
            // Act
            var response = await _client.GetAsync("/api/admin/dashboards");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task GetDashboard_WithNonAdminToken_Returns403()
        {
            // Arrange
            var token = await _fixture.GetAuthTokenAsync(); // Normal user
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await _client.GetAsync("/api/admin/dashboards");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

    }
}
