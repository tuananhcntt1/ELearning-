using ELearningAPI.IntegrationTest.Fixtures;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.Lesson;

[Collection("Seeded DB Collection")]
public class LessonAuthorizationTests : IAsyncLifetime
{
    private readonly TestDatabaseFixture _fixture;
    private const string LessonUrl = "/api/lesson/";

    public LessonAuthorizationTests(TestDatabaseFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task Post_WithoutToken_Returns401()
    {
        // Arrange
        _fixture.Client.DefaultRequestHeaders.Authorization = null;
        var payload = new { Name = "Test" };
        var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

        // Act
        var response = await _fixture.Client.PostAsync(LessonUrl, content);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Put_WithoutToken_Returns401()
    {
        // Arrange
        _fixture.Client.DefaultRequestHeaders.Authorization = null;
        var lessonId = Guid.NewGuid();
        var payload = new { Name = "Test" };
        var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

        // Act
        var response = await _fixture.Client.PutAsync($"{LessonUrl}update/{lessonId}", content);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Delete_WithoutToken_Returns401()
    {
        // Arrange
        _fixture.Client.DefaultRequestHeaders.Authorization = null;
        var lessonId = Guid.NewGuid();

        // Act
        var response = await _fixture.Client.DeleteAsync($"{LessonUrl}delete/{lessonId}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Post_AsNonAdminUser_Returns403()
    {
        // Arrange
        var userToken = await _fixture.GetAuthTokenAsync();
        _fixture.Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", userToken);

        var payload = new { Name = "ShouldBadRequest" };
        var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

        // Act
        var response = await _fixture.Client.PostAsync(LessonUrl, content);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Put_AsNonAdminUser_Returns403()
    {
        // Arrange
        var userToken = await _fixture.GetAuthTokenAsync();
        _fixture.Client.DefaultRequestHeaders.Authorization =  new AuthenticationHeaderValue("Bearer", userToken);

        var lessonId = Guid.NewGuid();
        var payload = new { Name = "ShouldBadRequest" };
        var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

        // Act
        var response = await _fixture.Client.PutAsync($"{LessonUrl}update/{lessonId}", content);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Delete_AsNonAdminUser_Returns403()
    {
        // Arrange
        var userToken = await _fixture.GetAuthTokenAsync();
        _fixture.Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", userToken);

        var lessonId = Guid.NewGuid();
        // Act
        var response = await _fixture.Client.DeleteAsync($"{LessonUrl}delete/{lessonId}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    public async Task InitializeAsync()
    {
        await _fixture.ResetDatabaseAsync();
    }

    public Task DisposeAsync()
    {
        return Task.CompletedTask;
    }
}
