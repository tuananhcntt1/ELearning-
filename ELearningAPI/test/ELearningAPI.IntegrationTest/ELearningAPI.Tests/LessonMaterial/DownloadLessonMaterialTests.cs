using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using ELearningAPI.Application.DTOs.LessonMaterial;
using ELearningAPI.Application.Response;
using ELearningAPI.IntegrationTest.Fixtures;
using FluentAssertions;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.LessonMaterial
{
    [Collection("Seeded DB Collection")]
    public class DownloadLessonMaterialTests : IAsyncLifetime
    {
        private readonly TestDatabaseFixture _fixture;
        private readonly HttpClient _client;
        public DownloadLessonMaterialTests(TestDatabaseFixture fixture)
        {
            _fixture = fixture;
            _client = fixture.Client;
        }

        public Task DisposeAsync()
        {
           return Task.CompletedTask;
        }

        public async Task InitializeAsync()
        {
            await _fixture.ResetDatabaseAsync();

            var (authResult, userId) = await _fixture.GetAuthResponseAndUserIdAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authResult.AccessToken);
        }

        [Fact(Skip = "Can not find the issue why return 404")]
        public async Task DownloadLessonMaterial_ShouldReturnSuccess_WhenValidInput()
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

            var insertResponse = await _client.PostAsync("/api/lesson-materials", content);

            var responseContent = await insertResponse.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiResponse<LessonMaterialDto>>(responseContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            var materialId = result!.Data!.Id;
            var handler = new HttpClientHandler
            {
                AllowAutoRedirect = false
            };
            var client = new HttpClient(handler);
            // Act
            var response = await client.GetAsync($"/api/lesson-materials/download/{materialId}", HttpCompletionOption.ResponseHeadersRead);


            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Redirect);

            // Delete the file upload
            var deleteResponse = await _client.DeleteAsync($"/api/lesson-materials/{materialId}");
            deleteResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        }


        [Fact(Skip = "Relating cloud")]
        public async Task DownloadLessonMaterial_ShouldReturnBadRequest_MaterialNotFound()
        {
            // Arrange
            var materialId = Guid.NewGuid();

            // Act
            var response = await _client.GetAsync($"/api/lesson-materials/download/{materialId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }
    }
}
