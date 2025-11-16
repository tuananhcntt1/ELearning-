using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningUI.UnitTest.TestUtils;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using WebApp.ApiClients;
using WebApp.DTOs.Tag;
using WireMock.Server;

namespace ELearningUI.UnitTest.ApiClients
{
    [Collection("WireMock Collection")]
    public class ELearningApiClientTagTests
    {
        private readonly HttpClient _httpClient;
        private readonly WireMockServer _server;
        private readonly ELearningApiClient _client;

        public ELearningApiClientTagTests(WireMockFixture fixture)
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

        [Fact]
        public async Task GetTagList_ShouldReturnListOfTags_WhenMockedJsonIsReturned()
        {
            // Act
            var result = await _client.GetTagList();

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(2);
            result[0].Name.Should().Be("C#");
            result[1].Name.Should().Be("ASP.NET");
        }

        [Fact]
        public async Task GetTagByIdAsync_ShouldReturnTag()
        {
            var id = Guid.Parse("f36b43b2-64d3-45e1-b4f5-d89e58a04295");

            var result = await _client.GetTagByIdAsync(id);

            result.Should().NotBeNull();
            result.Id.Should().Be(id);
            result.Name.Should().Be("C#");
        }

        [Fact]
        public async Task CreateTagAsync_ShouldReturnNewId()
        {
            var createDto = new CreateTagDto
            {
                Name = "New Tag"
            };

            var result = await _client.CreateTagAsync(createDto);

            result.Should().Be(Guid.Parse("ab7b43e4-4e25-4d1e-b3fc-4465ce7124b2"));
        }

        [Fact]
        public async Task UpdateTagAsync_ShouldSucceed()
        {
            var id = Guid.Parse("f36b43b2-64d3-45e1-b4f5-d89e58a04295");

            var updateDto = new UpdateTagDto
            {
                Id = "f36b43b2-64d3-45e1-b4f5-d89e58a04295",
                Name = "Updated Tag"
            };

            var act = async () => await _client.UpdateTagAsync(id, updateDto);

            await act.Should().NotThrowAsync();
        }
        [Fact]
        public async Task DeleteTagAsync_ShouldReturnTrue()
        {
            var id = Guid.Parse("f36b43b2-64d3-45e1-b4f5-d89e58a04295");

            var result = await _client.DeleteTagAsync(id);

            result.Should().BeTrue();
        }

    }
}
