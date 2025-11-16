using ELearningAPI.Application.DTOs;
using ELearningAPI.Application.DTOs.Course;
using ELearningAPI.Application.Response;
using ELearningAPI.Domain.Enums;
using ELearningAPI.Infrastructure.Data;
using ELearningAPI.IntegrationTest.Fixtures;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.Course;

[Collection("ReadOnly DB Collection")]
public class CourseGetTests : IAsyncLifetime
{
    private readonly TestSeededDatabaseFixture _fixture;

    public CourseGetTests(TestSeededDatabaseFixture fixture)
    {
        _fixture = fixture;
        // Arrange: create category + course as Admin
        var adminToken = _fixture.GetAdminAuthTokenAsync().GetAwaiter().GetResult();
        _fixture.Client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", adminToken);

    }

    public async Task InitializeAsync()
    {
        // Remove all existing courses, categories, and tags before each test
        await _fixture.ResetDatabaseAsync();
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task GetCourseById_ExistingCourse_ReturnsCourseDto()
    {
        // Act: anonymous GET by id
        var resp = await _fixture.Client.GetAsync($"/api/course/f30ac0c2-1513-4803-b99a-7d56dd810a8e");

        // Assert
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        var apiResp = JsonSerializer.Deserialize<ApiResponse<CourseDto>>(
            await resp.Content.ReadAsStringAsync(),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        )!;
        Assert.True(apiResp.IsSuccess);
        Assert.Equal(Guid.Parse("f30ac0c2-1513-4803-b99a-7d56dd810a8e"), apiResp.Data.Id);
        Assert.Equal("Complete React Developer Course", apiResp.Data.Title);
        Assert.Equal("Master React with hands-on projects and real-world applications", apiResp.Data.ShortDescription);
        Assert.Equal(45, apiResp.Data.DurationInHours);
        Assert.Equal(CourseLevel.Intermediate, apiResp.Data.Level);
        Assert.Equal(Guid.Parse("37ecf9ff-4879-45a1-afe8-8118f2db4a92"), apiResp.Data.CategoryId);
    }

    [Fact]
    public async Task GetCourseById_NotFound_Returns404()
    {
        // Act: anonymous GET with random ID
        var resp = await _fixture.Client.GetAsync($"/api/course/{Guid.NewGuid()}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, resp.StatusCode);
    }

    [Fact]
    public async Task Search_EmptyDb_ReturnsEmptyPagedResult()
    {
        // Act: default search (no query params)
        await _fixture.ClearDatabaseAsync();
        var resp = await _fixture.Client.GetAsync("/api/course");

        // Assert
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        var apiResp = JsonSerializer.Deserialize<ApiResponse<PagedResult<CourseDto>>>(
            await resp.Content.ReadAsStringAsync(),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        )!;
        Assert.True(apiResp.IsSuccess);
        Assert.Empty(apiResp.Data.Items);
        Assert.Equal(1, apiResp.Data.Metadata.CurrentPage);
        Assert.Equal(10, apiResp.Data.Metadata.PageSize);
        Assert.Equal(0, apiResp.Data.Metadata.TotalCount);
    }

    [Fact]
    public async Task Search_WithSeededCourses_SupportsPaginationSearchFilterSort()
    {
        // 1) pagination: pageSize=2, page=2 → items 3–4
        var pgResp = await _fixture.Client.GetAsync("/api/course?CurrentPage=2&PageSize=2");
        pgResp.EnsureSuccessStatusCode();
        var pgApi = JsonSerializer.Deserialize<ApiResponse<PagedResult<CourseDto>>>(
            await pgResp.Content.ReadAsStringAsync(),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        )!;
        Assert.Equal(2, pgApi.Data.Items.Count);
        Assert.Equal(15, pgApi.Data.Metadata.TotalCount);
        Assert.Equal(2, pgApi.Data.Metadata.CurrentPage);
        Assert.Equal(2, pgApi.Data.Metadata.PageSize);

        // 2) search term: only titles containing "Alpha"
        var sResp = await _fixture.Client.GetAsync("/api/course?SearchTerm=Alpha");
        sResp.EnsureSuccessStatusCode();
        var sApi = JsonSerializer.Deserialize<ApiResponse<PagedResult<CourseDto>>>(
            await sResp.Content.ReadAsStringAsync(),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        )!;
        Assert.All(sApi.Data.Items, c => Assert.Contains("Alpha", c.Title, StringComparison.OrdinalIgnoreCase));

        // 3) filter by category (all are same category so just count)
        var fResp = await _fixture.Client.GetAsync($"/api/course?CategoryId=37ecf9ff-4879-45a1-afe8-8118f2db4a92");
        fResp.EnsureSuccessStatusCode();
        var fApi = JsonSerializer.Deserialize<ApiResponse<PagedResult<CourseDto>>>(
            await fResp.Content.ReadAsStringAsync(),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        )!;
        Assert.Equal(5, fApi.Data.Items.Count);

        // 4) filter by tagA → only one course
        var tResp = await _fixture.Client.GetAsync($"/api/course?TagId=a6232167-8795-4426-8f28-2aa091bf8481");
        tResp.EnsureSuccessStatusCode();
        var tApi = JsonSerializer.Deserialize<ApiResponse<PagedResult<CourseDto>>>(
            await tResp.Content.ReadAsStringAsync(),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        )!;
        Assert.NotEmpty(tApi.Data.Items);
        Assert.Contains(tApi.Data.Items.First().Tags, tg => tg.Id == Guid.Parse("a6232167-8795-4426-8f28-2aa091bf8481"));

        // 5) sort by DurationInHours ascending
        var soResp = await _fixture.Client.GetAsync("/api/course?OrderBy=DurationInHours&IsDescending=false");
        soResp.EnsureSuccessStatusCode();
        var soApi = JsonSerializer.Deserialize<ApiResponse<PagedResult<CourseDto>>>(
            await soResp.Content.ReadAsStringAsync(),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        )!;
        var durations = soApi.Data.Items.Select(c => c.DurationInHours).ToList();
        Assert.True(durations.SequenceEqual(durations.OrderBy(d => d)));

        // 6) sort by DurationInHours descending
        var sdResp = await _fixture.Client.GetAsync("/api/course?OrderBy=DurationInHours&IsDescending=true");
        sdResp.EnsureSuccessStatusCode();
        var sdApi = JsonSerializer.Deserialize<ApiResponse<PagedResult<CourseDto>>>(
            await sdResp.Content.ReadAsStringAsync(),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        )!;
        var descDur = sdApi.Data.Items.Select(c => c.DurationInHours).ToList();
        Assert.True(descDur.SequenceEqual(descDur.OrderByDescending(d => d)));
    }

    [Fact]
    public async Task Search_InvalidQuery_ReturnsBadRequest()
    {
        // Act: malformed query string
        var resp = await _fixture.Client.GetAsync("/api/course?CurrentPage=foo");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
    }

    [Fact]
    public async Task Search_ResultsIncludeAllRequiredFields()
    {
        // Act: anonymous GET default search
        _fixture.Client.DefaultRequestHeaders.Authorization = null;
        var resp = await _fixture.Client.GetAsync("/api/course");
        resp.EnsureSuccessStatusCode();

        var apiResp = JsonSerializer.Deserialize<ApiResponse<PagedResult<CourseDto>>>(
            await resp.Content.ReadAsStringAsync(),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        )!;

        Assert.NotEmpty(apiResp.Data.Items);

       var dto = apiResp.Data.Items.Single(c => c.Title == "Complete React Developer Course");

        // Assert presence and correctness of every AC field
        Assert.Equal("Complete React Developer Course", dto.Title);
        Assert.Equal("Master React with hands-on projects and real-world applications", dto.ShortDescription);
        // Assert.False(string.IsNullOrWhiteSpace(dto.ImageUrl));           // thumbnail URL
        Assert.Equal("Web Development", dto.CategoryName);                    // category
        Assert.Equal(45, dto.DurationInHours);                            // duration
        Assert.Equal(CourseLevel.Intermediate, dto.Level);                   // difficulty/level
        Assert.Equal(3, dto.Tags.Count());                // tags
    }
}