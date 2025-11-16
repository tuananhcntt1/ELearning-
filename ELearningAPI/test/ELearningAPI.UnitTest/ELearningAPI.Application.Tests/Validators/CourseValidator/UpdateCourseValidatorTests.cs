using ELearningAPI.Application.DTOs.Course;
using ELearningAPI.Application.Validators;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Enums;
using ELearningAPI.Domain.Interfaces;
using FluentValidation.TestHelper;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.Validators.CourseValidator;

public class UpdateCourseValidatorTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly UpdateCourseValidator _validator;

    private readonly Guid _validCategoryId = Guid.NewGuid();
    private readonly Guid _validTagId = Guid.NewGuid();

    public UpdateCourseValidatorTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();

        // Category mock
        var categoryRepo = new Mock<IRepository<Category, Guid>>();
        categoryRepo.Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new List<Category> { new Category { Id = _validCategoryId } }.AsQueryable());
        _unitOfWorkMock.Setup(u => u.GetRepository<Category, Guid>())
            .Returns(categoryRepo.Object);

        // Tag mock
        var tagRepo = new Mock<IRepository<Tag, Guid>>();
        tagRepo.Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new List<Tag> { new Tag { Id = _validTagId } }.AsQueryable());
        _unitOfWorkMock.Setup(u => u.GetRepository<Tag, Guid>())
            .Returns(tagRepo.Object);

        _validator = new UpdateCourseValidator(_unitOfWorkMock.Object);
    }

    private UpdateCourseDto GetValidDto() => new UpdateCourseDto
    {
        Id = Guid.NewGuid(),
        Title = "Updated Title",
        Description = "Full course description",
        ShortDescription = "Brief summary",
        CategoryId = _validCategoryId,
        DurationInHours = 10,
        Level = CourseLevel.Beginner,
        TagIds = new HashSet<Guid> { _validTagId }
    };

    [Fact]
    public async Task CourseValidator_ValidUpdate_NoError()
    {
        var dto = GetValidDto();

        var result = await _validator.TestValidateAsync(dto);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public async Task CourseValidator_EmptyId_IdError()
    {
        var dto = GetValidDto();
        dto.Id = Guid.Empty;

        var result = await _validator.TestValidateAsync(dto);

        result.ShouldHaveValidationErrorFor(x => x.Id)
              .WithErrorMessage("Id is required.");
    }

    [Fact]
    public async Task CourseValidator_EmptyTitle_EmptyTitleError()
    {
        var dto = GetValidDto();
        dto.Title = "";

        var result = await _validator.TestValidateAsync(dto);

        result.ShouldHaveValidationErrorFor(x => x.Title)
            .WithErrorMessage("Title is required.");
    }

    [Fact]
    public async Task CourseValidator_TitleTooLong_TitleExceedsMaxLengthError()
    {
        var dto = GetValidDto();
        dto.Title = new string('A', 201);

        var result = await _validator.TestValidateAsync(dto);

        result.ShouldHaveValidationErrorFor(x => x.Title)
            .WithErrorMessage("Title must not exceed 200 characters.");
    }

    [Fact]
    public async Task CourseValidator_CategoryIdNotFound_CategoryIdError()
    {
        var dto = GetValidDto();
        dto.CategoryId = Guid.NewGuid(); // not in mocked DB

        var result = await _validator.TestValidateAsync(dto);

        result.ShouldHaveValidationErrorFor(x => x.CategoryId)
              .WithErrorMessage("CategoryId is invalid or does not exist.");
    }

    [Fact]
    public async Task CourseValidator_EmptyCategoryId_CategoryIdError()
    {
        var dto = GetValidDto();
        dto.CategoryId = Guid.Empty;

        var result = await _validator.TestValidateAsync(dto);

        result.ShouldHaveValidationErrorFor(x => x.CategoryId)
              .WithErrorMessage("CategoryId is required and cannot be empty.");
    }

    [Fact]
    public async Task CourseValidator_ZeroDuration_DurationError()
    {
        var dto = GetValidDto();
        dto.DurationInHours = 0;

        var result = await _validator.TestValidateAsync(dto);

        result.ShouldHaveValidationErrorFor(x => x.DurationInHours)
            .WithErrorMessage("DurationInHours must be greater than 0.");
    }

    [Fact]
    public async Task CourseValidation_InvalidLevel_LevelError()
    {
        var dto = GetValidDto();
        dto.Level = (CourseLevel)999;

        var result = await _validator.TestValidateAsync(dto);

        result.ShouldHaveValidationErrorFor(x => x.Level)
            .WithErrorMessage("Level must be a valid CourseLevel enum value.");
    }

    [Fact]
    public async Task CourseValidation_InvalidTagId_TagIdError()
    {
        var dto = GetValidDto();
        dto.TagIds = new HashSet<Guid> { _validTagId, Guid.NewGuid() }; // second is invalid

        var result = await _validator.TestValidateAsync(dto);

        var error = result.Errors.FirstOrDefault(e => e.PropertyName == "TagIds");
        Assert.NotNull(error);
        Assert.Contains("do not exist", error.ErrorMessage);
    }

}
