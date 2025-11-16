using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using ELearningAPI.Application.DTOs.LessonMaterial;
using ELearningAPI.Application.Response;
using ELearningAPI.IntegrationTest.Fixtures;
using FluentAssertions;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.LessonMaterial
{
    [Collection("Seeded DB Collection")]
    public class DeleteLessonMaterialTests : IAsyncLifetime
    {
        private readonly TestDatabaseFixture _fixture;
        private readonly HttpClient _client;
        public DeleteLessonMaterialTests(TestDatabaseFixture fixture)
        {
            _fixture = fixture;
            _client = fixture.Client;
        }

        public async Task InitializeAsync()
        {
            await _fixture.ResetDatabaseAsync();

            var (authResult, userId) = await _fixture.GetAuthResponseAndUserIdAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authResult.AccessToken);
        }

        public Task DisposeAsync()
        {
            return Task.CompletedTask;
        }

        [Fact(Skip = "Relating cloud")]
        public async Task DeleteLessonMaterial_ShouldReturnBadRequest_MaterialNotFound()
        {
            // Arrange
            var materialId = Guid.NewGuid();

            // Act
            var response = await _client.DeleteAsync($"/api/lesson-materials/{materialId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

    }
}
