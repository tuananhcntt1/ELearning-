using Azure.Identity;
using ELearningAPI.IntegrationTest.Fixtures;
using FluentAssertions;
using FluentAssertions.Execution;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.Course;

[Collection("Seeded DB Collection")]
public class CourseDeleteTests:IAsyncLifetime
{
    private readonly TestDatabaseFixture _fixture;
    private readonly HttpClient _client;
    private readonly Guid _courseIdToDelete;
    public CourseDeleteTests (TestDatabaseFixture fixture)
    {
        _fixture = fixture;
        _client = fixture.Client;
        _courseIdToDelete = Guid.Parse("f30ac0c2-1513-4803-b99a-7d56dd810a8e");
    }

    [Fact]
    public async Task DeleteCourse_AsAdminAndValidId_ReturnOK()
    {
        //Arrange 
        var token = await _fixture.GetAdminAuthTokenAsync("admin@test.com");
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        //Act
        var deleteResponse = await _client.DeleteAsync($"/api/course/{_courseIdToDelete}");

        //Assert
        deleteResponse.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
    }

    [Fact]
    public async Task DeleteCourse_AsAdminAndNotFoundId_ReturnNotFound()
    {
        //Arrange 
        var token = await _fixture.GetAdminAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        //Act
        var deleteResponse = await _client.DeleteAsync($"/api/course/{Guid.NewGuid()}");

        //Assert
        deleteResponse.StatusCode.Should().Be(System.Net.HttpStatusCode.NotFound);
    }

    [Fact(Skip = "Admin not implemented")]
    public async Task DeleteCourse_NotAsAdmin_ReturnForbidden()
    {
        //Arrange
        var token = await _fixture.GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
        var notAdminClient = _fixture.Factory.CreateClient();

        //Act
        var deleteResponse = await _client.DeleteAsync($"/api/course/{_courseIdToDelete}");

        //Assert
        deleteResponse.StatusCode.Should().Be(System.Net.HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task DeleteCourse_AsAdminDeleteIdMultipleTimes_ReturnNotFound()
    {
        //Arrange 
        var token = await _fixture.GetAdminAuthTokenAsync("admin@test.com");
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        //Act 
        var deleteResponse = await _client.DeleteAsync($"/api/course/{_courseIdToDelete}");
        deleteResponse.EnsureSuccessStatusCode();
        var deleteResponse2 = await _client.DeleteAsync($"/api/course/{_courseIdToDelete}");
        //Assert
        deleteResponse2.StatusCode.Should().Be(System.Net.HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DeleteCourse_UnauthorizedUser_ReturnUnauthorized()
    {
        //Arrange
        var unauthorizedUser = _fixture.Factory.CreateClient();
        //Act
        var deleteResponse = await unauthorizedUser.DeleteAsync($"/api/course/{_courseIdToDelete}");
        //Assert
        deleteResponse.StatusCode.Should().Be(System.Net.HttpStatusCode.Unauthorized);
    }
    public async Task InitializeAsync()
    {
        await _fixture.ResetDatabaseAsync();
    }

    public Task DisposeAsync() => Task.CompletedTask;
}

