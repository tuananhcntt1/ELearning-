using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningUI.UnitTest.TestUtils;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using WebApp.ApiClients;
using WebApp.DTOs.Section;
using WebApp.Exceptions.ApiClient;
using WireMock.Server;

namespace ELearningUI.UnitTest.ApiClients
{
    [TestCaseOrderer("ELearningUI.UnitTest.TestUtils.SequentialOrderer", "ELearningUI.UnitTest")]
    [Collection("WireMock Collection")]
    public class ELearningApiClientSectionTests
    {
        private readonly HttpClient _httpClient;
        private readonly WireMockServer _server;
        private readonly ELearningApiClient _client;

        public ELearningApiClientSectionTests(WireMockFixture fixture)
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

        #region getSection
        [Fact]
        public async Task GetSectionByIdAsync_ReturnsExpectedSection()
        {
            // Arrange
            var sectionId = Guid.Parse("00000000-0000-0000-0000-000000000001");

            // Act
            var result = await _client.GetSectionByIdAsync(sectionId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(sectionId, result.Id);
            Assert.Equal("Intro to Testing", result.Name);
        }

        [Fact]
        public async Task GetSectionByIdAsync_ShouldThrowApiResponseBodyException_WhenIsSuccessFalse()
        {
            // Arrange
            var sectionId = Guid.Parse("00000000-0000-0000-0000-000000000002");

            // Act
            Func<Task> act = async () => await _client.GetSectionByIdAsync(sectionId);

            // Assert
            await act.Should()
                .ThrowAsync<ApiResponseBodyException>()
                .WithMessage("Response body has problems. Validation failed");
        }

        [Fact]
        public async Task GetSectionByIdAsync_ShouldThrowApiResponseBodyException_WhenDataIsNull()
        {
            // Arrange
            var sectionId = Guid.Parse("00000000-0000-0000-0000-000000000003");

            // Act
            Func<Task> act = async () => await _client.GetSectionByIdAsync(sectionId);

            // Assert
            await act.Should()
                .ThrowAsync<ApiResponseBodyException>()
                .WithMessage("Response body has problems. Validation failed");
        }

        [Fact]
        public async Task GetSectionByIdAsync_ShouldThrowApiResponseBodyException_WhenResponseIsNotJson()
        {
            // Arrange
            var sectionId = Guid.Parse("00000000-0000-0000-0000-000000000004");

            // Act
            Func<Task> act = async () => await _client.GetSectionByIdAsync(sectionId);

            // Assert
            await act.Should()
                .ThrowAsync<ApiResponseBodyException>()
                .WithMessage("*Response body is not in JSON.*");
        }

        #endregion

        #region CUD
        [Fact]
        public async Task CreateSectionAsync_ShouldSucceed_WhenResponseIs200()
        {
            // Arrange
            var dto = new CreateSectionDto
            {
                Name = "New Section",
                CourseId = Guid.NewGuid(),
                PreviousId = null,
                NextId = null,
            };

            // Act
            Func<Task> act = async () => await _client.CreateSectionAsync(dto);

            // Assert
            await act.Should().NotThrowAsync();
        }

        [Fact]
        public async Task UpdateSectionAsync_ShouldSucceed_WhenResponseIs200()
        {
            // Arrange
            var sectionId = Guid.Parse("00000000-0000-0000-0000-000000000010");
            var dto = new UpdateSectionDto
            {
                Name = "Updated Title",
                Id = Guid.NewGuid(),
                CourseId = Guid.NewGuid(),
                PreviousId = null,
                NextId = null
            };

            // Act
            Func<Task> act = async () => await _client.UpdateSectionAsync(sectionId, dto);

            // Assert
            await act.Should().NotThrowAsync();
        }

        [Fact]
        public async Task DeleteSectionAsync_ShouldSucceed_WhenResponseIs200()
        {
            // Arrange
            var sectionId = Guid.Parse("00000000-0000-0000-0000-000000000011");

            // Act
            Func<Task> act = async () => await _client.DeleteSectionAsync(sectionId);

            // Assert
            await act.Should().NotThrowAsync();
        }


        #endregion
    }
}
