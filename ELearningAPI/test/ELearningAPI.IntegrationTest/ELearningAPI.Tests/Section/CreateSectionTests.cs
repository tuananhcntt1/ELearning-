using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Application.DTOs.Section;
using ELearningAPI.Application.Response;
using ELearningAPI.IntegrationTest.Fixtures;
using FluentAssertions;
using Newtonsoft.Json;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.Section
{

    [Collection("Seeded DB Collection")]
    public class CreateSectionTests
    {
        private readonly HttpClient _client;
        private readonly TestDatabaseFixture _fixture;
        private const string apiURL = "/api/Section";
        public CreateSectionTests(TestDatabaseFixture fixture)
        {
            _fixture = fixture;
            _client = fixture.Client;
        }

        [Fact]
        public async Task Create_ValidDto_ReturnsCreatedSection()
        {
            // Arrange
            await _fixture.ResetDatabaseAsync();
            var token = await _fixture.GetAuthTokenAsync(); 
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var courseId = Guid.Parse("f30ac0c2-1513-4803-b99a-7d56dd810a8e");

            var dto = new CreateSectionDto
            {
                CourseId = courseId,
                Name = "C#",
                PreviousId = null,
                NextId = null
            };

            // Act
            var response = await _client.PostAsJsonAsync(apiURL, dto);

            // Assert
            var responseBody = await response.Content.ReadAsStringAsync();

            var apiResponse = JsonConvert.DeserializeObject<ApiResponse<SectionDto>>(responseBody);

            response.StatusCode.Should().Be(HttpStatusCode.Created);
            Assert.True(apiResponse.IsSuccess);
            Assert.Equal("Section created successfully.", apiResponse.Message);
            Assert.NotEqual(Guid.Empty, apiResponse.Data.Id);
            Assert.Equal("C#", apiResponse.Data.Name);
            _client.DefaultRequestHeaders.Clear();
        }

        [Fact]
        public async Task Create_InvalidCourseId_ReturnsBadRequest()
        {
            await _fixture.ResetDatabaseAsync();
            var token = await _fixture.GetAuthTokenAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var dto = new CreateSectionDto
            {
                CourseId = Guid.NewGuid(), 
                Name = "Invalid Course Section"
            };

            var response = await _client.PostAsJsonAsync(apiURL, dto);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            _client.DefaultRequestHeaders.Clear();
        }

        [Fact]
        public async Task Create_NameEmpty_ReturnsBadRequest()
        {
            await _fixture.ResetDatabaseAsync();
            var token = await _fixture.GetAuthTokenAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var dto = new CreateSectionDto
            {
                CourseId = Guid.Parse("f30ac0c2-1513-4803-b99a-7d56dd810a8e"),
                Name = ""
            };

            var response = await _client.PostAsJsonAsync(apiURL, dto);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            _client.DefaultRequestHeaders.Clear();
        }

        [Fact]
        public async Task Create_NameTooLong_ReturnsBadRequest()
        {
            await _fixture.ResetDatabaseAsync();
            var token = await _fixture.GetAuthTokenAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var dto = new CreateSectionDto
            {
                CourseId = Guid.Parse("f30ac0c2-1513-4803-b99a-7d56dd810a8e"),
                Name = new string('A', 201)
            };

            var response = await _client.PostAsJsonAsync(apiURL, dto);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            _client.DefaultRequestHeaders.Clear();
        }

        [Fact]
        public async Task Create_PreviousAndNextSame_ReturnsBadRequest() // Previous and Next point to the same section
        {
            await _fixture.ResetDatabaseAsync();
            var token = await _fixture.GetAuthTokenAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var mockId = Guid.NewGuid();
            var dto = new CreateSectionDto
            {
                CourseId = Guid.Parse("f30ac0c2-1513-4803-b99a-7d56dd810a8e"),
                Name = "Test Section",
                PreviousId = mockId,
                NextId = mockId
            };

            var response = await _client.PostAsJsonAsync(apiURL, dto);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            _client.DefaultRequestHeaders.Clear();
        }

        [Fact]
        public async Task Create_InvalidPreviousId_ReturnsBadRequest()
        {
            await _fixture.ResetDatabaseAsync();
            var token = await _fixture.GetAuthTokenAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var dto = new CreateSectionDto
            {
                CourseId = Guid.Parse("f30ac0c2-1513-4803-b99a-7d56dd810a8e"),
                Name = "Invalid Previous",
                PreviousId = Guid.Parse("f30ac0c2-1513-4803-b99a-7d56dd810a8f")
            };

            var response = await _client.PostAsJsonAsync(apiURL, dto);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            _client.DefaultRequestHeaders.Clear();
        }

        [Fact]
        public async Task Create_InvalidNextId_ReturnsBadRequest()
        {
            await _fixture.ResetDatabaseAsync();
            var token = await _fixture.GetAuthTokenAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var dto = new CreateSectionDto
            {
                CourseId = Guid.Parse("f30ac0c2-1513-4803-b99a-7d56dd810a8e"),
                Name = "Invalid Next",
                NextId = Guid.Parse("f30ac0c2-1513-4803-b99a-7d56dd810a8f")
            };

            var response = await _client.PostAsJsonAsync(apiURL, dto);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            _client.DefaultRequestHeaders.Clear();
        }

        [Fact]
        public async Task Create_PreviousNextNotAdjacent_ReturnsBadRequest()
        {
            await _fixture.ResetDatabaseAsync();
            var token = await _fixture.GetAuthTokenAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Assume sections were added with no linking
            var sectionId1 = Guid.Parse("f30ac0c2-1513-4803-b99a-7d56dd810a8e");
            var sectionId2 = Guid.Parse("46f9179f-0ebb-429d-be64-bff49c7f62f5");

            var dto = new CreateSectionDto
            {
                CourseId = Guid.Parse("45b55cd1-cd86-4b38-9eb4-d82276c347af"),
                Name = "Middle",
                PreviousId = sectionId1,
                NextId = sectionId2
            };

            var response = await _client.PostAsJsonAsync(apiURL, dto);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            _client.DefaultRequestHeaders.Clear();
        }

        [Fact]
        public async Task Create_UnauthorizedRequest_Returns401()
        {
            var dto = new CreateSectionDto
            {
                CourseId = Guid.NewGuid(),
                Name = "Unauthorized"
            };

            var response = await _client.PostAsJsonAsync(apiURL, dto);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }
}
