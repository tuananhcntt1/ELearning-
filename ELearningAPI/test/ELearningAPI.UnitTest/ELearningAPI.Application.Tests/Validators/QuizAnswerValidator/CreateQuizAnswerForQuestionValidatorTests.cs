using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Application.DTOs.QuizAnswer;
using ELearningAPI.Application.Validators;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.Validators.QuizAnswerValidator
{
    public class CreateQuizAnswerForQuestionValidatorTests
    {
        private readonly CreateQuizAnswerForQuestionValidator _validator;

        public CreateQuizAnswerForQuestionValidatorTests()
        {
            _validator = new CreateQuizAnswerForQuestionValidator();
        }

        [Fact]
        public void Validate_WhenAnswerTextIsNull_ShouldReturnValidationError()
        {
            // Arrange
            var dto = new CreateQuizAnswerForQuestionDto { AnswerText = null };

            // Act
            var result = _validator.Validate(dto);

            // Assert
            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == "AnswerText" && e.ErrorMessage == "Answer text is required.");
        }

        [Fact]
        public void Validate_WhenAnswerTextIsEmpty_ShouldReturnValidationError()
        {
            // Arrange
            var dto = new CreateQuizAnswerForQuestionDto { AnswerText = "" };

            // Act
            var result = _validator.Validate(dto);

            // Assert
            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == "AnswerText" && e.ErrorMessage == "Answer text is required.");
        }

        [Fact]
        public void Validate_WhenAnswerTextIsValid_ShouldNotReturnAnyValidationErrors()
        {
            // Arrange
            var dto = new CreateQuizAnswerForQuestionDto { AnswerText = "Correct Answer" };

            // Act
            var result = _validator.Validate(dto);

            // Assert
            Assert.True(result.IsValid);
            Assert.Empty(result.Errors);
        }
    }
}
