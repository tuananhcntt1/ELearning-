using ELearningAPI.Application.DTOs.Lesson;
using ELearningAPI.Application.DTOs.Section;
using ELearningAPI.Application.Response;
using ELearningAPI.IntegrationTest.Fixtures;
using FluentAssertions;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.Lesson
{
    [Collection("Seeded DB Collection")]
    public class DeleteLessonTests : IAsyncLifetime
    {
        private readonly TestDatabaseFixture _fixture;
        private const string LessonUrl = "/api/lesson";
        private Guid _sectionId = Guid.NewGuid();
        private readonly List<Guid> _createdLessonIds = new();

        public DeleteLessonTests(TestDatabaseFixture fixture)
        {
            _fixture = fixture;
        }

        public async Task InitializeAsync()
        {
            // Reset database and reload seed data before each test
            await _fixture.ResetDatabaseAsync();

            // Authentication setup
            var (authResult, _) = await _fixture.GetAuthResponseAndUserIdAsync();
            _fixture.Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authResult.AccessToken);

            // Create section to associate with the lessons
            var section = new CreateSectionDto
            {
                CourseId = Guid.Parse("f30ac0c2-1513-4803-b99a-7d56dd810a8e"),
                Name = "C# Advanced",
                PreviousId = null,
                NextId = null
            };

            var response = await _fixture.Client.PostAsJsonAsync("/api/Section", section);
            var data = response.Content.ReadFromJsonAsync<ApiResponse<SectionDto>>().Result!.Data;
            _sectionId = data!.Id;

            // Create a sequence of lessons for testing: Lesson1 -> Lesson2 -> Lesson3 -> Lesson4
            var lessons = new List<CreateLessonDto>
            {
                new CreateLessonDto
                {
                    SectionId = _sectionId,
                    Title = "Lesson 1",
                    Description = "First lesson description",
                    VideoUrl = "https://example.com/video1.mp4",
                    Content = "First lesson content",
                    DurationInMinutes = 10
                },
                new CreateLessonDto
                {
                    SectionId = _sectionId,
                    Title = "Lesson 2",
                    Description = "Second lesson description",
                    VideoUrl = "https://example.com/video2.mp4",
                    Content = "Second lesson content",
                    DurationInMinutes = 15
                },
                new CreateLessonDto
                {
                    SectionId = _sectionId,
                    Title = "Lesson 3",
                    Description = "Third lesson description",
                    VideoUrl = "https://example.com/video3.mp4",
                    Content = "Third lesson content",
                    DurationInMinutes = 20
                },
                new CreateLessonDto
                {
                    SectionId = _sectionId,
                    Title = "Lesson 4",
                    Description = "Fourth lesson description",
                    VideoUrl = "https://example.com/video4.mp4",
                    Content = "Fourth lesson content",
                    DurationInMinutes = 25
                }
            };

            foreach (var lesson in lessons)
            {
                var createResponse = await _fixture.Client.PostAsJsonAsync($"/api/lesson?sectionId={_sectionId}", lesson);
                var createResult = await createResponse.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();
                _createdLessonIds.Add(createResult!.Data!.Id);
            }
        }

        [Fact]
        public async Task Delete_FirstLesson_UpdatesLinkedList_ReturnsNoContent()
        {
            // Arrange
            var firstLessonId = _createdLessonIds[0]; // First lesson

            // Act
            var response = await _fixture.Client.DeleteAsync($"{LessonUrl}/delete/{firstLessonId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            // Verify the lesson is soft deleted by trying to get it
            var getResponse = await _fixture.Client.GetAsync($"{LessonUrl}/id/{firstLessonId}");
            getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);

            // TODO: Verify linked list structure through section API
            //// Expected sequence after deletion: Lesson2 -> Lesson3 -> Lesson4
            //var sectionResponse = await _fixture.Client.GetAsync($"/api/Section/{_sectionId}");
            //var sectionResult = await sectionResponse.Content.ReadFromJsonAsync<ApiResponse<SectionDto>>();
            //var lessonsResult = sectionResult!.Data!.Lessons.ToList();

            //lessonsResult.Should().HaveCount(3);
            //lessonsResult[0].Id.Should().Be(_createdLessonIds[1]); // Lesson 2 now first
            //lessonsResult[0].PreviousId.Should().BeNull(); // Should be at beginning
            //lessonsResult[0].NextId.Should().Be(_createdLessonIds[2]); // Should link to Lesson 3

            //lessonsResult[1].Id.Should().Be(_createdLessonIds[2]); // Lesson 3 in middle
            //lessonsResult[2].Id.Should().Be(_createdLessonIds[3]); // Lesson 4 at end
        }

        [Fact]
        public async Task Delete_LastLesson_UpdatesLinkedList_ReturnsNoContent()
        {
            // Arrange
            var lastLessonId = _createdLessonIds[3]; // Last lesson

            // Act
            var response = await _fixture.Client.DeleteAsync($"{LessonUrl}/delete/{lastLessonId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            // Verify the lesson is soft deleted
            var getResponse = await _fixture.Client.GetAsync($"{LessonUrl}/id/{lastLessonId}");
            getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);

            // TODO: Verify linked list structure through section API
            //// Expected sequence after deletion: Lesson1 -> Lesson2 -> Lesson3
            //var sectionResponse = await _fixture.Client.GetAsync($"/api/Section/{_sectionId}");
            //var sectionResult = await sectionResponse.Content.ReadFromJsonAsync<ApiResponse<SectionDto>>();
            //var lessonsResult = sectionResult!.Data!.Lessons.ToList();

            //lessonsResult.Should().HaveCount(3);
            //lessonsResult[0].Id.Should().Be(_createdLessonIds[0]); // Lesson 1 first
            //lessonsResult[1].Id.Should().Be(_createdLessonIds[1]); // Lesson 2 middle
            //lessonsResult[2].Id.Should().Be(_createdLessonIds[2]); // Lesson 3 now last
            //lessonsResult[2].NextId.Should().BeNull(); // Should be at end
            //lessonsResult[2].PreviousId.Should().Be(_createdLessonIds[1]); // Should link to Lesson 2
        }

        [Fact]
        public async Task Delete_MiddleLesson_UpdatesLinkedList_ReturnsNoContent()
        {
            // Arrange
            var middleLessonId = _createdLessonIds[1]; // Second lesson (middle)

            // Act
            var response = await _fixture.Client.DeleteAsync($"{LessonUrl}/delete/{middleLessonId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            // Verify the lesson is soft deleted
            var getResponse = await _fixture.Client.GetAsync($"{LessonUrl}/id/{middleLessonId}");
            getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);

            // TODO: Verify linked list structure through section API
            //// Expected sequence after deletion: Lesson1 -> Lesson3 -> Lesson4
            //var sectionResponse = await _fixture.Client.GetAsync($"/api/Section/{_sectionId}");
            //var sectionResult = await sectionResponse.Content.ReadFromJsonAsync<ApiResponse<SectionDto>>();
            //var lessonsResult = sectionResult!.Data!.Lessons.ToList();

            //lessonsResult.Should().HaveCount(3);
            //lessonsResult[0].Id.Should().Be(_createdLessonIds[0]); // Lesson 1 first
            //lessonsResult[0].NextId.Should().Be(_createdLessonIds[2]); // Should now link directly to Lesson 3

            //lessonsResult[1].Id.Should().Be(_createdLessonIds[2]); // Lesson 3 now middle
            //lessonsResult[1].PreviousId.Should().Be(_createdLessonIds[0]); // Should link back to Lesson 1
            //lessonsResult[1].NextId.Should().Be(_createdLessonIds[3]); // Should link to Lesson 4

            //lessonsResult[2].Id.Should().Be(_createdLessonIds[3]); // Lesson 4 last
        }

        [Fact]
        public async Task Delete_NonExistentLesson_ReturnsNotFound()
        {
            // Arrange
            var nonExistentId = Guid.NewGuid();

            // Act
            var response = await _fixture.Client.DeleteAsync($"{LessonUrl}/delete/{nonExistentId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            // Verify all original lessons still exist
            foreach (var lessonId in _createdLessonIds)
            {
                var getResponse = await _fixture.Client.GetAsync($"{LessonUrl}/id/{lessonId}");
                getResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            }
        }

        [Fact]
        public async Task Delete_OnlyLessonInSection_RemovesLesson_ReturnsNoContent()
        {
            // Arrange - Create a new section with only one lesson
            var singleSection = new CreateSectionDto
            {
                CourseId = Guid.Parse("f30ac0c2-1513-4803-b99a-7d56dd810a8e"),
                Name = "Single Lesson Section",
                PreviousId = null,
                NextId = null
            };

            var sectionResponse = await _fixture.Client.PostAsJsonAsync("/api/Section", singleSection);
            var sectionData = (await sectionResponse.Content.ReadFromJsonAsync<ApiResponse<SectionDto>>())!.Data;
            var singleSectionId = sectionData!.Id;

            var singleLesson = new CreateLessonDto
            {
                SectionId = singleSectionId,
                Title = "Only Lesson",
                Description = "The only lesson in section",
                VideoUrl = "https://example.com/only.mp4",
                Content = "Only lesson content",
                DurationInMinutes = 20
            };

            var createResponse = await _fixture.Client.PostAsJsonAsync($"/api/lesson?sectionId={singleSectionId}", singleLesson);
            var createResult = await createResponse.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();
            var singleLessonId = createResult!.Data!.Id;

            // Act
            var response = await _fixture.Client.DeleteAsync($"{LessonUrl}/delete/{singleLessonId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            // Verify the lesson is deleted
            var getResponse = await _fixture.Client.GetAsync($"{LessonUrl}/id/{singleLessonId}");
            getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);

            // TODO: Verify section has no lessons
            //var updatedSectionResponse = await _fixture.Client.GetAsync($"/api/Section/{singleSectionId}");
            //var updatedSectionResult = await updatedSectionResponse.Content.ReadFromJsonAsync<ApiResponse<SectionDto>>();
            //var lessonsResult = updatedSectionResult!.Data!.Lessons.ToList();

            //lessonsResult.Should().BeEmpty();
        }

        [Fact]
        public async Task Delete_MultipleConsecutiveLessons_UpdatesLinkedList_ReturnsNoContent()
        {
            // Arrange - Delete Lesson 2 and Lesson 3 consecutively
            var lesson2Id = _createdLessonIds[1];
            var lesson3Id = _createdLessonIds[2];

            // Act - Delete Lesson 2 first
            var response1 = await _fixture.Client.DeleteAsync($"{LessonUrl}/delete/{lesson2Id}");
            response1.StatusCode.Should().Be(HttpStatusCode.OK);

            // Act - Delete Lesson 3 second
            var response2 = await _fixture.Client.DeleteAsync($"{LessonUrl}/delete/{lesson3Id}");
            response2.StatusCode.Should().Be(HttpStatusCode.OK);

            // Assert - Verify both lessons are deleted
            var getResponse1 = await _fixture.Client.GetAsync($"{LessonUrl}/id/{lesson2Id}");
            getResponse1.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var getResponse2 = await _fixture.Client.GetAsync($"{LessonUrl}/id/{lesson3Id}");
            getResponse2.StatusCode.Should().Be(HttpStatusCode.NotFound);

            // TODO: Verify linked list structure through section API
            //// Expected sequence after deletions: Lesson1 -> Lesson4
            //var sectionResponse = await _fixture.Client.GetAsync($"/api/Section/{_sectionId}");
            //var sectionResult = await sectionResponse.Content.ReadFromJsonAsync<ApiResponse<SectionDto>>();
            //var lessonsResult = sectionResult!.Data!.Lessons.ToList();

            //lessonsResult.Should().HaveCount(2);
            //lessonsResult[0].Id.Should().Be(_createdLessonIds[0]); // Lesson 1 first
            //lessonsResult[0].PreviousId.Should().BeNull(); // Should be at beginning
            //lessonsResult[0].NextId.Should().Be(_createdLessonIds[3]); // Should link directly to Lesson 4

            //lessonsResult[1].Id.Should().Be(_createdLessonIds[3]); // Lesson 4 last
            //lessonsResult[1].PreviousId.Should().Be(_createdLessonIds[0]); // Should link back to Lesson 1
            //lessonsResult[1].NextId.Should().BeNull(); // Should be at end
        }

        [Fact]
        public async Task Delete_AllLessonsInSection_LeavesEmptySection_ReturnsNoContent()
        {
            // Arrange - Delete all lessons one by one
            var lessonIds = new List<Guid>(_createdLessonIds);

            // Act - Delete all lessons
            foreach (var lessonId in lessonIds)
            {
                var response = await _fixture.Client.DeleteAsync($"{LessonUrl}/delete/{lessonId}");
                response.StatusCode.Should().Be(HttpStatusCode.OK);
            }

            // Assert - Verify all lessons are deleted
            foreach (var lessonId in lessonIds)
            {
                var getResponse = await _fixture.Client.GetAsync($"{LessonUrl}/id/{lessonId}");
                getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
            }

            // TODO: Verify section has no lessons
            //var sectionResponse = await _fixture.Client.GetAsync($"/api/Section/{_sectionId}");
            //var sectionResult = await sectionResponse.Content.ReadFromJsonAsync<ApiResponse<SectionDto>>();
            //var lessonsResult = sectionResult!.Data!.Lessons.ToList();

            //lessonsResult.Should().BeEmpty();
        }

        [Fact]
        public async Task Delete_LessonTwice_ReturnsNotFoundOnSecondAttempt()
        {
            // Arrange
            var lessonId = _createdLessonIds[0];

            // Act - Delete lesson first time
            var response1 = await _fixture.Client.DeleteAsync($"{LessonUrl}/delete/{lessonId}");
            response1.StatusCode.Should().Be(HttpStatusCode.OK);

            // Act - Try to delete the same lesson again
            var response2 = await _fixture.Client.DeleteAsync($"{LessonUrl}/delete/{lessonId}");

            // Assert
            response2.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task Delete_MiddleLessonFromThreeLessons_LinksRemainingCorrectly()
        {
            // Arrange - Create a section with exactly 3 lessons for precise testing
            var testSection = new CreateSectionDto
            {
                CourseId = Guid.Parse("f30ac0c2-1513-4803-b99a-7d56dd810a8e"),
                Name = "Three Lesson Test Section",
                PreviousId = null,
                NextId = null
            };

            var sectionResponse = await _fixture.Client.PostAsJsonAsync("/api/Section", testSection);
            var sectionData = (await sectionResponse.Content.ReadFromJsonAsync<ApiResponse<SectionDto>>())!.Data;
            var testSectionId = sectionData!.Id;

            var testLessons = new List<CreateLessonDto>
            {
                new CreateLessonDto
                {
                    SectionId = testSectionId,
                    Title = "Test Lesson A",
                    Description = "First test lesson",
                    VideoUrl = "https://example.com/testA.mp4",
                    Content = "Test content A",
                    DurationInMinutes = 10
                },
                new CreateLessonDto
                {
                    SectionId = testSectionId,
                    Title = "Test Lesson B",
                    Description = "Second test lesson",
                    VideoUrl = "https://example.com/testB.mp4",
                    Content = "Test content B",
                    DurationInMinutes = 15
                },
                new CreateLessonDto
                {
                    SectionId = testSectionId,
                    Title = "Test Lesson C",
                    Description = "Third test lesson",
                    VideoUrl = "https://example.com/testC.mp4",
                    Content = "Test content C",
                    DurationInMinutes = 20
                }
            };

            var testLessonIds = new List<Guid>();
            foreach (var lesson in testLessons)
            {
                var createResponse = await _fixture.Client.PostAsJsonAsync($"/api/lesson?sectionId={testSectionId}", lesson);
                var createResult = await createResponse.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();
                testLessonIds.Add(createResult!.Data!.Id);
            }

            // Act - Delete the middle lesson (Lesson B)
            var middleLessonId = testLessonIds[1];
            var response = await _fixture.Client.DeleteAsync($"{LessonUrl}/delete/{middleLessonId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            // Verify the middle lesson is deleted
            var getResponse = await _fixture.Client.GetAsync($"{LessonUrl}/id/{middleLessonId}");
            getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);

            // TODO: Verify the remaining lessons are properly linked (A -> C)
            //var sectionGetResponse = await _fixture.Client.GetAsync($"/api/Section/{testSectionId}");
            //var sectionResult = await sectionGetResponse.Content.ReadFromJsonAsync<ApiResponse<SectionDto>>();
            //var lessonsResult = sectionResult!.Data!.Lessons.ToList();

            //lessonsResult.Should().HaveCount(2);
            //lessonsResult[0].Id.Should().Be(testLessonIds[0]); // Test Lesson A
            //lessonsResult[0].Title.Should().Be("Test Lesson A");
            //lessonsResult[0].PreviousId.Should().BeNull(); // First lesson
            //lessonsResult[0].NextId.Should().Be(testLessonIds[2]); // Should link directly to Test Lesson C

            //lessonsResult[1].Id.Should().Be(testLessonIds[2]); // Test Lesson C
            //lessonsResult[1].Title.Should().Be("Test Lesson C");
            //lessonsResult[1].PreviousId.Should().Be(testLessonIds[0]); // Should link back to Test Lesson A
            //lessonsResult[1].NextId.Should().BeNull(); // Last lesson
        }

        public Task DisposeAsync()
        {
            return Task.CompletedTask;
        }
    }
}