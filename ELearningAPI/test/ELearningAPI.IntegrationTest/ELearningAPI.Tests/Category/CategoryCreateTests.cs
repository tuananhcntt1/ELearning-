using ELearningAPI.Application.DTOs.Category;
using ELearningAPI.Application.Response;
using ELearningAPI.Infrastructure.Data;
using ELearningAPI.IntegrationTest.Fixtures;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.Category;

[Collection("Seeded DB Collection")]
public class CategoryCreateTests : IAsyncLifetime
{
    private readonly TestDatabaseFixture _fixture;
    private readonly string _categoryUrl = "/api/admin/categories/";
    public CategoryCreateTests(TestDatabaseFixture fixture)
    {
        _fixture = fixture;
    }

    // Runs before each test: clear the Categories table
    public async Task InitializeAsync()
    {
        await _fixture.ResetDatabaseAsync();
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task Create_AsAdmin_Returns200AndCanBeFetched()
    {
        // Arrange: get Admin token
        var adminToken = await _fixture.GetAdminAuthTokenAsync();
        _fixture.Client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", adminToken);

        // Act: create a category
        var payload = new { Name = "NewAPI" };
        var content = new StringContent(
            JsonSerializer.Serialize(payload),
            Encoding.UTF8,
            "application/json"
        );
        var postResponse = await _fixture.Client.PostAsync(_categoryUrl, content);

        // Assert: HTTP 200 OK
        Assert.Equal(HttpStatusCode.OK, postResponse.StatusCode);

        var postJson = await postResponse.Content.ReadAsStringAsync();
        var postApiResp = JsonSerializer.Deserialize<ApiResponse<Guid>>(
            postJson,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );
        Assert.True(postApiResp.IsSuccess);
        var newId = postApiResp.Data;
        Assert.NotEqual(Guid.Empty, newId);

        // Follow‐up: GET the newly created category
        var userToken = await _fixture.GetAuthTokenAsync();
        _fixture.Client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", userToken);

        var getResponse = await _fixture.Client.GetAsync($"/api/categories/{newId}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var getJson = await getResponse.Content.ReadAsStringAsync();
        var getApiResp = JsonSerializer.Deserialize<ApiResponse<CategoryDto>>(
            getJson,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );
        Assert.True(getApiResp.IsSuccess);
        Assert.Equal(newId, getApiResp.Data.Id);
        Assert.Equal("NewAPI", getApiResp.Data.Name);

        // Slug must be present but format (timestamp) is opaque
        Assert.False(string.IsNullOrWhiteSpace(getApiResp.Data.Slug));
    }

    [Fact]
    public async Task Create_MissingName_Returns400ValidationError()
    {
        // Arrange: get Admin token
        var adminToken = await _fixture.GetAdminAuthTokenAsync();
        _fixture.Client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", adminToken);

        // Act: POST without Name property
        var content = new StringContent(
            JsonSerializer.Serialize(new { }),
            Encoding.UTF8,
            "application/json"
        );
        var resp = await _fixture.Client.PostAsync(_categoryUrl, content);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);

        var json = await resp.Content.ReadAsStringAsync();
        Assert.Contains("The Name field is required", json, StringComparison.OrdinalIgnoreCase);
    }
}