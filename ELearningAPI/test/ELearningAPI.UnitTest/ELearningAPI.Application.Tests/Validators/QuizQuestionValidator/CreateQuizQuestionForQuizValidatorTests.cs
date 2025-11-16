using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Application.DTOs.QuizAnswer;
using ELearningAPI.Application.DTOs.QuizQuestion;
using ELearningAPI.Application.Validators;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.Validators.QuizQuestionValidator
{
    public class CreateQuizQuestionForQuizValidatorTests
    {
        private readonly CreateQuizQuestionForQuizValidator _validator;

        public CreateQuizQuestionForQuizValidatorTests()
        {
            _validator = new CreateQuizQuestionForQuizValidator();
        }

        [Fact]
        public void Validate_WhenQuestionIsEmpty_ShouldReturnValidationError()
        {
            var dto = new CreateQuizQuestionForQuizDto
            {
                Question = "",
                Points = 1,
                QuizAnswers = new List<CreateQuizAnswerForQuestionDto>
            {
                new() { AnswerText = "Answer", IsCorrect = true }
            }
            };

            var result = _validator.Validate(dto);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == "Question" && e.ErrorMessage == "Question is required.");
        }

        [Fact]
        public void Validate_WhenQuestionIsTooShort_ShouldReturnValidationError()
        {
            var dto = new CreateQuizQuestionForQuizDto
            {
                Question = "abc",
                Points = 1,
                QuizAnswers = new List<CreateQuizAnswerForQuestionDto>
            {
                new() { AnswerText = "Answer", IsCorrect = true }
            }
            };

            var result = _validator.Validate(dto);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == "Question" && e.ErrorMessage == "Question must be at least 5 characters long.");
        }

        [Fact]
        public void Validate_WhenPointsIsZero_ShouldReturnValidationError()
        {
            var dto = new CreateQuizQuestionForQuizDto
            {
                Question = "Valid Question?",
                Points = 0,
                QuizAnswers = new List<CreateQuizAnswerForQuestionDto>
            {
                new() { AnswerText = "Answer", IsCorrect = true }
            }
            };

            var result = _validator.Validate(dto);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == "Points" && e.ErrorMessage == "Points must be greater than 0.");
        }

        [Fact]
        public void Validate_WhenQuizAnswersIsEmpty_ShouldReturnValidationError()
        {
            var dto = new CreateQuizQuestionForQuizDto
            {
                Question = "Valid Question?",
                Points = 5,
                QuizAnswers = new List<CreateQuizAnswerForQuestionDto>()
            };

            var result = _validator.Validate(dto);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == "QuizAnswers" && e.ErrorMessage == "At least one answer is required per question.");
        }

        [Fact]
        public void Validate_WhenNoCorrectAnswer_ShouldReturnValidationError()
        {
            var dto = new CreateQuizQuestionForQuizDto
            {
                Question = "Valid Question?",
                Points = 5,
                QuizAnswers = new List<CreateQuizAnswerForQuestionDto>
            {
                new() { AnswerText = "Answer 1", IsCorrect = false },
                new() { AnswerText = "Answer 2", IsCorrect = false }
            }
            };

            var result = _validator.Validate(dto);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.ErrorMessage == "At least one answer must be marked as correct.");
        }

        [Fact]
        public void Validate_WhenMultipleCorrectAnswers_ShouldReturnValidationError()
        {
            var dto = new CreateQuizQuestionForQuizDto
            {
                Question = "Valid Question?",
                Points = 5,
                QuizAnswers = new List<CreateQuizAnswerForQuestionDto>
            {
                new() { AnswerText = "Answer 1", IsCorrect = true },
                new() { AnswerText = "Answer 2", IsCorrect = true }
            }
            };

            var result = _validator.Validate(dto);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.ErrorMessage == "Only one answer can be marked as correct per question.");
        }

        [Fact]
        public void Validate_WhenAnswerTextIsEmptyInQuizAnswers_ShouldReturnValidationError()
        {
            var dto = new CreateQuizQuestionForQuizDto
            {
                Question = "Valid Question?",
                Points = 5,
                QuizAnswers = new List<CreateQuizAnswerForQuestionDto>
            {
                new() { AnswerText = "", IsCorrect = true }
            }
            };

            var result = _validator.Validate(dto);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == "QuizAnswers[0].AnswerText" && e.ErrorMessage == "Answer text is required.");
        }

        [Fact]
        public void Validate_WhenAllFieldsValid_ShouldPassValidation()
        {
            var dto = new CreateQuizQuestionForQuizDto
            {
                Question = "Valid Question?",
                Points = 5,
                QuizAnswers = new List<CreateQuizAnswerForQuestionDto>
            {
                new() { AnswerText = "Answer 1", IsCorrect = true },
                new() { AnswerText = "Answer 2", IsCorrect = false }
            }
            };

            var result = _validator.Validate(dto);

            Assert.True(result.IsValid);
        }
    }
}
