using ELearningAPI.Application.DTOs.Category;
using ELearningAPI.Application.Validators;
using FluentValidation.TestHelper;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.Validators.CategoryValidator;

public class CreateCategoryValidatorTests
{
    private readonly CreateCategoryValidator _validator;

    public CreateCategoryValidatorTests()
    {
        _validator = new CreateCategoryValidator();
    }

    [Fact]
    public async Task Name_IsEmpty_ShouldHaveValidationError()
    {
        // Arrange
        var dto = new CreateCategoryDto { Name = "" };

        // Act
        var result = await _validator.TestValidateAsync(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Name)
              .WithErrorMessage("Name is required.");
    }

    [Fact]
    public async Task Name_TooLong_ShouldHaveValidationError()
    {
        // Arrange
        var longName = new string('A', 101);
        var dto = new CreateCategoryDto { Name = longName };

        // Act
        var result = await _validator.TestValidateAsync(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Name)
              .WithErrorMessage("Name cannot exceed 100 characters.");
    }

    [Fact]
    public async Task Valid_Category_ShouldNotHaveAnyErrors()
    {
        // Arrange
        var dto = new CreateCategoryDto { Name = "Test Category" };

        // Act
        var result = await _validator.TestValidateAsync(dto);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}