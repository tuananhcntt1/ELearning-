using ELearningAPI.IntegrationTest.Fixtures;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.Category;

[Collection("Seeded DB Collection")]
public class CategoryAuthorizationTests
{
    private readonly TestDatabaseFixture _fixture;
    private readonly string _categoryUrl = "/api/admin/categories/";
    public CategoryAuthorizationTests(TestDatabaseFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task Post_WithoutToken_Returns401()
    {
        _fixture.Client.DefaultRequestHeaders.Authorization = null;
        var payload = new { Name = "Test" };
        var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

        var response = await _fixture.Client.PostAsync(_categoryUrl, content);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Put_WithoutToken_Returns401()
    {
        _fixture.Client.DefaultRequestHeaders.Authorization = null;
        var fakeId = Guid.NewGuid();
        var payload = new { Name = "Test" };
        var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

        var response = await _fixture.Client.PutAsync($"{_categoryUrl}{fakeId}", content);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Delete_WithoutToken_Returns401()
    {
        _fixture.Client.DefaultRequestHeaders.Authorization = null;
        var fakeId = Guid.NewGuid();
        var response = await _fixture.Client.DeleteAsync($"{_categoryUrl}{fakeId}");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Post_AsNonAdminUser_Returns403()
    {
        // Arrange: get token for a seeded "normal" user (emily.johnson@student.com)
        var userToken = await _fixture.GetAuthTokenAsync();
        _fixture.Client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", userToken);

        var payload = new { Name = "ShouldFail" };
        var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

        // Act
        var response = await _fixture.Client.PostAsync(_categoryUrl, content);

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Put_AsNonAdminUser_Returns403()
    {
        var userToken = await _fixture.GetAuthTokenAsync();
        _fixture.Client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", userToken);

        var fakeId = Guid.NewGuid();
        var payload = new { Name = "ShouldFail" };
        var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

        var response = await _fixture.Client.PutAsync($"{_categoryUrl}{fakeId}", content);
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Delete_AsNonAdminUser_Returns403()
    {
        var userToken = await _fixture.GetAuthTokenAsync();
        _fixture.Client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", userToken);

        var fakeId = Guid.NewGuid();
        var response = await _fixture.Client.DeleteAsync($"{_categoryUrl}{fakeId}");
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
