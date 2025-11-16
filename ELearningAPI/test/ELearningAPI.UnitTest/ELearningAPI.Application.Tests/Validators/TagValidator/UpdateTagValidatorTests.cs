using ELearningAPI.Application.DTOs.Tag;
using ELearningAPI.Application.Validators;
using FluentValidation.TestHelper;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.Validators.TagValidator
{
    public class UpdateTagValidatorTests
    {
        private readonly UpdateTagValidator _validator;

        public UpdateTagValidatorTests()
        {
            _validator = new UpdateTagValidator();
        }

        [Fact]
        public async Task ValidateAsync_WhenNameIsNull_ReturnsValidationError()
        {
            var dto = new UpdateTagDto { Name = null };
            var result = await _validator.TestValidateAsync(dto);
            result.ShouldHaveValidationErrorFor(t => t.Name)
                  .WithErrorMessage("Name is required.");
        }

        [Fact]
        public async Task ValidateAsync_WhenNameIsEmpty_ReturnsValidationError()
        {
            var dto = new UpdateTagDto { Name = "" };
            var result = await _validator.TestValidateAsync(dto);
            result.ShouldHaveValidationErrorFor(t => t.Name)
                  .WithErrorMessage("Name is required.");
        }

        [Fact]
        public async Task ValidateAsync_WhenNameExceedsMaxLength_ReturnsValidationError()
        {
            var dto = new UpdateTagDto { Name = new string('a', 51) };
            var result = await _validator.TestValidateAsync(dto);
            result.ShouldHaveValidationErrorFor(t => t.Name)
                  .WithErrorMessage("Name cannot exceed 50 characters.");
        }

        [Fact]
        public async Task ValidateAsync_WhenNameIsValid_ReturnsNoValidationError()
        {
            var dto = new UpdateTagDto { Name = "Updated Valid Name" };
            var result = await _validator.TestValidateAsync(dto);
            result.ShouldNotHaveValidationErrorFor(t => t.Name);
        }
    }
}
