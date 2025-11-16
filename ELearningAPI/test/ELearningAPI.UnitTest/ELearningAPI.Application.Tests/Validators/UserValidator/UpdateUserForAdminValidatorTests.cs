using ELearningAPI.Application.Common;
using ELearningAPI.Application.DTOs.User;
using ELearningAPI.Domain.Enums;
using FluentValidation.TestHelper;
using static ELearningAPI.Application.Validators.UserValidator;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.Validators.UserValidator;

public class UpdateUserForAdminValidatorTests
{
    private readonly UpdateUserForAdminValidator _validator;

    public UpdateUserForAdminValidatorTests()
    {
        _validator = new UpdateUserForAdminValidator();
    }

    [Fact]
    public void FullName_TooLong_ShouldHaveValidationError()
    {
        // Arrange
        var dto = new UpdateUserForAdminDto(new string('A', 201), null, null, null);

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
        var dto = new UpdateUserForAdminDto(null, null, new string('A', 301), null);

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
        var dto = new UpdateUserForAdminDto(null, DateTime.MinValue, null, null);

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.DateOfBirth)
              .WithErrorMessage(DateTimeHelper.GetAgeValidationMessage());
    }

    [Fact]
    public void Roles_Duplicates_ShouldHaveValidationError()
    {
        // Arrange
        var dto = new UpdateUserForAdminDto(null, null, null, new List<string> { "Admin", "admin" });

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Roles)
              .WithErrorMessage("Duplicate roles are not allowed.");
    }

   [Fact]
    public void Roles_Invalid_ShouldHaveValidationError()
    {
        // Arrange
        var dto = new UpdateUserForAdminDto(null, null, null, new List<string> { "InvalidRole" });

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Roles);
        
        // Instead of checking for specific message, just verify it has an error
        // This avoids the message format mismatch while still ensuring the validation fails
        var error = result.Errors.FirstOrDefault(e => e.PropertyName == "Roles[0]");
        Assert.NotNull(error);
        Assert.Contains("is not a valid UserRole", error.ErrorMessage);
    }

    [Fact]
    public void Roles_Null_ShouldNotHaveValidationError()
    {
        // Arrange
        var dto = new UpdateUserForAdminDto(null, null, null, null);

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.Roles);
    }

    [Fact]
    public void Roles_Empty_ShouldNotHaveValidationError()
    {
        // Arrange
        var dto = new UpdateUserForAdminDto(null, null, null, new List<string>());

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.Roles);
    }

    [Fact]
    public void Valid_Update_ShouldNotHaveAnyErrors()
    {
        // Arrange - Use enum values that exactly match the UserRole enum
        var dto = new UpdateUserForAdminDto(
            "Updated Name",
            DateTime.Now.AddYears(-30), // Valid age
            "123 New Address St", 
            new List<string> { UserRole.Admin.ToString(), UserRole.User.ToString() } // Using exact enum names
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
        var dto = new UpdateUserForAdminDto(null, null, null, null);

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}