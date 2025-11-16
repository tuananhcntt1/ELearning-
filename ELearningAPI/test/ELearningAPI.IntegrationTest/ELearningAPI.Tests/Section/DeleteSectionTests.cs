using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Application.Response;
using ELearningAPI.IntegrationTest.Fixtures;
using Newtonsoft.Json;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.Section
{
    [Collection("Seeded DB Collection")]
    public class DeleteSectionTests
    {
        private readonly HttpClient _client;
        private readonly TestDatabaseFixture _fixture;
        public DeleteSectionTests(TestDatabaseFixture fixture)
        {
            _fixture = fixture;
            _client = fixture.Client;
        }

        [Fact]
        public async Task Delete_ValidId_ReturnsSuccess()
        {
            // Arrange
            await _fixture.ResetDatabaseAsync();
            var token = await _fixture.GetAuthTokenAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            string sectionId = "c0bdea9e-5da7-4b86-9ef0-ec63b58e2573";

            // Act
            var response = await _client.DeleteAsync($"/api/Section/{sectionId}");

            // Assert
            var result = JsonConvert.DeserializeObject<ApiResponse>(await response.Content.ReadAsStringAsync());
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.True(result.IsSuccess);
            Assert.Equal("Section deleted successful", result.Message);

            _client.DefaultRequestHeaders.Clear();
        }

        [Fact]
        public async Task Delete_NotFound_ReturnsNotFound()
        {
            // Arrange
            await _fixture.ResetDatabaseAsync();
            var token = await _fixture.GetAuthTokenAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var nonExistentId = Guid.Parse("c0bdea9e-5da7-4b86-9ef0-ec63b58e2574");

            // Act
            var response = await _client.DeleteAsync($"/api/Section/{nonExistentId}");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            _client.DefaultRequestHeaders.Clear();
        }

        [Fact]
        public async Task Delete_Unauthorized_Returns401()
        {
            // Arrange
            var section = "c0bdea9e-5da7-4b86-9ef0-ec63b58e2574";

            // Act
            var response = await _client.DeleteAsync($"/api/Section/{section}");

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }
}
