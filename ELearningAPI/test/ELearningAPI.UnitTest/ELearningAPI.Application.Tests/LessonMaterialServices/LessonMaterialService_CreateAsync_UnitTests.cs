using ELearningAPI.Application.Contract.Cloudinary.Upload;
using ELearningAPI.Application.DTOs.LessonMaterial;
using ELearningAPI.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.LessonMaterialServices
{
    public class LessonMaterialService_CreateAsync_UnitTests : LessonMaterialService_Base_UnitTests
    {
        public LessonMaterialService_CreateAsync_UnitTests() { }

        [Fact]
        public async Task CreateAsync_WhenMaterialIsCreated_ReturnSuccessResponse()
        {
            // Arrange
            string fileName = "test.pdf";
            var fileMock = new Mock<IFormFile>();
            fileMock.Setup(f => f.FileName).Returns(fileName);
            fileMock.Setup(f => f.Length).Returns(1024);

            var dto = new CreateLessonMaterialDto
            {
                File = fileMock.Object,
                LessonId = Guid.NewGuid()
            };

            var rawResult = new RawUploadResult
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                SecureUrl = new Uri("https://res.cloudinary.com/fakepath/test.pdf"),
                PublicId = "test_public_id"
            };

            var material = new LessonMaterial { Id = Guid.NewGuid(), LessonId = dto.LessonId };
            var mappedDto = new LessonMaterialDto { Id = material.Id, Title = fileName };

            _cloudinaryServiceMock
           .Setup(s => s.SaveFileAsync(
               fileMock.Object,
               It.Is<string>(path => path.Contains(dto.LessonId.ToString())),
               fileName))
           .ReturnsAsync(rawResult);

            _mapperMock
                .Setup(m => m.Map<LessonMaterial>(dto))
                .Returns(material);

            _mapperMock
                .Setup(m => m.Map<LessonMaterialDto>(material))
                .Returns(mappedDto);

            // Act
            var response = await _service.CreateAsync(dto);

            // Assert
            Assert.True(response.IsSuccess);
            Assert.Equal("Lesson material created successfully.", response.Message);
            Assert.Equal(fileName, response.Data.Title);
            Assert.Equal(material.Id, response.Data.Id);

            _cloudinaryServiceMock.Verify(c =>
                c.SaveFileAsync(fileMock.Object, It.IsAny<string>(), fileName), Times.Once);

            _materialRepoMock.Verify(r => r.AddAsync(material), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
        }
    }
}
