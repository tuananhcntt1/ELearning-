using ELearningUI.UnitTest.TestUtils;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using WebApp.ApiClients;
using WebApp.DTOs.Category;
using WebApp.Exceptions.ApiClient;
using WireMock.Server;

namespace ELearningUI.UnitTest.ApiClients
{
    [TestCaseOrderer("ELearningUI.UnitTest.TestUtils.SequentialOrderer", "ELearningUI.UnitTest")]
    [Collection("WireMock Collection")]
    public class ELearningApiClientCategory
        {
        private readonly HttpClient _httpClient;
        private readonly WireMockServer _server;
        private readonly ELearningApiClient _client;

        public ELearningApiClientCategory(WireMockFixture fixture)
        {
            _server = fixture.Server;
            _httpClient = new HttpClient { BaseAddress = new Uri(_server.Url!) };

            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string>
                {
                    { "Api:Mock:Enable", "true" },
                    { "Api:Mock:Port", "1025" }
                })
                .Build();

            _client = new ELearningApiClient(_httpClient, config);
        }


        #region Category GetCategoryList
        [Fact]
        public async Task Test1_GetCategoryList_WhenSuccess_ReturnsData()
        {
            var result = await _client.GetCategoryList();

            Assert.NotNull(result);
            Assert.NotEmpty(result);
        }

        [Fact]
        public async Task Test2_GetCategoryList_WhenEmpty_ReturnsEmpty()
        {
            var result = await _client.GetCategoryList();

            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public async Task Test3_GetCategoryList_WhenNullData_Throws()
        {
            var ex = await Assert.ThrowsAsync<ApiResponseBodyException>(() => _client.GetCategoryList());

            Assert.Equal("Response body has problems. Result data in response is null.", ex.Message);
        }

        [Fact]
        public async Task Test4_GetCategoryList_WhenInternalServerError_Throws()
        {
            // Assume WireMock scenario is at "Null" and this triggers 500 on next request
            var ex = await Assert.ThrowsAsync<ApiHttpException>(() => _client.GetCategoryList());

            Assert.Equal(HttpStatusCode.InternalServerError, ex.StatusCode);
        }
        #endregion

        #region Get
        [Fact]
        public async Task Test5_GetCategoryById_ShouldReturnCategory_WhenResponseIs200()
        {
            // Arrange
            var categoryId = Guid.Parse("00000000-0000-0000-0000-000000000001");

            // Act
            var result = await _client.GetCategoryById(categoryId);

            // Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(categoryId);
            result.Name.Should().Be("Development");
        }

        [Fact]
        public async Task Test6_GetCategoryBySlug_ShouldReturnCategory_WhenResponseIs200()
        {
            // Act
            var result = await _client.GetCategoryBySlug("development");

            // Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(Guid.Parse("00000000-0000-0000-0000-000000000001"));
            result.Name.Should().Be("Development");
        }

        [Fact]
        public async Task Test7_CreateCategory_ShouldReturnNewCategoryId_WhenResponseIs201()
        {
            // Arrange
            var createDto = new CreateCategoryDto
            {
                Name = "New Category"
            };

            // Act
            var result = await _client.CreateCategory(createDto);

            // Assert
            result.Should().Be(Guid.Parse("00000000-0000-0000-0000-00000000abcd"));
        }

        [Fact]
        public async Task Test8_UpdateCategory_ShouldSucceed_WhenResponseIs200()
        {
            // Arrange
            var categoryId = Guid.Parse("00000000-0000-0000-0000-00000000abcd");
            var updateDto = new UpdateCategoryDto
            {
                Name = "Updated Name"
            };

            // Act
            Func<Task> act = async () => await _client.UpdateCategory(categoryId, updateDto);

            // Assert
            await act.Should().NotThrowAsync();
        }

        [Fact]
        public async Task Test9_DeleteCategory_ShouldSucceed_WhenResponseIs200()
        {
            // Arrange
            var categoryId = Guid.Parse("00000000-0000-0000-0000-00000000abcd");

            // Act
            Func<Task> act = async () => await _client.DeleteCategory(categoryId);

            // Assert
            await act.Should().NotThrowAsync();
        }


        #endregion
    }
}
