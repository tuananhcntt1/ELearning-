using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningUI.UnitTest.TestUtils;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using WebApp.ApiClients;
using WebApp.DTOs.LessonMaterial;
using WireMock.Server;

namespace ELearningUI.UnitTest.ApiClients
{
    [Collection("WireMock Collection")]
    public class ELearningApiClientLessonMaterialTests
    {
        private readonly HttpClient _httpClient;
        private readonly WireMockServer _server;
        private readonly ELearningApiClient _client;

        public ELearningApiClientLessonMaterialTests(WireMockFixture fixture)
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
        public async Task CreateLessonMaterialAsync_ShouldReturnMaterial()
        {
            // Arrange - simulate uploaded file
            var fileBytes = Encoding.UTF8.GetBytes("fake file content");
            var fileStream = new MemoryStream(fileBytes);
            var formFile = new FormFile(fileStream, 0, fileBytes.Length, "file", "Login-image.png")
            {
                Headers = new HeaderDictionary(),
                ContentType = "application/pdf"
            };

            var dto = new CreateLessonMaterialDto
            {
                LessonId = Guid.Parse("4ad8e456-0ed1-4227-8a40-bd67f4a9016b"),
                File = formFile
            };

            // Act
            var result = await _client.CreateLessonMaterialAsync(dto);

            // Assert
            result.Should().NotBeNull();
            result.LessonId.Should().Be(dto.LessonId);
            result.Title.Should().Be("Login-image.png"); // Assuming server uses file name as title
            result.FileUrl.Should().NotBeNullOrWhiteSpace();
        }

        [Fact]
        public async Task DeleteLessonMaterialAsync_ShouldSucceed()
        {
            var id = Guid.Parse("aaaa1111-aaaa-aaaa-aaaa-aaaaaaaaaaaa");

            var act = async () => await _client.DeleteLessonMaterialAsync(id);

            await act.Should().NotThrowAsync();
        }

    }
}
