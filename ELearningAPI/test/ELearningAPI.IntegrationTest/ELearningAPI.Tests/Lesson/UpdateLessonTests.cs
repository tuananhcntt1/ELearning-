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
    public class UpdateLessonTests : IAsyncLifetime
    {
        private readonly TestDatabaseFixture _fixture;
        private const string LessonUrl = "/api/lesson/update";
        private Guid _sectionId = Guid.NewGuid();
        private readonly List<Guid> _createdLessonIds = new();

        public UpdateLessonTests(TestDatabaseFixture fixture)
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

            // Create a sequence of lessons for testing: Lesson1 -> Lesson2 -> Lesson3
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
        public async Task Update_LessonContentOnly_WithoutMoving_ReturnsUpdatedLesson()
        {
            // Arrange
            var lessonId = _createdLessonIds[1]; // Middle lesson (Lesson 2)
            var updateDto = new UpdateLessonDto
            {
                Id = lessonId,
                SectionId = _sectionId,
                Title = "Updated Lesson 2",
                Description = "Updated description for lesson 2",
                VideoUrl = "https://example.com/updated-video2.mp4",
                Content = "Updated content for lesson 2",
                DurationInMinutes = 25,
                PreviousId = _createdLessonIds[0], // Keep same position
                NextId = _createdLessonIds[2]
            };

            // Act
            var response = await _fixture.Client.PutAsJsonAsync($"{LessonUrl}/{lessonId}", updateDto);

            // Assert
            var result = await response.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            result!.IsSuccess.Should().BeTrue();
            result.Data!.Id.Should().Be(lessonId);
            result.Data.Title.Should().Be("Updated Lesson 2");
            result.Data.Description.Should().Be("Updated description for lesson 2");
            result.Data.VideoUrl.Should().Be("https://example.com/updated-video2.mp4");
            result.Data.Content.Should().Be("Updated content for lesson 2");
            result.Data.DurationInMinutes.Should().Be(25);
            result.Data.PreviousId.Should().Be(_createdLessonIds[0]);
            result.Data.NextId.Should().Be(_createdLessonIds[2]);
            result.Message.Should().Be("Lesson updated successfully.");
        }

        [Fact]
        public async Task Update_LessonIdMismatch_ReturnsBadRequest()
        {
            // Arrange
            var lessonId = _createdLessonIds[0];
            var differentId = Guid.NewGuid();
            var updateDto = new UpdateLessonDto
            {
                Id = differentId, // Different ID than the URL parameter
                SectionId = _sectionId,
                Title = "Updated Lesson",
                Description = "Updated description",
                VideoUrl = "https://example.com/updated.mp4",
                Content = "Updated content",
                DurationInMinutes = 30,
                PreviousId = null,
                NextId = null
            };

            // Act
            var response = await _fixture.Client.PutAsJsonAsync($"{LessonUrl}/{lessonId}", updateDto);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();
            result!.IsSuccess.Should().BeFalse();
            result.Data.Should().BeNull();
        }

        [Fact]
        public async Task Update_NonExistentLesson_ReturnsNotFound()
        {
            // Arrange
            var nonExistentId = Guid.NewGuid();
            var updateDto = new UpdateLessonDto
            {
                Id = nonExistentId,
                SectionId = _sectionId,
                Title = "Updated Lesson",
                Description = "Updated description",
                VideoUrl = "https://example.com/updated.mp4",
                Content = "Updated content",
                DurationInMinutes = 30,
                PreviousId = null,
                NextId = null
            };

            // Act
            var response = await _fixture.Client.PutAsJsonAsync($"{LessonUrl}/{nonExistentId}", updateDto);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();
            result!.IsSuccess.Should().BeFalse();
            result.Data.Should().BeNull();
        }

        [Fact]
        public async Task Update_MoveFirstLessonToEnd_UpdatesSequence()
        {
            // Arrange - Move Lesson 1 to the end (after Lesson 3)
            var lessonId = _createdLessonIds[0]; // First lesson
            var updateDto = new UpdateLessonDto
            {
                Id = lessonId,
                SectionId = _sectionId,
                Title = "Moved Lesson 1 to End",
                Description = "Lesson 1 moved to end",
                VideoUrl = "https://example.com/moved1.mp4",
                Content = "Moved content",
                DurationInMinutes = 30,
                PreviousId = _createdLessonIds[2], // After Lesson 3
                NextId = null // At the end
            };

            // Act
            var response = await _fixture.Client.PutAsJsonAsync($"{LessonUrl}/{lessonId}", updateDto);

            // Assert
            var result = await response.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            result!.IsSuccess.Should().BeTrue();
            result.Data!.Id.Should().Be(lessonId);
            result.Data.Title.Should().Be("Moved Lesson 1 to End");
            result.Data.PreviousId.Should().Be(_createdLessonIds[2]);
            result.Data.NextId.Should().BeNull();

            //// Verify the sequence through section API: Lesson2 -> Lesson3 -> Lesson1
            //var sectionResponse = await _fixture.Client.GetAsync($"/api/Section/{_sectionId}");
            //var sectionResult = await sectionResponse.Content.ReadFromJsonAsync<ApiResponse<SectionDto>>();
            //var lessonsResult = sectionResult!.Data!.Lessons.ToList();

            //lessonsResult.Should().HaveCount(3);
            //// Expected order: Lesson2 -> Lesson3 -> Lesson1 (moved)
            //lessonsResult[0].Id.Should().Be(_createdLessonIds[1]); // Lesson 2 now first
            //lessonsResult[1].Id.Should().Be(_createdLessonIds[2]); // Lesson 3 in middle
            //lessonsResult[2].Id.Should().Be(_createdLessonIds[0]); // Lesson 1 moved to end
        }

        [Fact]
        public async Task Update_MoveLastLessonToBeginning_UpdatesSequence()
        {
            // Arrange - Move Lesson 3 to the beginning (before Lesson 1)
            var lessonId = _createdLessonIds[2]; // Last lesson
            var updateDto = new UpdateLessonDto
            {
                Id = lessonId,
                SectionId = _sectionId,
                Title = "Moved Lesson 3 to Beginning",
                Description = "Lesson 3 moved to beginning",
                VideoUrl = "https://example.com/moved3.mp4",
                Content = "Moved content",
                DurationInMinutes = 25,
                PreviousId = null, // At the beginning
                NextId = _createdLessonIds[0] // Before Lesson 1
            };

            // Act
            var response = await _fixture.Client.PutAsJsonAsync($"{LessonUrl}/{lessonId}", updateDto);

            // Assert
            var result = await response.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            result!.IsSuccess.Should().BeTrue();
            result.Data!.Id.Should().Be(lessonId);
            result.Data.Title.Should().Be("Moved Lesson 3 to Beginning");
            result.Data.PreviousId.Should().BeNull();
            result.Data.NextId.Should().Be(_createdLessonIds[0]);

            //// Verify the sequence through section API: Lesson3 -> Lesson1 -> Lesson2
            //var sectionResponse = await _fixture.Client.GetAsync($"/api/Section/{_sectionId}");
            //var sectionResult = await sectionResponse.Content.ReadFromJsonAsync<ApiResponse<SectionDto>>();
            //var lessonsResult = sectionResult!.Data!.Lessons.ToList();

            //lessonsResult.Should().HaveCount(3);
            //// Expected order: Lesson3 (moved) -> Lesson1 -> Lesson2
            //lessonsResult[0].Id.Should().Be(_createdLessonIds[2]); // Lesson 3 moved to beginning
            //lessonsResult[1].Id.Should().Be(_createdLessonIds[0]); // Lesson 1 in middle
            //lessonsResult[2].Id.Should().Be(_createdLessonIds[1]); // Lesson 2 at end
        }

        [Fact]
        public async Task Update_MoveMiddleLessonToEnd_WithAutoLink_UpdatesSequence()
        {
            // Arrange - Move Lesson 2 (middle) to end with auto-link (no previous/next specified)
            var lessonId = _createdLessonIds[1]; // Middle lesson
            var updateDto = new UpdateLessonDto
            {
                Id = lessonId,
                SectionId = _sectionId,
                Title = "Moved Lesson 2 to End Auto",
                Description = "Lesson 2 moved to end with auto-link",
                VideoUrl = "https://example.com/moved2-auto.mp4",
                Content = "Auto-moved content",
                DurationInMinutes = 35,
                PreviousId = null, // Auto-link
                NextId = null      // Auto-link
            };

            // Act
            var response = await _fixture.Client.PutAsJsonAsync($"{LessonUrl}/{lessonId}", updateDto);

            // Assert
            var result = await response.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            result!.IsSuccess.Should().BeTrue();
            result.Data!.Id.Should().Be(lessonId);
            result.Data.Title.Should().Be("Moved Lesson 2 to End Auto");
            result.Data.PreviousId.Should().Be(_createdLessonIds[2]); // Should be linked after Lesson 3
            result.Data.NextId.Should().BeNull(); // At the end

            //// Verify the sequence through section API: Lesson1 -> Lesson3 -> Lesson2
            //var sectionResponse = await _fixture.Client.GetAsync($"/api/Section/{_sectionId}");
            //var sectionResult = await sectionResponse.Content.ReadFromJsonAsync<ApiResponse<SectionDto>>();
            //var lessonsResult = sectionResult!.Data!.Lessons.ToList();

            //lessonsResult.Should().HaveCount(3);
            //// Expected order: Lesson1 -> Lesson3 -> Lesson2 (moved to end)
            //lessonsResult[0].Id.Should().Be(_createdLessonIds[0]); // Lesson 1 first
            //lessonsResult[1].Id.Should().Be(_createdLessonIds[2]); // Lesson 3 middle
            //lessonsResult[2].Id.Should().Be(_createdLessonIds[1]); // Lesson 2 moved to end
        }

        [Fact]
        public async Task Update_SwapTwoAdjacentLessons_UpdatesSequence()
        {
            // Arrange - Swap Lesson 1 and Lesson 2 positions
            // Original: Lesson1 -> Lesson2 -> Lesson3
            // Target: Lesson2 -> Lesson1 -> Lesson3

            // First, move Lesson 1 to position after Lesson 2
            var lesson1Id = _createdLessonIds[0];
            var updateDto1 = new UpdateLessonDto
            {
                Id = lesson1Id,
                SectionId = _sectionId,
                Title = "Swapped Lesson 1",
                Description = "Lesson 1 swapped with Lesson 2",
                VideoUrl = "https://example.com/swapped1.mp4",
                Content = "Swapped content 1",
                DurationInMinutes = 12,
                PreviousId = _createdLessonIds[1], // After Lesson 2
                NextId = _createdLessonIds[2]      // Before Lesson 3
            };

            // Act - First swap
            var response1 = await _fixture.Client.PutAsJsonAsync($"{LessonUrl}/{lesson1Id}", updateDto1);

            // Assert first swap
            var result1 = await response1.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();
            response1.StatusCode.Should().Be(HttpStatusCode.OK);
            result1!.IsSuccess.Should().BeTrue();
            result1!.Data!.PreviousId.Should().Be(_createdLessonIds[1]); // Should link after Lesson 2
            result1!.Data.NextId.Should().Be(_createdLessonIds[2]); // Should link before Lesson 3

            // Now move Lesson 2 to the beginning
            var lesson2Id = _createdLessonIds[1];
            var updateDto2 = new UpdateLessonDto
            {
                Id = lesson2Id,
                SectionId = _sectionId,
                Title = "Swapped Lesson 2",
                Description = "Lesson 2 swapped with Lesson 1",
                VideoUrl = "https://example.com/swapped2.mp4",
                Content = "Swapped content 2",
                DurationInMinutes = 18,
                PreviousId = null,                // At the beginning
                NextId = _createdLessonIds[0]     // Before Lesson 1
            };

            var response2 = await _fixture.Client.PutAsJsonAsync($"{LessonUrl}/{lesson2Id}", updateDto2);

            // Assert second swap
            var result2 = await response2.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();
            response2.StatusCode.Should().Be(HttpStatusCode.OK);
            result2!.IsSuccess.Should().BeTrue();
            result2!.Data!.PreviousId.Should().BeNull(); // Should be at beginning
            result2!.Data.NextId.Should().Be(_createdLessonIds[0]); // Should link to Lesson 1

            //// Verify final sequence: Lesson2 -> Lesson1 -> Lesson3
            //var sectionResponse = await _fixture.Client.GetAsync($"/api/Section/{_sectionId}");
            //var sectionResult = await sectionResponse.Content.ReadFromJsonAsync<ApiResponse<SectionDto>>();
            //var lessonsResult = sectionResult!.Data!.Lessons.ToList();

            //lessonsResult.Should().HaveCount(3);
            //lessonsResult[0].Id.Should().Be(_createdLessonIds[1]); // Lesson 2 now first
            //lessonsResult[1].Id.Should().Be(_createdLessonIds[0]); // Lesson 1 now middle
            //lessonsResult[2].Id.Should().Be(_createdLessonIds[2]); // Lesson 3 still last
        }

        [Fact]
        public async Task Update_LessonWithInvalidPreviousId_ReturnsBadRequest()
        {
            // Arrange
            var lessonId = _createdLessonIds[1];
            var updateDto = new UpdateLessonDto
            {
                Id = lessonId,
                SectionId = _sectionId,
                Title = "Invalid Update",
                Description = "Update with invalid previous ID",
                VideoUrl = "https://example.com/invalid.mp4",
                Content = "Invalid content",
                DurationInMinutes = 30,
                PreviousId = Guid.NewGuid(), // Non-existent lesson ID
                NextId = _createdLessonIds[2]
            };

            // Act
            var response = await _fixture.Client.PutAsJsonAsync($"{LessonUrl}/{lessonId}", updateDto);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();
            result!.IsSuccess.Should().BeFalse();
            result.Data.Should().BeNull();

            //// Verify original sequence is unchanged
            //var sectionResponse = await _fixture.Client.GetAsync($"/api/Section/{_sectionId}");
            //var sectionResult = await sectionResponse.Content.ReadFromJsonAsync<ApiResponse<SectionDto>>();
            //var lessonsResult = sectionResult!.Data!.Lessons.ToList();

            //lessonsResult.Should().HaveCount(3);
            //// Original order should be preserved: Lesson1 -> Lesson2 -> Lesson3
            //lessonsResult[0].Id.Should().Be(_createdLessonIds[0]);
            //lessonsResult[1].Id.Should().Be(_createdLessonIds[1]);
            //lessonsResult[2].Id.Should().Be(_createdLessonIds[2]);
        }

        [Fact]
        public async Task Update_LessonWithInvalidNextId_ReturnsBadRequest()
        {
            // Arrange
            var lessonId = _createdLessonIds[1];
            var updateDto = new UpdateLessonDto
            {
                Id = lessonId,
                SectionId = _sectionId,
                Title = "Invalid Update",
                Description = "Update with invalid next ID",
                VideoUrl = "https://example.com/invalid.mp4",
                Content = "Invalid content",
                DurationInMinutes = 30,
                PreviousId = _createdLessonIds[0],
                NextId = Guid.NewGuid() // Non-existent lesson ID
            };

            // Act
            var response = await _fixture.Client.PutAsJsonAsync($"{LessonUrl}/{lessonId}", updateDto);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();
            result!.IsSuccess.Should().BeFalse();
            result.Data.Should().BeNull();
        }

        [Fact]
        public async Task Update_LessonWithSelfAsPreviousId_ReturnsBadRequest()
        {
            // Arrange
            var lessonId = _createdLessonIds[1];
            var updateDto = new UpdateLessonDto
            {
                Id = lessonId,
                SectionId = _sectionId,
                Title = "Self Reference Update",
                Description = "Update with self as previous ID",
                VideoUrl = "https://example.com/self-previous.mp4",
                Content = "Self previous content",
                DurationInMinutes = 30,
                PreviousId = lessonId, // Self-reference - invalid
                NextId = _createdLessonIds[2]
            };

            // Act
            var response = await _fixture.Client.PutAsJsonAsync($"{LessonUrl}/{lessonId}", updateDto);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            var result = await response.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();
            result!.IsSuccess.Should().BeFalse();
            result.Data.Should().BeNull();
        }

        [Fact]
        public async Task Update_LessonWithSelfAsNextId_ReturnsBadRequest()
        {
            // Arrange
            var lessonId = _createdLessonIds[1];
            var updateDto = new UpdateLessonDto
            {
                Id = lessonId,
                SectionId = _sectionId,
                Title = "Self Reference Update",
                Description = "Update with self as next ID",
                VideoUrl = "https://example.com/self-next.mp4",
                Content = "Self next content",
                DurationInMinutes = 30,
                PreviousId = _createdLessonIds[0],
                NextId = lessonId // Self-reference - invalid
            };

            // Act
            var response = await _fixture.Client.PutAsJsonAsync($"{LessonUrl}/{lessonId}", updateDto);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            var result = await response.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();
            result!.IsSuccess.Should().BeFalse();
            result.Data.Should().BeNull();
        }

        [Fact]
        public async Task Update_LessonWithBothSelfReferences_ReturnsBadRequest()
        {
            // Arrange
            var lessonId = _createdLessonIds[1];
            var updateDto = new UpdateLessonDto
            {
                Id = lessonId,
                SectionId = _sectionId,
                Title = "Double Self Reference Update",
                Description = "Update with self as both previous and next ID",
                VideoUrl = "https://example.com/double-self.mp4",
                Content = "Double self reference content",
                DurationInMinutes = 30,
                PreviousId = lessonId, // Self-reference - invalid
                NextId = lessonId      // Self-reference - invalid
            };

            // Act
            var response = await _fixture.Client.PutAsJsonAsync($"{LessonUrl}/{lessonId}", updateDto);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            var result = await response.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();
            result!.IsSuccess.Should().BeFalse();
            result.Data.Should().BeNull();
        }

        [Fact]
        public async Task Update_LessonWithPreviousIdFromDifferentSection_ReturnsBadRequest()
        {
            // Arrange - Create another section with a lesson
            var anotherSection = new CreateSectionDto
            {
                CourseId = Guid.Parse("f30ac0c2-1513-4803-b99a-7d56dd810a8e"),
                Name = "Java Section",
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
                Description = "Java lesson description",
                VideoUrl = "https://example.com/java.mp4",
                Content = "Java content",
                DurationInMinutes = 25
            };

            var javaLessonResponse = await _fixture.Client.PostAsJsonAsync($"/api/lesson?sectionId={anotherSectionId}", lessonInAnotherSection);
            var javaLessonResult = await javaLessonResponse.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();
            var javaLessonId = javaLessonResult!.Data!.Id;

            // Try to update lesson in current section to reference lesson from different section
            var lessonId = _createdLessonIds[1];
            var updateDto = new UpdateLessonDto
            {
                Id = lessonId,
                SectionId = _sectionId,
                Title = "Invalid Cross-Section Update",
                Description = "Trying to link to different section",
                VideoUrl = "https://example.com/invalid-cross.mp4",
                Content = "Invalid cross-section content",
                DurationInMinutes = 30,
                PreviousId = javaLessonId, // Lesson from different section
                NextId = _createdLessonIds[2]
            };

            // Act
            var response = await _fixture.Client.PutAsJsonAsync($"{LessonUrl}/{lessonId}", updateDto);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();
            result!.IsSuccess.Should().BeFalse();
            result.Data.Should().BeNull();
        }

        [Fact]
        public async Task Update_SingleLessonInSection_WithAutoLink_KeepsAsOnly()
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

            // Update the single lesson with auto-link (should remain as the only lesson)
            var updateDto = new UpdateLessonDto
            {
                Id = singleLessonId,
                SectionId = singleSectionId,
                Title = "Updated Only Lesson",
                Description = "Updated only lesson in section",
                VideoUrl = "https://example.com/updated-only.mp4",
                Content = "Updated only lesson content",
                DurationInMinutes = 25,
                PreviousId = null, // Auto-link
                NextId = null      // Auto-link
            };

            // Act
            var response = await _fixture.Client.PutAsJsonAsync($"{LessonUrl}/{singleLessonId}", updateDto);

            // Assert
            var result = await response.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            result!.IsSuccess.Should().BeTrue();
            result.Data!.Id.Should().Be(singleLessonId);
            result.Data.Title.Should().Be("Updated Only Lesson");
            result.Data.PreviousId.Should().BeNull(); // Still the only lesson
            result.Data.NextId.Should().BeNull();     // Still the only lesson

            //// Verify through section API
            //var updatedSectionResponse = await _fixture.Client.GetAsync($"/api/Section/{singleSectionId}");
            //var updatedSectionResult = await updatedSectionResponse.Content.ReadFromJsonAsync<ApiResponse<SectionDto>>();
            //var lessonsResult = updatedSectionResult!.Data!.Lessons.ToList();

            //lessonsResult.Should().HaveCount(1);
            //lessonsResult[0].Id.Should().Be(singleLessonId);
            //lessonsResult[0].Title.Should().Be("Updated Only Lesson");
        }

        [Fact]
        public async Task Update_ComplexSequenceReorganization_UpdatesAllRelatedLessons()
        {
            // Arrange - Start with: Lesson1 -> Lesson2 -> Lesson3
            // Goal: Reorganize to: Lesson3 -> Lesson1 -> Lesson2

            // Step 1: Move Lesson 3 to the beginning
            var lesson3Id = _createdLessonIds[2];
            var updateDto3 = new UpdateLessonDto
            {
                Id = lesson3Id,
                SectionId = _sectionId,
                Title = "Reorganized Lesson 3 (First)",
                Description = "Lesson 3 moved to first position",
                VideoUrl = "https://example.com/reorg3.mp4",
                Content = "Reorganized content 3",
                DurationInMinutes = 22,
                PreviousId = null,                // At beginning
                NextId = _createdLessonIds[0]     // Before Lesson 1
            };

            var response3 = await _fixture.Client.PutAsJsonAsync($"{LessonUrl}/{lesson3Id}", updateDto3);
            response3.StatusCode.Should().Be(HttpStatusCode.OK);
            var result3 = await response3.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();
            result3!.IsSuccess.Should().BeTrue();
            result3!.Data!.PreviousId.Should().BeNull(); // Should be at beginning
            result3!.Data!.NextId.Should().Be(_createdLessonIds[0]); // Should link to Lesson 1

            // Step 2: Move Lesson 2 to the end (after Lesson 1)
            var lesson2Id = _createdLessonIds[1];
            var updateDto2 = new UpdateLessonDto
            {
                Id = lesson2Id,
                SectionId = _sectionId,
                Title = "Reorganized Lesson 2 (Last)",
                Description = "Lesson 2 moved to last position",
                VideoUrl = "https://example.com/reorg2.mp4",
                Content = "Reorganized content 2",
                DurationInMinutes = 17,
                PreviousId = _createdLessonIds[0], // After Lesson 1
                NextId = null                      // At end
            };

            var response2 = await _fixture.Client.PutAsJsonAsync($"{LessonUrl}/{lesson2Id}", updateDto2);

            // Assert
            var result2 = await response2.Content.ReadFromJsonAsync<ApiResponse<LessonDto>>();
            response2.StatusCode.Should().Be(HttpStatusCode.OK);
            result2!.IsSuccess.Should().BeTrue();
            result2!.Data!.PreviousId.Should().Be(_createdLessonIds[0]); // Should link after Lesson 1
            result2!.Data!.NextId.Should().BeNull(); // Should be at end

            // TODO: It will be open after fixing the issue with the section API.
            //// Verify final sequence: Lesson3 -> Lesson1 -> Lesson2
            //var sectionResponse = await _fixture.Client.GetAsync($"/api/Section/{_sectionId}");
            //var sectionResult = await sectionResponse.Content.ReadFromJsonAsync<ApiResponse<SectionDto>>();
            //var lessonsResult = sectionResult!.Data!.Lessons.ToList();

            //lessonsResult.Should().HaveCount(3);
            //lessonsResult[0].Id.Should().Be(_createdLessonIds[2]); // Lesson 3 first
            //lessonsResult[0].Title.Should().Be("Reorganized Lesson 3 (First)");

            //lessonsResult[1].Id.Should().Be(_createdLessonIds[0]); // Lesson 1 middle
            //lessonsResult[1].Title.Should().Be("Lesson 1"); // Should keep original title

            //lessonsResult[2].Id.Should().Be(_createdLessonIds[1]); // Lesson 2 last
            //lessonsResult[2].Title.Should().Be("Reorganized Lesson 2 (Last)");
        }

        public Task DisposeAsync()
        {
            return Task.CompletedTask;
        }
    }
}