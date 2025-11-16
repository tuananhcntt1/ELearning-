using ELearningAPI.Application.Common;
using ELearningAPI.Application.DTOs.User;
using FluentValidation.TestHelper;
using static ELearningAPI.Application.Validators.UserValidator;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.Validators.UserValidator;

public class UpdateUserValidatorTests
{
    private readonly UpdateUserValidator _validator;

    public UpdateUserValidatorTests()
    {
        _validator = new UpdateUserValidator();
    }

    [Fact]
    public void FullName_TooLong_ShouldHaveValidationError()
    {
        // Arrange
        var dto = new UpdateProfileDto(new string('A', 201), null, null);

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.FullName)
              .WithErrorMessage("Full name must not exceed 200 characters.");
    }

    [Fact]
    public void Address_TooLong_ShouldHaveValidationError()
    {
        // Arrange
        var dto = new UpdateProfileDto(null, null, new string('A', 301));

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Address)
              .WithErrorMessage("Address must not exceed 300 characters.");
    }

    [Fact]
    public void DateOfBirth_Invalid_ShouldHaveValidationError()
    {
        // Arrange - Try with DateTime.MinValue which should definitely fail validation
        var dto = new UpdateProfileDto(null, DateTime.MinValue, null);

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.DateOfBirth)
              .WithErrorMessage(DateTimeHelper.GetAgeValidationMessage());
    }

    [Fact]
    public void DateOfBirth_Null_ShouldNotHaveValidationError()
    {
        // Arrange
        var dto = new UpdateProfileDto(null, null, null);

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.DateOfBirth);
    }

    [Fact]
    public void Valid_Update_ShouldNotHaveAnyErrors()
    {
        // Arrange
        var dto = new UpdateProfileDto(
            "Updated Name",
            DateTime.Now.AddYears(-30), // Assuming this is a valid age
            "123 New Address St"
        );

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void EmptyDto_ShouldNotHaveAnyErrors()
    {
        // Arrange
        var dto = new UpdateProfileDto(null, null, null);

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}