using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Application.DTOs.Section;
using ELearningAPI.Application.Response;
using ELearningAPI.IntegrationTest.Fixtures;
using Newtonsoft.Json;
using System.Net.Http.Headers;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.Section
{
    [Collection("Seeded DB Collection")]
    public class UpdateSectionTests
    {
        private readonly HttpClient _client;
        private readonly TestDatabaseFixture _fixture;
        public UpdateSectionTests(TestDatabaseFixture fixture)
        {
            _fixture = fixture;
            _client = fixture.Client;
        }

        [Fact]
        public async Task Update_ValidDto_ReturnsSuccess()
        {
            await _fixture.ResetDatabaseAsync();
            var token = await _fixture.GetAuthTokenAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var dto = new UpdateSectionDto
            {
                Id = Guid.Parse("c0bdea9e-5da7-4b86-9ef0-ec63b58e2573"),
                CourseId = Guid.Parse("f30ac0c2-1513-4803-b99a-7d56dd810a8e"),
                Name = "Updated Name",
                PreviousId = null,
                NextId = null
            };

            var response = await _client.PutAsJsonAsync($"/api/Section/{dto.Id}", dto);
            var result = JsonConvert.DeserializeObject<ApiResponse<SectionDto>>(await response.Content.ReadAsStringAsync());

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.True(result.IsSuccess);
            Assert.Equal("Section updated successfully.", result.Message);
            Assert.Equal("Updated Name", result.Data.Name);

            _client.DefaultRequestHeaders.Clear();
        }

        [Fact]
        public async Task Update_IdMismatch_ReturnsBadRequest()
        {
            await _fixture.ResetDatabaseAsync();
            var token = await _fixture.GetAuthTokenAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var dto = new UpdateSectionDto
            {
                Id = Guid.Parse("c0bdea9e-5da7-4b86-9ef0-ec63b58e2574"),
                CourseId = Guid.Parse("f30ac0c2-1513-4803-b99a-7d56dd810a8e"),
                Name = "Test"
            };

            var response = await _client.PutAsJsonAsync($"/api/Section/{Guid.Parse("c0bdea9e-5da7-4b86-9ef0-ec63b58e2575")}", dto);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

            _client.DefaultRequestHeaders.Clear();
        }

        [Fact]
        public async Task Update_SectionNotFound_ReturnsNotFound()
        {
            await _fixture.ResetDatabaseAsync();
            var token = await _fixture.GetAuthTokenAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var dto = new UpdateSectionDto
            {
                Id = Guid.NewGuid(),
                CourseId = Guid.Parse("f30ac0c2-1513-4803-b99a-7d56dd810a8e"),
                Name = "Doesn't Exist"
            };

            var response = await _client.PutAsJsonAsync($"/api/Section/{dto.Id}", dto);

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

            _client.DefaultRequestHeaders.Clear();
        }

        [Fact]
        public async Task Update_InvalidCourseId_ReturnsBadRequest()
        {
            await _fixture.ResetDatabaseAsync();
            var token = await _fixture.GetAuthTokenAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);


            var dto = new UpdateSectionDto
            {
                Id = Guid.Parse("c0bdea9e-5da7-4b86-9ef0-ec63b58e2573"),
                CourseId = Guid.NewGuid(),
                Name = "New"
            };

            var response = await _client.PutAsJsonAsync($"/api/Section/{dto.Id}", dto);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            _client.DefaultRequestHeaders.Clear();
        }

        [Fact]
        public async Task Update_EmptyName_ReturnsBadRequest()
        {
            await _fixture.ResetDatabaseAsync();
            var token = await _fixture.GetAuthTokenAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);


            var dto = new UpdateSectionDto
            {
                Id = Guid.Parse("c0bdea9e-5da7-4b86-9ef0-ec63b58e2573"),
                CourseId = Guid.Parse("f30ac0c2-1513-4803-b99a-7d56dd810a8e"),
                Name = ""
            };

            var response = await _client.PutAsJsonAsync($"/api/Section/{dto.Id}", dto);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            _client.DefaultRequestHeaders.Clear();
        }

        [Fact]
        public async Task Update_NameTooLong_ReturnsBadRequest()
        {
            await _fixture.ResetDatabaseAsync();
            var token = await _fixture.GetAuthTokenAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var dto = new UpdateSectionDto
            {
                Id = Guid.Parse("c0bdea9e-5da7-4b86-9ef0-ec63b58e2573"),
                CourseId = Guid.Parse("f30ac0c2-1513-4803-b99a-7d56dd810a8e"),
                Name = new string('A', 201)
            };

            var response = await _client.PutAsJsonAsync($"/api/Section/{dto.Id}", dto);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            _client.DefaultRequestHeaders.Clear();
        }

        [Fact]
        public async Task Update_PreviousEqualsNext_ReturnsBadRequest()
        {
            await _fixture.ResetDatabaseAsync();
            var token = await _fixture.GetAuthTokenAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var id = Guid.NewGuid();

            var dto = new UpdateSectionDto
            {

                Id = Guid.Parse("c0bdea9e-5da7-4b86-9ef0-ec63b58e2573"),
                CourseId = Guid.Parse("f30ac0c2-1513-4803-b99a-7d56dd810a8e"),
                Name = "Test",
                PreviousId = id,
                NextId = id
            };

            var response = await _client.PutAsJsonAsync($"/api/Section/{dto.Id}", dto);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            _client.DefaultRequestHeaders.Clear();
        }

        [Fact]
        public async Task Update_InvalidPreviousId_ReturnsBadRequest()
        {
            await _fixture.ResetDatabaseAsync();
            var token = await _fixture.GetAuthTokenAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var dto = new UpdateSectionDto
            {
                Id = Guid.Parse("c0bdea9e-5da7-4b86-9ef0-ec63b58e2573"),
                CourseId = Guid.Parse("f30ac0c2-1513-4803-b99a-7d56dd810a8e"),
                Name = "Invalid Previous",
                PreviousId = Guid.NewGuid()
            };

            var response = await _client.PutAsJsonAsync($"/api/Section/{dto.Id}", dto);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            _client.DefaultRequestHeaders.Clear();
        }

        [Fact]
        public async Task Update_InvalidNextId_ReturnsBadRequest()
        {
            await _fixture.ResetDatabaseAsync();
            var token = await _fixture.GetAuthTokenAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var dto = new UpdateSectionDto
            {
                Id = Guid.Parse("c0bdea9e-5da7-4b86-9ef0-ec63b58e2573"),
                CourseId = Guid.Parse("f30ac0c2-1513-4803-b99a-7d56dd810a8e"),
                Name = "Invalid Next",
                NextId = Guid.NewGuid()
            };

            var response = await _client.PutAsJsonAsync($"/api/Section/{dto.Id}", dto);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            _client.DefaultRequestHeaders.Clear();
        }

        [Fact]
        public async Task Update_PreviousNextNotAdjacent_ReturnsBadRequest()
        {
            // Arrange
            await _fixture.ResetDatabaseAsync();
            var token = await _fixture.GetAuthTokenAsync();

            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Assume sections were added with no linking
            var sectionId1 = Guid.Parse("f30ac0c2-1513-4803-b99a-7d56dd810a8e");
            var sectionId2 = Guid.Parse("46f9179f-0ebb-429d-be64-bff49c7f62f5");

            var dto = new UpdateSectionDto
            {
                CourseId = Guid.Parse("45b55cd1-cd86-4b38-9eb4-d82276c347af"),
                Name = "Middle",
                PreviousId = sectionId1,
                NextId = sectionId2
            };
            // Act
            var response = await _client.PutAsJsonAsync($"/api/Section/{dto.Id}", dto);
            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            _client.DefaultRequestHeaders.Clear();
        }

        [Fact]
        public async Task Update_Unauthorized_Returns401()
        {

            var dto = new UpdateSectionDto
            {
                Id = Guid.Parse("c0bdea9e-5da7-4b86-9ef0-ec63b58e2573"),
                CourseId = Guid.Parse("f30ac0c2-1513-4803-b99a-7d56dd810a8e"),
                Name = "New Name"
            };

            var response = await _client.PutAsJsonAsync($"/api/Section/{dto.Id}", dto);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }
}
