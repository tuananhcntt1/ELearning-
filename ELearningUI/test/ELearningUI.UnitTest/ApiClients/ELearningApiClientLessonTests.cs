using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningUI.UnitTest.TestUtils;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using WebApp.ApiClients;
using WebApp.DTOs.Lesson;
using WireMock.Server;

namespace ELearningUI.UnitTest.ApiClients
{
    [Collection("WireMock Collection")]
    public class ELearningApiClientLessonTests
    {
        private readonly HttpClient _httpClient;
        private readonly WireMockServer _server;
        private readonly ELearningApiClient _client;

        public ELearningApiClientLessonTests(WireMockFixture fixture)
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
        public async Task GetLessonById_ShouldReturnLesson()
        {
            var lessonId = Guid.Parse("11111111-1111-1111-1111-111111111111");

            var result = await _client.GetLessonById(lessonId);

            result.Should().NotBeNull();
            result.Id.Should().Be(lessonId);
            result.Title.Should().Be("Intro to C#");
        }
        [Fact]
        public async Task UserCompleteLesson_ShouldReturn1()
        {
            var lessonId = Guid.Parse("00000000-0000-0000-0000-000000000001");

            var result = await _client.UserCompleteLesson(lessonId);

            result.Should().Be(1);
        }
        [Fact]
        public async Task CreateLessonAsync_ShouldReturnLesson()
        {
            var createDto = new CreateLessonDto
            {
                SectionId = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Title = "New Lesson",
                Description = "This is a new lesson.",
                VideoUrl = "https://example.com/videos/new-lesson.mp4",
                Content = "<p>Lesson content here.</p>",
                PreviousId = null,
                NextId = null,
                DurationInMinutes = 10
            };

            var result = await _client.CreateLessonAsync(createDto);

            result.Should().NotBeNull();
            result.Title.Should().Be("New Lesson");
            result.Slug.Should().Be("new-lesson"); // assuming slug is generated on server
        }

        [Fact]
        public async Task UpdateLessonAsync_ShouldReturnUpdatedLesson()
        {
            var lessonId = Guid.Parse("99999999-9999-9999-9999-999999999999");

            var updateDto = new UpdateLessonDto
            {
                Id = lessonId,
                SectionId = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Title = "Updated Lesson",
                Slug = "updated-lesson",
                Description = "Updated description",
                VideoUrl = "https://example.com/videos/updated-lesson.mp4",
                Content = "<p>Updated content.</p>",
                PreviousId = null,
                NextId = null,
                DurationInMinutes = 12
            };

            var result = await _client.UpdateLessonAsync(lessonId, updateDto);

            result.Should().NotBeNull();
            result.Title.Should().Be("Updated Lesson");
            result.Slug.Should().Be("updated-lesson");
        }


        [Fact]
        public async Task DeleteLessonAsync_ShouldSucceed()
        {
            var lessonId = Guid.NewGuid();

            var act = async () => await _client.DeleteLessonAsync(lessonId);

            await act.Should().NotThrowAsync();
        }

    }
}
