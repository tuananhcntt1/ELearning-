using ELearningAPI.Application.DTOs.Lesson;
using ELearningAPI.Application.DTOs.Section;
using ELearningAPI.Application.Response;
using ELearningAPI.Domain.Entities;
using ELearningAPI.IntegrationTest.Fixtures;
using FluentAssertions;
using FluentAssertions.Execution;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.Lesson
{
    [Collection("Seeded DB Collection")]
    public class CreateLessonTests : IAsyncLifetime
    {
        private readonly TestDatabaseFixture _fixture;
        private const string LessonUrl = "/api/lesson";
        private Guid _sectionId = Guid.NewGuid();

        public CreateLessonTests(TestDatabaseFixture fixture)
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

            // Create section to associate with the lesson
            var section = new CreateSectionDto
            {
                CourseId = Guid.Parse("f30ac0c2-1513-4803-b99a-7d56dd810a8e"),
                Name = "C#",
                PreviousId = null,
                NextId = null
            };

            // Act
            var response = await _fixture.Client.PostAsJsonAsync("/api/Section", section);
            var data = response.Content.ReadFromJsonAsync<ApiResponse<SectionDto>>().Result!.Data;
            _sectionId = data!.Id;
        }

        [Fact]
        public async Task Create_ValidLesson_ReturnsCreatedLesson()
        {
            // Arrange
            var lesson = new CreateLessonDto
            {
                SectionId = _sectionId,
                Title = "New Lesson",
                Description = "This is a new lesson for testing purposes.",
                VideoUrl = "https://example.com/video.mp4",
                Content = "This is the content of the new lesson.",
                DurationInMinutes = 30,
            };

            // Act
            var response = await _fixture.Client.PostAsJsonAsync($"{LessonUrl}?sectionId={_sectionId}", lesson);

            // Assert
            var result = await response.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();

            response.StatusCode.Should().Be(HttpStatusCode.Created);

            result!.IsSuccess.Should().BeTrue();
            result.Data.Should().BeEquivalentTo(lesson);
            result.Message.Should().Be("Lesson created successfully.");
        }

        [Fact]
        public async Task Create_EmptyTitle_ReturnsBadRequest()
        {
            // Arrange
            var lesson = new CreateLessonDto
            {
                SectionId = _sectionId,
                Title = string.Empty,
                Description = "This is a new lesson for testing purposes.",
                VideoUrl = "https://example.com/video.mp4",
                Content = "This is the content of the new lesson.",
                DurationInMinutes = 30,
            };

            // Act
            var response = await _fixture.Client.PostAsJsonAsync($"{LessonUrl}?sectionId={_sectionId}", lesson);

            // Assert
            var result = await response.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            result!.IsSuccess.Should().BeFalse();
            result.Data.Should().BeNull();
        }

        [Fact]
        public async Task Create_InvaliLessonId_ReturnsBadRequest()
        {
            // Arrange
            var lesson = new CreateLessonDto
            {
                SectionId = Guid.NewGuid(), // Non-existent section ID
                Title = "New Lesson",
                Description = "This is a new lesson for testing purposes.",
                VideoUrl = "https://example.com/video.mp4",
                Content = "This is the content of the new lesson.",
                DurationInMinutes = 30,
            };

            // Act
            var response = await _fixture.Client.PostAsJsonAsync($"{LessonUrl}?sectionId={_sectionId}", lesson);

            // Assert
            var result = await response.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            result!.IsSuccess.Should().BeFalse();
            result.Data.Should().BeNull();
        }

        // Bổ sung các test case sau vào class CreateLessonTests

        [Fact]
        public async Task Create_FirstLessonInSection_SetsNoPreviousAndNext()
        {
            // Arrange
            var lesson = new CreateLessonDto
            {
                SectionId = _sectionId,
                Title = "First Lesson",
                Description = "This is the first lesson in the section.",
                VideoUrl = "https://example.com/video.mp4",
                Content = "First lesson content.",
                DurationInMinutes = 15,
                PreviousId = null,
                NextId = null
            };

            // Act
            var response = await _fixture.Client.PostAsJsonAsync($"{LessonUrl}?sectionId={_sectionId}", lesson);

            // Assert
            var result = await response.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();

            response.StatusCode.Should().Be(HttpStatusCode.Created);
            result!.IsSuccess.Should().BeTrue();
            result.Data!.PreviousId.Should().BeNull();
            result.Data.NextId.Should().BeNull();
            result.Message.Should().Be("Lesson created successfully.");

            //// Verify through section API
            //var sectionResponse = await _fixture.Client.GetAsync($"/api/Section/{_sectionId}");
            //var sectionResult = await sectionResponse.Content.ReadFromJsonAsync<ApiResponse<SectionDto>>();
            //var lessonsResult = sectionResult!.Data!.Lessons.ToList();

            //lessonsResult.Should().HaveCount(1);
            //lessonsResult[0].Id.Should().Be(result.Data.Id);
            //lessonsResult[0].Title.Should().Be("First Lesson");
        }

        [Fact]
        public async Task Create_SecondLessonWithoutLinks_AutoLinksToFirstLesson()
        {
            // Arrange - Create first lesson
            var firstLesson = new CreateLessonDto
            {
                SectionId = _sectionId,
                Title = "First Lesson",
                Description = "First lesson description.",
                VideoUrl = "https://example.com/video1.mp4",
                Content = "First lesson content.",
                DurationInMinutes = 15,
                PreviousId = null,
                NextId = null
            };

            var firstResponse = await _fixture.Client.PostAsJsonAsync($"{LessonUrl}?sectionId={_sectionId}", firstLesson);
            var firstResult = await firstResponse.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();
            var firstLessonId = firstResult!.Data!.Id;

            // Create second lesson without specifying Previous/Next (should auto-link to end)
            var secondLesson = new CreateLessonDto
            {
                SectionId = _sectionId,
                Title = "Second Lesson",
                Description = "Second lesson description.",
                VideoUrl = "https://example.com/video2.mp4",
                Content = "Second lesson content.",
                DurationInMinutes = 20,
                PreviousId = null, // Not specifying links
                NextId = null      // Should auto-link to end
            };

            // Act
            var response = await _fixture.Client.PostAsJsonAsync($"{LessonUrl}?sectionId={_sectionId}", secondLesson);

            // Assert
            var result = await response.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();

            response.StatusCode.Should().Be(HttpStatusCode.Created);
            result!.IsSuccess.Should().BeTrue();
            result.Data!.PreviousId.Should().Be(firstLessonId);
            result.Data.NextId.Should().BeNull();

            //// Verify through section API - lessons should be in correct order
            //var sectionResponse = await _fixture.Client.GetAsync($"/api/Section/{_sectionId}");
            //var sectionResult = await sectionResponse.Content.ReadFromJsonAsync<ApiResponse<SectionDto>>();
            //var lessonsResult = sectionResult!.Data!.Lessons.ToList();

            //lessonsResult.Should().HaveCount(2);
            //lessonsResult[0].Id.Should().Be(firstLessonId);
            //lessonsResult[0].Title.Should().Be("First Lesson");
            //lessonsResult[1].Id.Should().Be(result.Data.Id);
            //lessonsResult[1].Title.Should().Be("Second Lesson");
        }

        [Fact]
        public async Task Create_LessonWithSpecificPreviousId_InsertsAtEndAfterThatLesson()
        {
            // Arrange - Create first lesson
            var firstLesson = new CreateLessonDto
            {
                SectionId = _sectionId,
                Title = "First Lesson",
                Description = "First lesson description.",
                VideoUrl = "https://example.com/video1.mp4",
                Content = "First lesson content.",
                DurationInMinutes = 15,
                PreviousId = null,
                NextId = null
            };

            var firstResponse = await _fixture.Client.PostAsJsonAsync($"{LessonUrl}?sectionId={_sectionId}", firstLesson);
            var firstResult = await firstResponse.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();
            var firstLessonId = firstResult!.Data!.Id;

            // Create second lesson specifying it should come after first lesson
            var secondLesson = new CreateLessonDto
            {
                SectionId = _sectionId,
                Title = "Second Lesson",
                Description = "Second lesson description.",
                VideoUrl = "https://example.com/video2.mp4",
                Content = "Second lesson content.",
                DurationInMinutes = 20,
                PreviousId = firstLessonId, // Explicitly specify previous
                NextId = null // No next specified
            };

            // Act
            var response = await _fixture.Client.PostAsJsonAsync($"{LessonUrl}?sectionId={_sectionId}", secondLesson);

            // Assert
            var result = await response.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();

            response.StatusCode.Should().Be(HttpStatusCode.Created);
            result!.IsSuccess.Should().BeTrue();
            result.Data!.PreviousId.Should().Be(firstLessonId);
            result.Data.NextId.Should().BeNull();

            //// Verify through section API - lessons should be in correct order
            //var sectionResponse = await _fixture.Client.GetAsync($"/api/Section/{_sectionId}");
            //var sectionResult = await sectionResponse.Content.ReadFromJsonAsync<ApiResponse<SectionDto>>();
            //var lessonsResult = sectionResult!.Data!.Lessons.ToList();

            //lessonsResult.Should().HaveCount(2);
            //lessonsResult[0].Id.Should().Be(firstLessonId);
            //lessonsResult[1].Id.Should().Be(result.Data.Id);
        }

        [Fact]
        public async Task Create_LessonWithBothPreviousAndNext_InsertsInMiddle()
        {
            // Arrange - Create first and third lessons
            var firstLesson = new CreateLessonDto
            {
                SectionId = _sectionId,
                Title = "First Lesson",
                Description = "First lesson description.",
                VideoUrl = "https://example.com/video1.mp4",
                Content = "First lesson content.",
                DurationInMinutes = 15,
                PreviousId = null,
                NextId = null
            };

            var firstResponse = await _fixture.Client.PostAsJsonAsync($"{LessonUrl}?sectionId={_sectionId}", firstLesson);
            var firstResult = await firstResponse.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();
            var firstLessonId = firstResult!.Data!.Id;

            var thirdLesson = new CreateLessonDto
            {
                SectionId = _sectionId,
                Title = "Third Lesson",
                Description = "Third lesson description.",
                VideoUrl = "https://example.com/video3.mp4",
                Content = "Third lesson content.",
                DurationInMinutes = 25,
                PreviousId = null, // Will auto-link to end (after first lesson)
                NextId = null
            };

            var thirdResponse = await _fixture.Client.PostAsJsonAsync($"{LessonUrl}?sectionId={_sectionId}", thirdLesson);
            var thirdResult = await thirdResponse.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();
            var thirdLessonId = thirdResult!.Data!.Id;

            // Create middle lesson with specific position (between first and third)
            var middleLesson = new CreateLessonDto
            {
                SectionId = _sectionId,
                Title = "Middle Lesson",
                Description = "Middle lesson description.",
                VideoUrl = "https://example.com/video2.mp4",
                Content = "Middle lesson content.",
                DurationInMinutes = 20,
                PreviousId = firstLessonId, // Specify exact position
                NextId = thirdLessonId
            };

            // Act
            var response = await _fixture.Client.PostAsJsonAsync($"{LessonUrl}?sectionId={_sectionId}", middleLesson);

            // Assert
            var result = await response.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();

            response.StatusCode.Should().Be(HttpStatusCode.Created);
            result!.IsSuccess.Should().BeTrue();
            result.Data!.PreviousId.Should().Be(firstLessonId);
            result.Data.NextId.Should().Be(thirdLessonId);

            //// Verify through section API - lessons should be in correct order: First -> Middle -> Third
            //var sectionResponse = await _fixture.Client.GetAsync($"/api/Section/{_sectionId}");
            //var sectionResult = await sectionResponse.Content.ReadFromJsonAsync<ApiResponse<SectionDto>>();
            //var lessonsResult = sectionResult!.Data!.Lessons.ToList();

            //lessonsResult.Should().HaveCount(3);
            //lessonsResult[0].Id.Should().Be(firstLessonId);
            //lessonsResult[0].Title.Should().Be("First Lesson");
            //lessonsResult[1].Id.Should().Be(result.Data.Id);
            //lessonsResult[1].Title.Should().Be("Middle Lesson");
            //lessonsResult[2].Id.Should().Be(thirdLessonId);
            //lessonsResult[2].Title.Should().Be("Third Lesson");
        }

        [Fact]
        public async Task Create_LessonAtBeginning_SpecifyOnlyNextId()
        {
            // Arrange - Create existing lesson
            var existingLesson = new CreateLessonDto
            {
                SectionId = _sectionId,
                Title = "Existing Lesson",
                Description = "Existing lesson description.",
                VideoUrl = "https://example.com/existing.mp4",
                Content = "Existing lesson content.",
                DurationInMinutes = 20,
                PreviousId = null,
                NextId = null
            };

            var existingResponse = await _fixture.Client.PostAsJsonAsync($"{LessonUrl}?sectionId={_sectionId}", existingLesson);
            var existingResult = await existingResponse.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();
            var existingLessonId = existingResult!.Data!.Id;

            // Create new lesson at the beginning (before existing lesson)
            var newLesson = new CreateLessonDto
            {
                SectionId = _sectionId,
                Title = "New First Lesson",
                Description = "New first lesson description.",
                VideoUrl = "https://example.com/new-first.mp4",
                Content = "New first lesson content.",
                DurationInMinutes = 15,
                PreviousId = null, // No previous (will be first)
                NextId = existingLessonId // Point to existing lesson
            };

            // Act
            var response = await _fixture.Client.PostAsJsonAsync($"{LessonUrl}?sectionId={_sectionId}", newLesson);

            // Assert
            var result = await response.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();

            response.StatusCode.Should().Be(HttpStatusCode.Created);
            result!.IsSuccess.Should().BeTrue();
            result.Data!.PreviousId.Should().BeNull();
            result.Data.NextId.Should().Be(existingLessonId);

            //// Verify through section API - new lesson should be first
            //var sectionResponse = await _fixture.Client.GetAsync($"/api/Section/{_sectionId}");
            //var sectionResult = await sectionResponse.Content.ReadFromJsonAsync<ApiResponse<SectionDto>>();
            //var lessonsResult = sectionResult!.Data!.Lessons.ToList();

            //lessonsResult.Should().HaveCount(2);
            //lessonsResult[0].Id.Should().Be(result.Data.Id);
            //lessonsResult[0].Title.Should().Be("New First Lesson");
            //lessonsResult[1].Id.Should().Be(existingLessonId);
            //lessonsResult[1].Title.Should().Be("Existing Lesson");
        }

        [Fact]
        public async Task Create_LessonWithInvalidPreviousId_ReturnsBadRequest()
        {
            // Arrange
            var lesson = new CreateLessonDto
            {
                SectionId = _sectionId,
                Title = "New Lesson",
                Description = "This is a new lesson for testing purposes.",
                VideoUrl = "https://example.com/video.mp4",
                Content = "This is the content of the new lesson.",
                DurationInMinutes = 30,
                PreviousId = Guid.NewGuid(), // Non-existent previous lesson ID
                NextId = null
            };

            // Act
            var response = await _fixture.Client.PostAsJsonAsync($"{LessonUrl}?sectionId={_sectionId}", lesson);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();
            result!.IsSuccess.Should().BeFalse();
            result.Data.Should().BeNull();

            // Verify section still has no lessons
            var sectionResponse = await _fixture.Client.GetAsync($"/api/Section/{_sectionId}");
            var sectionResult = await sectionResponse.Content.ReadFromJsonAsync<ApiResponse<SectionDto>>();

            sectionResult!.Data!.Lessons.Should().BeEmpty();
        }

        [Fact]
        public async Task Create_LessonWithInvalidNextId_ReturnsBadRequest()
        {
            // Arrange
            var lesson = new CreateLessonDto
            {
                SectionId = _sectionId,
                Title = "New Lesson",
                Description = "This is a new lesson for testing purposes.",
                VideoUrl = "https://example.com/video.mp4",
                Content = "This is the content of the new lesson.",
                DurationInMinutes = 30,
                PreviousId = null,
                NextId = Guid.NewGuid() // Non-existent next lesson ID
            };

            // Act
            var response = await _fixture.Client.PostAsJsonAsync($"{LessonUrl}?sectionId={_sectionId}", lesson);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();
            result!.IsSuccess.Should().BeFalse();
            result.Data.Should().BeNull();

            // Verify section still has no lessons
            var sectionResponse = await _fixture.Client.GetAsync($"/api/Section/{_sectionId}");
            var sectionResult = await sectionResponse.Content.ReadFromJsonAsync<ApiResponse<SectionDto>>();

            sectionResult!.Data!.Lessons.Should().BeEmpty();
        }

        [Fact]
        public async Task Create_LessonWithPreviousIdFromDifferentSection_ReturnsBadRequest()
        {
            // Arrange - Create another section and lesson
            var anotherSection = new CreateSectionDto
            {
                CourseId = Guid.Parse("f30ac0c2-1513-4803-b99a-7d56dd810a8e"),
                Name = "Java",
                PreviousId = null,
                NextId = null
            };

            var sectionResponse = await _fixture.Client.PostAsJsonAsync("/api/Section", anotherSection);
            var sectionData = (await sectionResponse.Content.ReadFromJsonAsync<ApiResponse<SectionDto>>())!.Data;
            var anotherSectionId = sectionData!.Id;

            var lessonInAnotherSection = new CreateLessonDto
            {
                SectionId = anotherSectionId,
                Title = "Java Lesson",
                Description = "Java lesson description.",
                VideoUrl = "https://example.com/java.mp4",
                Content = "Java content.",
                DurationInMinutes = 25,
                PreviousId = null,
                NextId = null
            };

            var javaLessonResponse = await _fixture.Client.PostAsJsonAsync($"{LessonUrl}?sectionId={anotherSectionId}", lessonInAnotherSection);
            var javaLessonResult = await javaLessonResponse.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();
            var javaLessonId = javaLessonResult!.Data!.Id;

            // Try to create lesson in current section but reference lesson from different section
            var invalidLesson = new CreateLessonDto
            {
                SectionId = _sectionId,
                Title = "Invalid Lesson",
                Description = "This lesson tries to link to different section.",
                VideoUrl = "https://example.com/invalid.mp4",
                Content = "Invalid content.",
                DurationInMinutes = 30,
                PreviousId = javaLessonId, // Lesson from different section
                NextId = null
            };

            // Act
            var response = await _fixture.Client.PostAsJsonAsync($"{LessonUrl}?sectionId={_sectionId}", invalidLesson);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();
            result!.IsSuccess.Should().BeFalse();
            result.Data.Should().BeNull();

            // Verify current section still has no lessons
            var currentSectionResponse = await _fixture.Client.GetAsync($"/api/Section/{_sectionId}");
            var currentSectionResult = await currentSectionResponse.Content.ReadFromJsonAsync<ApiResponse<SectionDto>>();

            currentSectionResult!.Data!.Lessons.Should().BeEmpty();

            // Verify other section still has its lesson
            var otherSectionResponse = await _fixture.Client.GetAsync($"/api/Section/{anotherSectionId}");
            var otherSectionResult = await otherSectionResponse.Content.ReadFromJsonAsync<ApiResponse<SectionDto>>();

            otherSectionResult!.Data!.Lessons.Should().HaveCount(1);
            otherSectionResult.Data.Lessons.First().Id.Should().Be(javaLessonId);
        }

        [Fact]
        public async Task Create_MultipleLessonsWithAutoLink_CreatesCorrectSequence()
        {
            // Arrange & Act - Create multiple lessons without specifying links
            var lessons = new List<CreateLessonDto>
            {
                new CreateLessonDto
                {
                    SectionId = _sectionId,
                    Title = "Lesson 1",
                    Description = "First lesson",
                    VideoUrl = "https://example.com/video1.mp4",
                    Content = "Content 1",
                    DurationInMinutes = 10,
                    PreviousId = null,
                    NextId = null
                },
                new CreateLessonDto
                {
                    SectionId = _sectionId,
                    Title = "Lesson 2",
                    Description = "Second lesson",
                    VideoUrl = "https://example.com/video2.mp4",
                    Content = "Content 2",
                    DurationInMinutes = 15,
                    PreviousId = null,
                    NextId = null
                },
                new CreateLessonDto
                {
                    SectionId = _sectionId,
                    Title = "Lesson 3",
                    Description = "Third lesson",
                    VideoUrl = "https://example.com/video3.mp4",
                    Content = "Content 3",
                    DurationInMinutes = 20,
                    PreviousId = null,
                    NextId = null
                }
            };

            var createdLessonIds = new List<Guid>();

            foreach (var lesson in lessons)
            {
                var response = await _fixture.Client.PostAsJsonAsync($"{LessonUrl}?sectionId={_sectionId}", lesson);
                var result = await response.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();

                response.StatusCode.Should().Be(HttpStatusCode.Created);
                result!.IsSuccess.Should().BeTrue();

                var createdId = result.Data!.Id;
                createdLessonIds.Add(createdId);

                switch (lesson.Title)
                {
                    case "Lesson 1":
                        result.Data.PreviousId.Should().BeNull();
                        result.Data.NextId.Should().BeNull(); // Will be updated after next lesson is added
                        break;

                    case "Lesson 2":
                        result.Data.PreviousId.Should().Be(createdLessonIds[0]);
                        break;

                    case "Lesson 3":
                        result.Data.PreviousId.Should().Be(createdLessonIds[1]);
                        break;
                }
            }


            //// Assert - Verify the sequence through section API
            //var sectionResponse = await _fixture.Client.GetAsync($"/api/Section/{_sectionId}");
            //var sectionResult = await sectionResponse.Content.ReadFromJsonAsync<ApiResponse<SectionDto>>();
            //var lessonsResult = sectionResult!.Data!.Lessons.ToList();

            //lessonsResult.Should().HaveCount(3);

            //// Verify order: Lesson 1 -> Lesson 2 -> Lesson 3
            //lessonsResult[0].Id.Should().Be(createdLessonIds[0]);
            //lessonsResult[0].Title.Should().Be("Lesson 1");

            //lessonsResult[1].Id.Should().Be(createdLessonIds[1]);
            //lessonsResult[1].Title.Should().Be("Lesson 2");

            //lessonsResult[2].Id.Should().Be(createdLessonIds[2]);
            //lessonsResult[2].Title.Should().Be("Lesson 3");
        }

        [Fact]
        public async Task Create_ComplexLessonOrdering_WithMixedInsertionMethods()
        {
            // Step 1: Create first lesson (auto-link)
            var lesson1 = new CreateLessonDto
            {
                SectionId = _sectionId,
                Title = "Introduction",
                Description = "Introduction lesson",
                VideoUrl = "https://example.com/intro.mp4",
                Content = "Introduction content",
                DurationInMinutes = 10,
                PreviousId = null,
                NextId = null
            };

            var response1 = await _fixture.Client.PostAsJsonAsync($"{LessonUrl}?sectionId={_sectionId}", lesson1);
            var result1 = await response1.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();
            var lesson1Id = result1!.Data!.Id;

            // Step 2: Create third lesson (auto-link to end)
            var lesson3 = new CreateLessonDto
            {
                SectionId = _sectionId,
                Title = "Conclusion",
                Description = "Conclusion lesson",
                VideoUrl = "https://example.com/conclusion.mp4",
                Content = "Conclusion content",
                DurationInMinutes = 15,
                PreviousId = null,
                NextId = null
            };

            var response3 = await _fixture.Client.PostAsJsonAsync($"{LessonUrl}?sectionId={_sectionId}", lesson3);
            var result3 = await response3.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();
            var lesson3Id = result3!.Data!.Id;

            // Step 3: Insert lesson between first and third (manual positioning)
            var lesson2 = new CreateLessonDto
            {
                SectionId = _sectionId,
                Title = "Main Content",
                Description = "Main content lesson",
                VideoUrl = "https://example.com/main.mp4",
                Content = "Main content",
                DurationInMinutes = 25,
                PreviousId = lesson1Id,
                NextId = lesson3Id
            };

            var response2 = await _fixture.Client.PostAsJsonAsync($"{LessonUrl}?sectionId={_sectionId}", lesson2);
            var result2 = await response2.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();
            var lesson2Id = result2!.Data!.Id;

            // Step 4: Add lesson at the beginning (manual positioning)
            var lesson0 = new CreateLessonDto
            {
                SectionId = _sectionId,
                Title = "Prerequisites",
                Description = "Prerequisites lesson",
                VideoUrl = "https://example.com/prereq.mp4",
                Content = "Prerequisites content",
                DurationInMinutes = 8,
                PreviousId = null,
                NextId = lesson1Id
            };

            var response0 = await _fixture.Client.PostAsJsonAsync($"{LessonUrl}?sectionId={_sectionId}", lesson0);
            var result0 = await response0.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();
            var lesson0Id = result0!.Data!.Id;

            // Step 5: Add lesson at the end (auto-link)
            var lesson4 = new CreateLessonDto
            {
                SectionId = _sectionId,
                Title = "Summary",
                Description = "Summary lesson",
                VideoUrl = "https://example.com/summary.mp4",
                Content = "Summary content",
                DurationInMinutes = 12,
                PreviousId = null,
                NextId = null
            };

            // Expected order: Prerequisites -> Introduction -> Main Content -> Conclusion -> Summary
            var response4 = await _fixture.Client.PostAsJsonAsync($"{LessonUrl}?sectionId={_sectionId}", lesson4);
            var result4 = await response4.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();
            var lesson4Id = result4!.Data!.Id;

            //// Assert - Verify final order through section API
            //var sectionResponse = await _fixture.Client.GetAsync($"/api/Section/{_sectionId}");
            //var sectionResult = await sectionResponse.Content.ReadFromJsonAsync<ApiResponse<SectionDto>>();
            //var lessonsResult = sectionResult!.Data!.Lessons.ToList();

            //lessonsResult.Should().HaveCount(5);

            //// Expected order: Prerequisites -> Introduction -> Main Content -> Conclusion -> Summary
            //lessonsResult[0].Id.Should().Be(lesson0Id);
            //lessonsResult[0].Title.Should().Be("Prerequisites");

            //lessonsResult[1].Id.Should().Be(lesson1Id);
            //lessonsResult[1].Title.Should().Be("Introduction");

            //lessonsResult[2].Id.Should().Be(lesson2Id);
            //lessonsResult[2].Title.Should().Be("Main Content");

            //lessonsResult[3].Id.Should().Be(lesson3Id);
            //lessonsResult[3].Title.Should().Be("Conclusion");

            //lessonsResult[4].Id.Should().Be(lesson4Id);
            //lessonsResult[4].Title.Should().Be("Summary");
        }

        public Task DisposeAsync()
        {
            return Task.CompletedTask;
        }

    }
}

