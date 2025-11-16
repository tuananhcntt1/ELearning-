using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.IntegrationTest.Fixtures;
using FluentAssertions;
using System.Net.Http.Headers;
using System.Text.Json;
using ELearningAPI.Application.Response;
using ELearningAPI.Application.DTOs.LessonMaterial;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.LessonMaterial
{
    [Collection("Seeded DB Collection")]

    public class CreateLessonMaterialTests : IAsyncLifetime
    {
        private readonly TestDatabaseFixture _fixture;
        private readonly HttpClient _client;
        public CreateLessonMaterialTests(TestDatabaseFixture fixture)
        {
            _fixture = fixture;
            _client = fixture.Client;
        }

        public async Task InitializeAsync()
        {
            await _fixture.ResetDatabaseAsync();

            var (authResult, userId) = await _fixture.GetAuthResponseAndUserIdAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authResult.AccessToken);
        }

        [Fact(Skip = "Relating cloud")]
        public async Task CreateLessonMaterial_ShouldReturnCreated_WhenValidInput()
        {
            // Arrange
            var lessonId = Guid.Parse("e6303af3-cde9-48ee-9b80-650eb335e742");
            var fileName = "test.pdf";

            // Minimal valid PDF content
            var pdfBytes = Encoding.ASCII.GetBytes(
                "%PDF-1.4\n" +
                "1 0 obj\n<< /Type /Catalog /Pages 2 0 R >>\nendobj\n" +
                "2 0 obj\n<< /Type /Pages /Kids [3 0 R] /Count 1 >>\nendobj\n" +
                "3 0 obj\n<< /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] >>\nendobj\n" +
                "xref\n0 4\n0000000000 65535 f \n0000000010 00000 n \n0000000060 00000 n \n0000000111 00000 n \n" +
                "trailer\n<< /Size 4 /Root 1 0 R >>\nstartxref\n160\n%%EOF"
            );
            var stream = new MemoryStream(pdfBytes);

            var content = new MultipartFormDataContent
            {
                { new StringContent(lessonId.ToString()), "LessonId" },
                { new StreamContent(stream)
                    {
                        Headers =
                        {
                            ContentLength = stream.Length,
                            ContentType = new MediaTypeHeaderValue("application/pdf")
                        }
                    }, "File", fileName }
            };

            // Act
            var insertResponse = await _client.PostAsync("/api/lesson-materials", content);

            // Assert
            insertResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            var responseContent = await insertResponse.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiResponse<LessonMaterialDto>>(responseContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            result.Should().NotBeNull();
            result!.Data.Id.Should().NotBe(Guid.Empty);

            var materialId = result.Data.Id;

            // Act
            var deleteResponse = await _client.DeleteAsync($"/api/lesson-materials/{materialId}");

            // Assert
            deleteResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact(Skip = "Relating cloud")]
        public async Task CreateLessonMaterial_ShouldReturnBadRequest_WhenFileIsMissing()
        {
            // Arrange
            var lessonId = Guid.Parse("e6303af3-cde9-48ee-9b80-650eb335e742");
            var content = new MultipartFormDataContent
            {
                { new StringContent(lessonId.ToString()), "LessonId" }
            };

            // Act
            var response = await _client.PostAsync("/api/lesson-materials", content);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact(Skip = "Relating cloud")]
        public async Task CreateLessonMaterial_ShouldReturnBadRequest_WhenExtensionIsInvalid()
        {
            // Arrange
            var lessonId = Guid.Parse("e6303af3-cde9-48ee-9b80-650eb335e742");
            var fileBytes = Encoding.UTF8.GetBytes("Invalid file content");
            var content = CreateMultipart(lessonId, fileBytes, "virus.exe", "application/octet-stream");

            // Act
            var response = await _client.PostAsync("/api/lesson-materials", content);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact(Skip = "Relating cloud")]
        public async Task CreateLessonMaterial_ShouldReturnBadRequest_WhenFileTooLarge()
        {
            // Arrange
            var lessonId = Guid.Parse("e6303af3-cde9-48ee-9b80-650eb335e742");
            var largeFile = new byte[11 * 1024 * 1024]; // 11MB (exceeds 10MB default)
            var content = CreateMultipart(lessonId, largeFile, "large.pdf");

            // Act
            var response = await _client.PostAsync("/api/lesson-materials", content);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact(Skip = "Relating cloud")]
        public async Task CreateLessonMaterial_ShouldReturnBadRequest_WhenLessonIdDoesNotExist()
        {
            // Arrange
            var nonExistentLessonId = Guid.NewGuid(); // Assuming this lesson doesn't exist
            var fileBytes = Encoding.UTF8.GetBytes("Some content");
            var content = CreateMultipart(nonExistentLessonId, fileBytes, "test.pdf");

            // Act
            var response = await _client.PostAsync("/api/lesson-materials", content);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            var responseContent = await response.Content.ReadAsStringAsync();
            responseContent.Should().Contain("Specified lesson does not exist");
        }

        public Task DisposeAsync()
        {
            return Task.CompletedTask;
        }

        private MultipartFormDataContent CreateMultipart(Guid lessonId, byte[]? fileBytes, string fileName, string contentType = "application/pdf")
        {
            var content = new MultipartFormDataContent
            {
                { new StringContent(lessonId.ToString()), "LessonId" }
            };

            if (fileBytes != null)
            {
                var stream = new MemoryStream(fileBytes);
                var fileContent = new StreamContent(stream)
                {
                    Headers =
            {
                ContentType = new MediaTypeHeaderValue(contentType),
                ContentLength = stream.Length
            }
                };
                content.Add(fileContent, "File", fileName);
            }

            return content;
        }
    }
}
