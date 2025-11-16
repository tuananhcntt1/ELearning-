using ELearningAPI.Application.Response;
using ELearningAPI.Infrastructure.Data;
using ELearningAPI.IntegrationTest.Fixtures;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.Category;

[Collection("Seeded DB Collection")]
public class CategoryDeleteTests
{
    private readonly TestDatabaseFixture _fixture;
    private readonly string _categoryUrl = "/api/admin/categories/";
    public CategoryDeleteTests(TestDatabaseFixture fixture)
    {
        _fixture = fixture;
    }

    public async Task InitializeAsync()
    {
        using var scope = _fixture.Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        context.Categories.RemoveRange(context.Categories);
        await context.SaveChangesAsync();
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task Delete_ExistingId_ReturnsNoContentAndCannotBeFetched()
    {
        // Arrange: get admin token, create one category
        var adminToken = await _fixture.GetAdminAuthTokenAsync();
        _fixture.Client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", adminToken);

        // Create category "ToBeDeleted"
        var createPayload = new { Name = "ToBeDeleted" };
        var createContent = new System.Net.Http.StringContent(
            JsonSerializer.Serialize(createPayload),
            System.Text.Encoding.UTF8,
            "application/json"
        );
        var createResp = await _fixture.Client.PostAsync(_categoryUrl, createContent);
        createResp.EnsureSuccessStatusCode();
        var createdId = JsonSerializer.Deserialize<ApiResponse<Guid>>(
            await createResp.Content.ReadAsStringAsync(),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        ).Data;

        // Act: DELETE the created category
        var deleteResp = await _fixture.Client.DeleteAsync($"{_categoryUrl}{createdId}");

        // Assert: 200 OK
        Assert.Equal(HttpStatusCode.OK, deleteResp.StatusCode);

        // Now GET that ID should return 404 Not Found
        // Switch to normal user for GET (though admin token still works)
        var userToken = await _fixture.GetAuthTokenAsync();
        _fixture.Client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", userToken);

        var getAfter = await _fixture.Client.GetAsync($"/api/category/{createdId}");
        Assert.Equal(HttpStatusCode.NotFound, getAfter.StatusCode);
    }

    [Fact]
    public async Task Delete_NonexistentId_Returns404()
    {
        // Arrange: get admin token
        var adminToken = await _fixture.GetAdminAuthTokenAsync();
        _fixture.Client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", adminToken);

        var fakeId = Guid.NewGuid();

        // Act: attempt to delete non-existent category
        var deleteResp = await _fixture.Client.DeleteAsync($"{_categoryUrl}{fakeId}");

        // Assert: 404 Not Found
        Assert.Equal(HttpStatusCode.NotFound, deleteResp.StatusCode);

        // Deserialize ApiResponse for error message
        var delJson = await deleteResp.Content.ReadAsStringAsync();
        var delApiResp = JsonSerializer.Deserialize<ApiResponse>(
            delJson,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );
        Assert.False(delApiResp.IsSuccess);
        Assert.Equal("Category not found.", delApiResp.Message);
    }
}