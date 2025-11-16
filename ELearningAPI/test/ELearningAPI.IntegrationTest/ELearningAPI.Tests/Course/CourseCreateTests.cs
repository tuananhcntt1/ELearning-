using ELearningAPI.Application.DTOs.Course;
using ELearningAPI.Application.Response;
using ELearningAPI.Domain.Enums;
using ELearningAPI.IntegrationTest.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.Course;

[Collection("Seeded DB Collection")]
public class CourseCreateTests : IAsyncLifetime
{
    private readonly TestDatabaseFixture _fixture;
    private readonly HttpClient _client;
    public CourseCreateTests(TestDatabaseFixture fixture)
    {
        _fixture = fixture;
        _client = fixture.Client;
    }
    [Fact]
    public async Task CreateCourse_AsAdmin_ReturnCourseDto()
    {
        //Arrange
        var token = await _fixture.GetAdminAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        //Create new course
        var newCourse = new CreateCourseDto
        {
            Title = "Test Integration Course",
            ShortDescription = "Desc",
            Description = "A test course created in integration tests",
            CategoryId = Guid.Parse("37ecf9ff-4879-45a1-afe8-8118f2db4a92"),
            DurationInHours = 2,
            Level = CourseLevel.Intermediate,
            Sections = new List<CreateCourseSectionDto>(),
            TagIds = new HashSet<Guid>()
        };

        var content = new StringContent(
            JsonSerializer.Serialize(newCourse),
            Encoding.UTF8,
            "application/json");

        //Act
        var response = await _client.PostAsync("/api/course", content);

        //Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var json = await response.Content.ReadAsStringAsync();
        var apiResponse = JsonSerializer.Deserialize<ApiResponse<CourseDto>>
            (json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        var result = apiResponse!.Data;
        result.Should().NotBeNull();
        result.Title.Should().Be(newCourse.Title);
        result.ShortDescription.Should().Be(newCourse.ShortDescription);
        result.Description.Should().Be(newCourse.Description);
        result.CategoryId.Should().Be(newCourse.CategoryId);
        result.DurationInHours.Should().Be(newCourse.DurationInHours);
        result.Level.Should().Be(newCourse.Level);
        result.Tags.Select(t => t.Id).Should().BeEquivalentTo(newCourse.TagIds);
    }
    [Fact]
    public async Task CreateCourse_AsAdminWithMissingCourseFields_ReturnBadRequest()
    {
        // Arrange
        var token = await _fixture.GetAdminAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var newCourse = new CreateCourseDto
        {
            Title = "Test Integration Course",
            Description = "A test course created in integration tests"
        };

        var content = new StringContent(
            JsonSerializer.Serialize(newCourse),
            Encoding.UTF8,
            "application/json");

        // Act
        var response = await _client.PostAsync("/api/course", content); 

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateCourse_UnauthorizedUser_ReturnUnauthorized()
    {
        //Arrange
        var notAdminClient = _fixture.Factory.CreateClient();

        //Create new course
        var newCourse = new CreateCourseDto
        {
            Title = "Test Integration Course",
            ShortDescription = "Desc",
            Description = "A test course created in integration tests",
            CategoryId = Guid.Parse("37ecf9ff-4879-45a1-afe8-8118f2db4a92"),
            DurationInHours = 2,
            Level = CourseLevel.Intermediate,
            Sections = new List<CreateCourseSectionDto>(),
            TagIds = new HashSet<Guid>()
        };

        var content = new StringContent(
            JsonSerializer.Serialize(newCourse),
            Encoding.UTF8,
            "application/json");

        //Act
        var response = await notAdminClient.PostAsync("/api/course", content);

        //Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    //For later
    [Fact(Skip ="Admin not implemented")]
    public async Task CreateCourse_NotAdmin_ReturnForbidden()
    {
        //Arrange
        var notAdminClient = _fixture.Factory.CreateClient();

        //Create new course
        var newCourse = new CreateCourseDto
        {
            Title = "Test Integration Course",
            ShortDescription = "Desc",
            Description = "A test course created in integration tests",
            CategoryId = Guid.Parse("37ecf9ff-4879-45a1-afe8-8118f2db4a92"),
            DurationInHours = 2,
            Level = CourseLevel.Intermediate,
            Sections = new List<CreateCourseSectionDto>(),
            TagIds = new HashSet<Guid>()
        };

        var content = new StringContent(
            JsonSerializer.Serialize(newCourse),
            Encoding.UTF8,
            "application/json");

        //Act
        var response = await notAdminClient.PostAsync("/api/course", content);

        //Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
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