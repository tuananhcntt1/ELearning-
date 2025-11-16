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
public class CategoryUpdateTests : IAsyncLifetime
{
    private readonly TestDatabaseFixture _fixture;
    private readonly string _categoryUrl = "/api/admin/categories/";
    private readonly string _categoryGetUrl = "/api/categories/";
    public CategoryUpdateTests(TestDatabaseFixture fixture)
    {
        _fixture = fixture;
    }

    // Runs before each test to ensure isolation
    public async Task InitializeAsync()
    {
        await _fixture.ResetDatabaseAsync();
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task Update_NameUnchanged_Returns200AndKeepsSlug()
    {
        // Arrange: Admin creates a category
        var adminToken = await _fixture.GetAdminAuthTokenAsync();
        _fixture.Client.DefaultRequestHeaders.Authorization =
             new AuthenticationHeaderValue("Bearer", adminToken);

        // Create initial category
        var createContent = new StringContent(
            JsonSerializer.Serialize(new { Name = "Stable" }),
            Encoding.UTF8, "application/json"
        );
        var createResp = await _fixture.Client.PostAsync(_categoryUrl, createContent);
        createResp.EnsureSuccessStatusCode();
        var id = JsonSerializer.Deserialize<ApiResponse<Guid>>(
            await createResp.Content.ReadAsStringAsync(),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        ).Data;

        // Fetch it once to capture the original slug
        var firstGet = await _fixture.Client.GetAsync($"{_categoryGetUrl}{id}");
        firstGet.EnsureSuccessStatusCode();
        var originalDto = JsonSerializer.Deserialize<ApiResponse<CategoryDto>>(
            await firstGet.Content.ReadAsStringAsync(),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        ).Data;
        var originalSlug = originalDto.Slug;

        // Act: update with the same name
        var updateContent = new StringContent(
            JsonSerializer.Serialize(new { Name = "Stable" }),
            Encoding.UTF8, "application/json"
        );
        var updateResp = await _fixture.Client.PutAsync($"{_categoryUrl}{id}", updateContent);

        // Assert update succeeded
        Assert.Equal(HttpStatusCode.OK, updateResp.StatusCode);
        var updApi = JsonSerializer.Deserialize<ApiResponse>(
            await updateResp.Content.ReadAsStringAsync(),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );
        Assert.True(updApi.IsSuccess);

        // Fetch again to verify slug is unchanged
        var secondGet = await _fixture.Client.GetAsync($"{_categoryGetUrl}{id}");
        secondGet.EnsureSuccessStatusCode();
        var updatedDto = JsonSerializer.Deserialize<ApiResponse<CategoryDto>>(
            await secondGet.Content.ReadAsStringAsync(),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        ).Data;

        Assert.Equal("Stable", updatedDto.Name);
        Assert.False(string.IsNullOrWhiteSpace(updatedDto.Slug));
        Assert.Equal(originalSlug, updatedDto.Slug);
    }


    [Fact]
    public async Task Update_NameChanged_Returns200AndUpdatesName()
    {
        // Arrange: Admin creates a category
        var adminToken = await _fixture.GetAdminAuthTokenAsync();
        _fixture.Client.DefaultRequestHeaders.Authorization =
             new AuthenticationHeaderValue("Bearer", adminToken);

        var createContent = new StringContent(
            JsonSerializer.Serialize(new { Name = "OldName" }),
            Encoding.UTF8, "application/json"
        );
        var createResp = await _fixture.Client.PostAsync(_categoryUrl, createContent);
        createResp.EnsureSuccessStatusCode();
        var id = JsonSerializer.Deserialize<ApiResponse<Guid>>(
            await createResp.Content.ReadAsStringAsync(),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        ).Data;

        // Act: update with new name
        var updateContent = new StringContent(
            JsonSerializer.Serialize(new { Name = "NewName" }),
            Encoding.UTF8, "application/json"
        );
        var updateResp = await _fixture.Client.PutAsync($"{_categoryUrl}{id}", updateContent);

        // Assert
        Assert.Equal(HttpStatusCode.OK, updateResp.StatusCode);
        var updApi = JsonSerializer.Deserialize<ApiResponse>(
            await updateResp.Content.ReadAsStringAsync(),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );
        Assert.True(updApi.IsSuccess);

        // Verify via GET that name changed
        var getResp = await _fixture.Client.GetAsync($"{_categoryGetUrl}{id}");
        getResp.EnsureSuccessStatusCode();
        var dto = JsonSerializer.Deserialize<ApiResponse<CategoryDto>>(
            await getResp.Content.ReadAsStringAsync(),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        ).Data;

        Assert.Equal("NewName", dto.Name);
        Assert.False(string.IsNullOrWhiteSpace(dto.Slug));
    }

    [Fact]
    public async Task Update_NonexistentId_Returns404()
    {
        // Arrange: Admin token only
        var adminToken = await _fixture.GetAdminAuthTokenAsync();
        _fixture.Client.DefaultRequestHeaders.Authorization =
             new AuthenticationHeaderValue("Bearer", adminToken);

        // Act
        var updateContent = new StringContent(
            JsonSerializer.Serialize(new { Name = "DoesNotMatter" }),
            Encoding.UTF8, "application/json"
        );
        var resp = await _fixture.Client.PutAsync($"{_categoryUrl}{Guid.NewGuid()}", updateContent);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, resp.StatusCode);
        var apiResp = JsonSerializer.Deserialize<ApiResponse>(
            await resp.Content.ReadAsStringAsync(),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );
        Assert.False(apiResp.IsSuccess);
        Assert.Equal("Category not found.", apiResp.Message);
    }

    [Fact]
    public async Task Update_MissingName_Returns400ValidationError()
    {
        // Arrange: Admin token only
        var adminToken = await _fixture.GetAdminAuthTokenAsync();
        _fixture.Client.DefaultRequestHeaders.Authorization =
             new AuthenticationHeaderValue("Bearer", adminToken);

        // Act: empty body => Name is missing
        var content = new StringContent(
            JsonSerializer.Serialize(new { }),
            Encoding.UTF8, "application/json"
        );
        var resp = await _fixture.Client.PutAsync($"{_categoryUrl}{Guid.NewGuid()}", content);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
        var body = await resp.Content.ReadAsStringAsync();
        Assert.Contains("The Name field is required", body, StringComparison.OrdinalIgnoreCase);
    }
}