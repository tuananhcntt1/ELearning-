using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Application.DTOs;
using ELearningAPI.Application.DTOs.Tag;
using ELearningAPI.Application.Response;
using ELearningAPI.IntegrationTest.Fixtures;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.Tag
{
    [Collection("ReadOnly DB Collection")]
    public class GetAllTagsTagTests
    {
        private readonly HttpClient _client;
        private readonly TestSeededDatabaseFixture _fixture;

        public GetAllTagsTagTests(TestSeededDatabaseFixture fixture)
        {
            _fixture = fixture;
            _client = fixture.Client;
            _client.DefaultRequestHeaders.Clear();
            var token = _fixture.GetAdminAuthTokenAsync().GetAwaiter().GetResult();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        [Fact]
        public async Task SearchTags_NoFilters_ReturnsFirstPage()
        {
            var response = await _client.GetAsync("/api/admin/tags/search");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<PagedResult<TagAdminDto>>>();
            Assert.True(result!.IsSuccess);
            Assert.NotEmpty(result.Data.Items);
        }

        [Fact]
        public async Task SearchTags_BySearchTerm_ReturnsMatchingResults()
        {
            var searchTerm = "course"; // must match seeded tag name
            var response = await _client.GetAsync($"/api/admin/tags/search?SearchTerm={searchTerm}");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<PagedResult<TagAdminDto>>>();
            Assert.True(result!.IsSuccess);
            Assert.All(result.Data.Items, item => Assert.Contains(searchTerm, item.Name, StringComparison.OrdinalIgnoreCase));
        }

        [Fact]
        public async Task SearchTags_Pagination_ReturnsSecondPage()
        {
            var response = await _client.GetAsync("/api/admin/tags/search?CurrentPage=2&PageSize=2");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<PagedResult<TagAdminDto>>>();
            Assert.True(result!.IsSuccess);
            Assert.Equal(2, result.Data.Metadata.CurrentPage);
            Assert.True(result.Data.Items.Count <= 2);
        }
    }
}
