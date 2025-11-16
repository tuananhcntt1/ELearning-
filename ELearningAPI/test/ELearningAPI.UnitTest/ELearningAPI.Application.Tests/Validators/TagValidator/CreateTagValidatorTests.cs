using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Application.DTOs.Tag;
using ELearningAPI.Application.Validators;
using FluentValidation.TestHelper;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.Validators.TagValidator
{
    public class CreateTagValidatorTests
    {
        private readonly CreateTagValidator _validator;

        public CreateTagValidatorTests()
        {
            _validator = new CreateTagValidator();
        }

        [Fact]
        public async Task ValidateAsync_WhenNameIsNull_ReturnsValidationError()
        {
            var dto = new CreateTagDto { Name = null };
            var result = await _validator.TestValidateAsync(dto);
            result.ShouldHaveValidationErrorFor(t => t.Name)
                  .WithErrorMessage("Name is required.");
        }

        [Fact]
        public async Task ValidateAsync_WhenNameIsEmpty_ReturnsValidationError()
        {
            var dto = new CreateTagDto { Name = "" };
            var result = await _validator.TestValidateAsync(dto);
            result.ShouldHaveValidationErrorFor(t => t.Name)
                  .WithErrorMessage("Name is required.");
        }

        [Fact]
        public async Task ValidateAsync_WhenNameExceedsMaxLength_ReturnsValidationError()
        {
            var dto = new CreateTagDto { Name = new string('a', 51) };
            var result = await _validator.TestValidateAsync(dto);
            result.ShouldHaveValidationErrorFor(t => t.Name)
                  .WithErrorMessage("Name cannot exceed 50 characters.");
        }

        [Fact]
        public async Task ValidateAsync_WhenNameIsValid_ReturnsNoValidationError()
        {
            var dto = new CreateTagDto { Name = "Valid Tag Name" };
            var result = await _validator.TestValidateAsync(dto);
            result.ShouldNotHaveValidationErrorFor(t => t.Name);
        }
    }
}
