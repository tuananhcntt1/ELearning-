using ELearningAPI.Application.DTOs.LessonMaterial;
using ELearningAPI.Application.Validators;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using FluentValidation.TestHelper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.Validators.LessonMaterial;

public class CreateLessonMaterialValidatorTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IRepository<Domain.Entities.Lesson, Guid>> _lessonRepoMock;
    private readonly Mock<IConfiguration> _configurationMock;
    private readonly CreateLessonMaterialValidator _validator;

    private readonly Guid _existingLessonId = Guid.NewGuid();
    private readonly long _maxFileSizeInMB = 10;
    private readonly string[] _allowedExtensions = [
      ".pdf",
      ".doc",
      ".docx",
      ".ppt",
      ".pptx",
      ".txt",
      ".rtf",
      ".xls",
      ".xlsx",
      ".csv",
      ".zip",
      ".rar",
      ".jpg",
      ".jpeg",
      ".png",
      ".gif",
      ".bmp",
      ".svg",
      ".webp",
      ".mp4",
      ".webm",
      ".avi",
      ".mov",
      ".wmv",
      ".mkv"
    ];

    public CreateLessonMaterialValidatorTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _lessonRepoMock = new Mock<IRepository<Lesson, Guid>>();
        _configurationMock = new Mock<IConfiguration>();

        //Mock lesson exists
        _lessonRepoMock.Setup(r => r.GetByIdAsync(_existingLessonId))
            .ReturnsAsync(new Lesson { Id = _existingLessonId });
        _unitOfWorkMock.Setup(u => u.GetRepository<Lesson, Guid>())
            .Returns(_lessonRepoMock.Object);

        //Mock config values
        var fileSizeSection = new Mock<IConfigurationSection>();
        fileSizeSection.Setup(r => r.Value).Returns(_maxFileSizeInMB.ToString());
        _configurationMock.Setup(c => c.GetSection("FileUpload:MaxFileSizeInMB"))
            .Returns(fileSizeSection.Object);

        // ✅ Mock configuration.GetSection("FileUpload:AllowedExtensions").Get<string[]>()
        var extensions = _allowedExtensions.Select(ext =>
        {
            var section = new Mock<IConfigurationSection>();
            section.Setup(s => s.Value).Returns(ext);
            return section.Object;
        }).ToList();

        var allowedExtensionsSection = new Mock<IConfigurationSection>();
        allowedExtensionsSection.Setup(x => x.GetChildren()).Returns(extensions);
        _configurationMock.Setup(c => c.GetSection("FileUpload:AllowedExtensions"))
                          .Returns(allowedExtensionsSection.Object);

        _validator = new CreateLessonMaterialValidator(_unitOfWorkMock.Object, _configurationMock.Object);

    }

    private IFormFile CreateFakeFile(string filename, long length)
    {
        var fileMock = new Mock<IFormFile>();
        fileMock.Setup(f => f.Length).Returns(length);
        fileMock.Setup(f => f.FileName).Returns(filename);
        return fileMock.Object;
    }

    private CreateLessonMaterialDto GetValidDto() => new CreateLessonMaterialDto
    {
        LessonId = _existingLessonId,
        File = CreateFakeFile("document.pdf", 1024)
    };

    [Fact]
    public async Task CreateLessonMaterial_Valid_NoError()
    {
        var dto = GetValidDto();

        var result = await _validator.TestValidateAsync(dto);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public async Task CreateLessonMaterial_EmptyLessonId_LessonIdError()
    {
        var dto = GetValidDto();
        dto.LessonId = Guid.Empty;

        var result = await _validator.TestValidateAsync(dto);

        result.ShouldHaveValidationErrorFor(x => x.LessonId)
              .WithErrorMessage("LessonId is required");
    }

    [Fact]
    public async Task CreateLessonMaterial_LessonNotExists_LessonIdError()
    {
        var nonExistentId = Guid.NewGuid();

        _lessonRepoMock.Setup(r => r.GetByIdAsync(nonExistentId))
                       .ReturnsAsync((Lesson?)null);

        var dto = GetValidDto();
        dto.LessonId = nonExistentId;

        var result = await _validator.TestValidateAsync(dto);

        result.ShouldHaveValidationErrorFor(x => x.LessonId)
              .WithErrorMessage("Specified lesson does not exist");
    }

    [Fact]
    public async Task CreateLessonMaterial_NullFile_FileError()
    {
        var dto = GetValidDto();
        dto.File = null;

        var result = await _validator.TestValidateAsync(dto);

        result.ShouldHaveValidationErrorFor(x => x.File)
              .WithErrorMessage("File is required");
    }

    [Fact]
    public async Task CreateLessonMaterial_EmptyFile_FileError()
    {
        var dto = GetValidDto();
        dto.File = CreateFakeFile("file.pdf", 0);

        var result = await _validator.TestValidateAsync(dto);

        result.ShouldHaveValidationErrorFor(x => x.File)
              .WithErrorMessage("File cannot be empty");
    }

    [Fact]
    public async Task CreateLessonMaterial_FileTooLarge_FileError()
    {
        var dto = GetValidDto();
        dto.File = CreateFakeFile("file.pdf", _maxFileSizeInMB * 1024 * 1024 + 1);

        var result = await _validator.TestValidateAsync(dto);

        result.ShouldHaveValidationErrorFor(x => x.File)
              .WithErrorMessage($"File size cannot exceed {_maxFileSizeInMB}MB");
    }

    [Fact]
    public async Task CreateLessonMaterial_FileExtensionNotAllowed_FileError()
    {
        var dto = GetValidDto();
        dto.File = CreateFakeFile("malware.exe", 1024);

        var result = await _validator.TestValidateAsync(dto);

        result.ShouldHaveValidationErrorFor(x => x.File)
              .WithErrorMessage($"File type not allowed. Allowed types are: {string.Join(", ", _allowedExtensions)}");
    }

}
