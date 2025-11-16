using ELearningAPI.Application.DTOs.Course;
using ELearningAPI.Application.Response;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Enums;
using ELearningAPI.IntegrationTest.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.Course;

[Collection("Seeded DB Collection")]
public class CourseUpdateTests : IAsyncLifetime
{
    private readonly TestDatabaseFixture _fixture;
    private readonly HttpClient _client;
    private readonly UpdateCourseDto _course;
    public CourseUpdateTests(TestDatabaseFixture fixture)
    {
        _fixture = fixture;
        _client = fixture.Client;
        _course = new UpdateCourseDto
        {
            Id = Guid.Parse("f30ac0c2-1513-4803-b99a-7d56dd810a8e"),
            Title = "Original Title",
            Description = "Updated Disc",
            ShortDescription = "Updated Short",
            DurationInHours = 10,
            Level = CourseLevel.Advanced,
            CategoryId = Guid.Parse("37ecf9ff-4879-45a1-afe8-8118f2db4a92"),
            TagIds = new HashSet<Guid>() { Guid.Parse("4f1d2ee4-c8a9-4beb-abe4-62cf5bb07cf3") }
        };
    }

    [Fact]
    public async Task UpdateCourse_AsAdminAndWithValidId_ReturnOkAndUpdatedCourse()
    {
        //Arrange
        var token = await _fixture.GetAdminAuthTokenAsync("admin@test.com");
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        //Update the course
        var updateDto = _course;

        var updateContent = new StringContent
            (
                JsonSerializer.Serialize(updateDto),
                Encoding.UTF8,
                "application/json"
            );

        //Act
        var updateResponse = await _client.PutAsync($"/api/course/{_course.Id}", updateContent);

        //Assert
        updateResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var updateJson = await updateResponse.Content.ReadAsStringAsync();
        var updated = JsonSerializer.Deserialize<ApiResponse<CourseDto>>
            (
                updateJson, 
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );

        updated.Should().NotBeNull();
        updated!.Data!.Title.Should().Be(updateDto.Title);
        updated.Data.ShortDescription.Should().Be(updateDto.ShortDescription);
        updated.Data.Description.Should().Be(updateDto.Description);
        updated.Data.DurationInHours.Should().Be(updateDto.DurationInHours);
        updated.Data.Level.Should().Be(updateDto.Level);
    }

    [Fact]
    public async Task UpdateCourse_NotAsAdminWithValidId_ReturnForbidden()
    {
        //Arrange
        var token = await _fixture.GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        //Update the course
        var updateDto = _course;

        var updateContent = new StringContent
            (
                JsonSerializer.Serialize(updateDto),
                Encoding.UTF8,
                "application/json"
            );

        //Act
        var updateResponse = await _client.PutAsync($"/api/course/{_course.Id}", updateContent);

        //Assert
        updateResponse.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task UpdateCourse_AsAdminWithValidIdButMissingRequiredFields_ReturnBadRequest()
    {
        //Arrange
        var token = await _fixture.GetAdminAuthTokenAsync("admin@test.com");
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        //Update the course
        var updateDto = new UpdateCourseDto
        {
            Id = Guid.Parse("f30ac0c2-1513-4803-b99a-7d56dd810a8e"),
            Title = "Original Title",
            Description = "Updated Disc",
            ShortDescription = "Updated Short",
            DurationInHours = 10,
            Level = CourseLevel.Advanced,
            
        };

        var updateContent = new StringContent
            (
                JsonSerializer.Serialize(updateDto),
                Encoding.UTF8,
                "application/json"
            );

        //Act
        var updateResponse = await _client.PutAsync($"/api/course/{_course.Id}", updateContent);

        //Assert
        updateResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task UpdateCourse_AsAdminAndIdNotFound_ReturnNotFound()
    {
        //Arrange
        var token = await _fixture.GetAdminAuthTokenAsync("admin@test.com");
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        //Update the course
        var updateDto = new UpdateCourseDto
        {
            Id = Guid.NewGuid(),
            Title = "Original Title",
            Description = "Updated Disc",
            ShortDescription = "Updated Short",
            DurationInHours = 10,
            Level = CourseLevel.Advanced,
            CategoryId = Guid.Parse("37ecf9ff-4879-45a1-afe8-8118f2db4a92")
        };

        var updateContent = new StringContent
            (
                JsonSerializer.Serialize(updateDto),
                Encoding.UTF8,
                "application/json"
            );

        //Act
        var updateResponse = await _client.PutAsync($"/api/course/{_course.Id}", updateContent);

        //Assert
        updateResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
    [Fact]
    public async Task UpdateCourse_UnauthorizedUser_ReturnUnauthorized()
    {
        //Arrange
        var UnauthorizedUser = _fixture.Factory.CreateClient();

        //Update the course
        var updateDto = _course;

        var updateContent = new StringContent
            (
                JsonSerializer.Serialize(updateDto),
                Encoding.UTF8,
                "application/json"
            );

        //Act
        var updateResponse = await UnauthorizedUser.PutAsync($"/api/course/{_course.Id}", updateContent);

        //Assert
        updateResponse.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
    public async Task InitializeAsync()
    {
        await _fixture.ResetDatabaseAsync();
    }

    public Task DisposeAsync() => Task.CompletedTask;
}

