using ELearningAPI.Application.DTOs.Course;
using ELearningAPI.Application.DTOs.Lesson;
using ELearningAPI.Application.DTOs.Section;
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
using System.Xml.Schema;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.Validators.CourseValidator;

public class CreateCourseValidatorTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly CreateCourseValidator _validator;

    public CreateCourseValidatorTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();

        // Mock category repo for valid CategoryId
        var categoryId = Guid.NewGuid();
        var categoryRepo = new Mock<IRepository<Category, Guid>>();
        categoryRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new List<Category> { new Category { Id = categoryId } }.AsQueryable());

        _unitOfWorkMock.Setup(u => u.GetRepository<Category, Guid>()).Returns(categoryRepo.Object);

        _validator = new CreateCourseValidator(_unitOfWorkMock.Object);
    }

    [Fact]
    public async Task CourseValidator_ValidCourse_NoError()
    {
        var model = GetValidCreateCourseDto();
        var result = await _validator.TestValidateAsync(model);
        result.ShouldNotHaveValidationErrorFor(c => c.Title);
        result.ShouldNotHaveValidationErrorFor(c => c.ShortDescription);
        result.ShouldNotHaveValidationErrorFor(x => x.CategoryId);
        result.ShouldNotHaveValidationErrorFor(c => c.DurationInHours);
        result.ShouldNotHaveValidationErrorFor(c => c.Level);
        result.ShouldNotHaveValidationErrorFor(c => c.Sections);
        result.ShouldNotHaveValidationErrorFor(c => c.TagIds);
    }

    [Fact]
    public async Task CourseValidator_EmptyTitle_TitleError()
    {
        //Arrange
        var model = GetValidCreateCourseDto();
        model.Title = string.Empty;
        var result = await _validator.TestValidateAsync(model);
        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Title);
        var failure = result.Errors.FirstOrDefault();
        Assert.NotNull(failure);
        Assert.Contains("Title is required.", failure.ErrorMessage);
    }

    [Fact]
    public async Task CourseValidator_TitleTooLong_TitleError()
    {
        //Arrange
        var model = GetValidCreateCourseDto();
        model.Title = new string('a',300);
        var result = await _validator.TestValidateAsync(model);
        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Title);
        var failure = result.Errors.FirstOrDefault();
        Assert.NotNull(failure);
        Assert.Contains("Title must not exceed 200 characters.", failure.ErrorMessage);
    }

    [Fact]
    public async Task CourseValidator_CategoryIdNotExists_CategoryIdError()
    {
        //Arrange
        var model = GetValidCreateCourseDto();
        model.CategoryId = Guid.NewGuid();

        //Act
        var result = await _validator.TestValidateAsync(model);

        //Assert
        result.ShouldHaveValidationErrorFor(x => x.CategoryId);
        var failure = result.Errors.FirstOrDefault();
        Assert.NotNull(failure);
        Assert.Contains("CategoryId is invalid or does not exist.", failure.ErrorMessage);
    }
    [Fact]
    public async Task CourseValidator_CategoryId_CategoryIdError()
    {
        //Arrange
        var model = GetValidCreateCourseDto();
        model.CategoryId = Guid.Empty;

        //Act
        var result = await _validator.TestValidateAsync(model);

        //Assert
        result.ShouldHaveValidationErrorFor(x => x.CategoryId);
        var failure = result.Errors.FirstOrDefault();
        Assert.NotNull(failure);
        Assert.Contains("CategoryId is required and cannot be empty.", failure.ErrorMessage);
    }

    [Fact]
    public async Task CourseValidator_InvalidTagIds_Error()//Should_HaveError_When_TagIdsContainInvalid()
    {
        // Arrange
        var model = GetValidCreateCourseDto();
        model.TagIds.Add(Guid.NewGuid()); //Add a new non existent Tag id
        // Act
        var result = await _validator.TestValidateAsync(model);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.TagIds);
        var failure = result.Errors.FirstOrDefault(f => f.PropertyName == "TagIds");
        Assert.NotNull(failure);
        Assert.Contains("These TagIds do not exist:", failure.ErrorMessage);
    }

    [Fact] public async Task CourseValidator_ZeroHourDuration_DurationError()
    {
        //Arrage
        var dto = GetValidCreateCourseDto();
        dto.DurationInHours = 0;
        //Act
        var result = await _validator.TestValidateAsync(dto);

        //Assert
        result.ShouldHaveValidationErrorFor(x =>x.DurationInHours);
        var failure = result.Errors.FirstOrDefault(f => f.PropertyName == "DurationInHours");
        Assert.NotNull(failure);
        Assert.Contains("DurationInHours must be greater than 0.",failure.ErrorMessage);
    }

    [Fact]
    public async Task CourseValidator_InvalidLevel_ErrorForCourseLevel()
    {
        // Arrange
        var model = GetValidCreateCourseDto();

        // Act
        model.Level = (CourseLevel)100;
        var result = await _validator.TestValidateAsync(model);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Level);
        var failure = result.Errors.FirstOrDefault();
        Assert.NotNull(failure);
        Assert.Contains("Level must be a valid CourseLevel enum value.", failure.ErrorMessage);
    }

    private CreateCourseDto GetValidCreateCourseDto()
    {
        var validCategoryId = Guid.NewGuid();
        var validTagId = Guid.NewGuid();

        // Mock the repo results to match this DTO
        var categoryRepo = new Mock<IRepository<Category, Guid>>();
        categoryRepo.Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new List<Category> { new Category { Id = validCategoryId } }.AsQueryable());
        _unitOfWorkMock.Setup(u => u.GetRepository<Category, Guid>())
            .Returns(categoryRepo.Object);

        var tagRepo = new Mock<IRepository<Tag, Guid>>();
        tagRepo.Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new List<Tag> { new Tag { Id = validTagId } }.AsQueryable());
        _unitOfWorkMock.Setup(u => u.GetRepository<Tag, Guid>())
            .Returns(tagRepo.Object);

        return new CreateCourseDto
        {
            Title = "Valid Course",
            ShortDescription = "Short and sweet",
            CategoryId = validCategoryId,
            DurationInHours = 5,
            Level = CourseLevel.Beginner,
            TagIds = new HashSet<Guid> { validTagId }
            
        };
    }

}
