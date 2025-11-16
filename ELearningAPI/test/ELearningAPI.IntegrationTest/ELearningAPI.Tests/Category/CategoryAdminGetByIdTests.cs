using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Application.DTOs.Category;
using ELearningAPI.Application.Response;
using ELearningAPI.Domain.Entities;
using ELearningAPI.IntegrationTest.Fixtures;
using FluentAssertions;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.Category
{
    [Collection("ReadOnly DB Collection")]
    public class CategoryAdminGetByIdTests
    {
        private readonly HttpClient _client;
        private readonly TestSeededDatabaseFixture _fixture;
        private readonly string _categoryUrl = "/api/admin/categories/";
        public CategoryAdminGetByIdTests(TestSeededDatabaseFixture fixture)
        {
            _fixture = fixture;
            _client = fixture.Client;
            var token = _fixture.GetAdminAuthTokenAsync().GetAwaiter().GetResult();
            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }
        [Fact]
        public async Task GetCategoryById_WhenCategoryExists_ReturnsOkWithData()
        {
            // Arrange
            var categoryId = "37ecf9ff-4879-45a1-afe8-8118f2db4a92";

            // Act
            var response = await _client.GetAsync(_categoryUrl + $"{categoryId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<CategoryAdminDto>>();

            apiResponse.Should().NotBeNull();
            apiResponse!.Data.Should().NotBeNull();
            apiResponse.Data!.Id.Should().Be(categoryId);
            apiResponse.Data.Name.Should().Be("Web Development");
            //apiResponse.Data.CreatedByName.Should().Be("Test Admin");
        }

        [Fact]
        public async Task GetCategoryById_WhenCategoryDoesNotExist_ReturnsNotFound()
        {
            // Act
            var response = await _client.GetAsync(_categoryUrl + $"{Guid.NewGuid()}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var errorResponse = await response.Content.ReadFromJsonAsync<ApiResponse>();

            errorResponse.Should().NotBeNull();
            errorResponse!.IsSuccess.Should().BeFalse();
        }
    }
}
