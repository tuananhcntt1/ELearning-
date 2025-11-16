using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Application.DTOs.QuizAnswer;
using ELearningAPI.Application.Validators;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.Validators.QuizAnswerValidator
{
    public class UpdateQuizAnswerWithDetailsValidatorTests
    {
        private readonly UpdateQuizAnswerWithDetailsValidator _validator;

        public UpdateQuizAnswerWithDetailsValidatorTests()
        {
            _validator = new UpdateQuizAnswerWithDetailsValidator();
        }

        [Fact]
        public void Validate_WhenAnswerTextIsNull_ShouldPassValidation()
        {
            // Arrange
            var dto = new UpdateQuizAnswerWithDetailsDto { AnswerText = null };

            // Act
            var result = _validator.Validate(dto);

            // Assert
            Assert.True(result.IsValid);
            Assert.Empty(result.Errors);
        }

        [Fact]
        public void Validate_WhenAnswerTextIsEmpty_ShouldReturnValidationError()
        {
            // Arrange
            var dto = new UpdateQuizAnswerWithDetailsDto { AnswerText = "" };

            // Act
            var result = _validator.Validate(dto);

            // Assert
            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == "AnswerText" && e.ErrorMessage == "Answer text is required.");
        }

        [Fact]
        public void Validate_WhenAnswerTextIsValid_ShouldPassValidation()
        {
            // Arrange
            var dto = new UpdateQuizAnswerWithDetailsDto { AnswerText = "Updated Answer" };

            // Act
            var result = _validator.Validate(dto);

            // Assert
            Assert.True(result.IsValid);
            Assert.Empty(result.Errors);
        }
    }
}
