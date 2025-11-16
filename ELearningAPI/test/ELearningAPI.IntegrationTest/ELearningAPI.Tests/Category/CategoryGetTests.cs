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
public class CategoryGetTests : IAsyncLifetime
{
    private readonly TestDatabaseFixture _fixture;
    private readonly string _categoryUrl = "/api/admin/categories/";
    private readonly string _categoryGetUrl = "/api/categories/";
    public CategoryGetTests(TestDatabaseFixture fixture)
    {
        _fixture = fixture;
    }

    public async Task InitializeAsync()
    {
        await _fixture.ResetDatabaseAsync();
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task GetAll_EmptyDb_ReturnsEmptyList()
    {
        // Arrange: login as normal user
        await _fixture.ClearDatabaseAsync();
        await _fixture.ClearAllCacheAsync();
        // Act
        var response = await _fixture.Client.GetAsync(_categoryGetUrl);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var json = await response.Content.ReadAsStringAsync();
        var apiResp = JsonSerializer.Deserialize<ApiResponse<IEnumerable<CategoryDto>>>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        Assert.True(apiResp.IsSuccess);
        Assert.Empty(apiResp.Data);
    }

    [Fact]
    public async Task GetAll_NonEmptyDb_ReturnsCreatedCategories()
    {
        // Arrange: login as Admin and create two categories
        var adminToken = await _fixture.GetAdminAuthTokenAsync();
        _fixture.Client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", adminToken);

        var names = new[] { "Cat One", "Cat Two" };
        var ids = new List<Guid>();

        foreach (var name in names)
        {
            var content = new StringContent(
                JsonSerializer.Serialize(new { Name = name }),
                System.Text.Encoding.UTF8,
                "application/json"
            );
            var postResp = await _fixture.Client.PostAsync(_categoryUrl, content);
            postResp.EnsureSuccessStatusCode();

            var id = JsonSerializer.Deserialize<ApiResponse<Guid>>(
                await postResp.Content.ReadAsStringAsync(),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            ).Data;
            ids.Add(id);
        }

        // Switch to normal user for GET
        _fixture.Client.DefaultRequestHeaders.Authorization = null;

        // Act
        var getAllResp = await _fixture.Client.GetAsync(_categoryGetUrl);
        Assert.Equal(HttpStatusCode.OK, getAllResp.StatusCode);

        var getAllJson = await getAllResp.Content.ReadAsStringAsync();
        var apiResp = JsonSerializer.Deserialize<ApiResponse<IEnumerable<CategoryDto>>>(
            getAllJson,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        Assert.True(apiResp.IsSuccess);
        var list = apiResp.Data.ToList();
        Assert.Equal(6, list.Count);

        for (int i = 0; i < names.Length; i++)
        {
            var dto = list.Single(c => c.Id == ids[i]);
            Assert.Equal(names[i], dto.Name);
            Assert.False(string.IsNullOrWhiteSpace(dto.Slug));
        }
    }

    [Fact]
    public async Task GetById_ExistingId_ReturnsCategoryDto()
    {
        // Arrange: login as Admin and create one category
        var adminToken = await _fixture.GetAdminAuthTokenAsync();
        _fixture.Client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", adminToken);

        var name = "LookupMe";
        var content = new StringContent(
            JsonSerializer.Serialize(new { Name = name }),
            System.Text.Encoding.UTF8,
            "application/json"
        );
        var postResp = await _fixture.Client.PostAsync(_categoryUrl, content);
        postResp.EnsureSuccessStatusCode();

        var id = JsonSerializer.Deserialize<ApiResponse<Guid>>(
            await postResp.Content.ReadAsStringAsync(),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        ).Data;

        // Switch to normal user for GET
        var userToken = await _fixture.GetAuthTokenAsync();
        _fixture.Client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", userToken);

        // Act
        var getResp = await _fixture.Client.GetAsync($"{_categoryGetUrl}{id}/");
        Assert.Equal(HttpStatusCode.OK, getResp.StatusCode);

        var getJson = await getResp.Content.ReadAsStringAsync();
        var apiResp = JsonSerializer.Deserialize<ApiResponse<CategoryDto>>(
            getJson,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        Assert.True(apiResp.IsSuccess);
        Assert.Equal(id, apiResp.Data.Id);
        Assert.Equal(name, apiResp.Data.Name);
        Assert.False(string.IsNullOrWhiteSpace(apiResp.Data.Slug));
    }

    [Fact]
    public async Task GetById_NotFound_Returns404()
    {
        // Arrange: login as normal user
        var token = await _fixture.GetAuthTokenAsync();
        _fixture.Client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        var fakeId = Guid.NewGuid();

        // Act
        var resp = await _fixture.Client.GetAsync($"{_categoryGetUrl}{fakeId}");
        Assert.Equal(HttpStatusCode.NotFound, resp.StatusCode);

        var json = await resp.Content.ReadAsStringAsync();
        var apiResp = JsonSerializer.Deserialize<ApiResponse<CategoryDto>>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        Assert.False(apiResp.IsSuccess);
        Assert.Equal("Category not found.", apiResp.Message);
    }
}