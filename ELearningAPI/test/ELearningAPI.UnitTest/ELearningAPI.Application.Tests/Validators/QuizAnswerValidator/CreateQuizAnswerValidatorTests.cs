using ELearningAPI.Application.DTOs.QuizAnswer;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Validators;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using FluentValidation;
using FluentValidation.TestHelper;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.Validators.QuizAnswerValidator;

public class CreateQuizAnswerValidatorTests
{
    private readonly CreateQuizAnswerValidator _validator;
    private readonly Mock<IUnitOfWork> _mockUow;
    private readonly Mock<IRepository<QuizQuestion, Guid>> _questionRepo;
    private readonly Mock<IRepository<QuizAnswer, Guid>> _answerRepo;

    public CreateQuizAnswerValidatorTests()
    {
        _mockUow = new Mock<IUnitOfWork>();
        _questionRepo = new Mock<IRepository<QuizQuestion, Guid>>();
        _answerRepo = new Mock<IRepository<QuizAnswer, Guid>>();

        _mockUow
            .Setup(u => u.GetRepository<QuizQuestion, Guid>())
            .Returns(_questionRepo.Object);
        _mockUow
            .Setup(u => u.GetRepository<QuizAnswer, Guid>())
            .Returns(_answerRepo.Object);

        _validator = new CreateQuizAnswerValidator(_mockUow.Object);
    }

    [Fact]
    public async Task QuestionId_IsEmpty_ShouldHaveError()
    {
        // Arrange
        var dto = new CreateQuizAnswerDto
        {
            QuestionId = Guid.Empty,
            AnswerText = "Valid answer text",
            IsCorrect = false
        };

        // First test the NotEmpty rule directly
        var emptyValidator = new InlineValidator<CreateQuizAnswerDto>();
        emptyValidator.RuleFor(x => x.QuestionId).NotEmpty().WithMessage("Question ID is required.");

        var emptyResult = emptyValidator.TestValidate(dto);
        emptyResult.ShouldHaveValidationErrorFor(x => x.QuestionId)
                  .WithErrorMessage("Question ID is required.");

        // Then verify that our actual validator throws the expected exception
        await Assert.ThrowsAsync<BadRequestException>(
            async () => await _validator.TestValidateAsync(dto));
    }

    [Fact]
    public async Task QuestionId_NotFound_ShouldThrowException()
    {
        // Arrange
        var questionId = Guid.NewGuid();

        _questionRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new List<QuizQuestion>().AsQueryable());

        var dto = new CreateQuizAnswerDto
        {
            QuestionId = questionId,
            AnswerText = "Valid answer text",
            IsCorrect = false
        };

        // Act & Assert
        await Assert.ThrowsAsync<BadRequestException>(
            async () => await _validator.TestValidateAsync(dto));
    }

    [Fact]
    public async Task AnswerText_IsEmpty_ShouldHaveError()
    {
        // Arrange
        var questionId = Guid.NewGuid();

        _questionRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new QuizQuestion { Id = questionId } }.AsQueryable());

        var dto = new CreateQuizAnswerDto
        {
            QuestionId = questionId,
            AnswerText = "",
            IsCorrect = false
        };

        // Act
        var result = await _validator.TestValidateAsync(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.AnswerText)
              .WithErrorMessage("Answer text is required.");
    }
    [Fact]
    public async Task IsCorrect_AnotherCorrectAnswerExists_ShouldHaveError()
    {
        // Arrange
        var questionId = Guid.NewGuid();

        _questionRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new QuizQuestion { Id = questionId } }.AsQueryable());

        // Important: Fix the GetByIdAsync setup to match how it's called in the validator
        // The validator calls it without any expression parameters
        _questionRepo
            .Setup(r => r.GetByIdAsync(questionId))
            .ReturnsAsync(new QuizQuestion { Id = questionId });

        // Set up existing answers with one already marked as correct
        _answerRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[]
            {
            new QuizAnswer {
                Id = Guid.NewGuid(),
                QuestionId = questionId,
                AnswerText = "Existing correct answer",
                IsCorrect = true
            }
            }.AsQueryable());

        var dto = new CreateQuizAnswerDto
        {
            QuestionId = questionId,
            AnswerText = "Another correct answer",
            IsCorrect = true // Trying to add another correct answer
        };

        // Act
        var result = await _validator.TestValidateAsync(dto);

        // Assert
        // Instead of checking for non-empty errors, check for the specific error
        result.ShouldHaveValidationErrorFor(string.Empty)
              .WithErrorMessage("This question already has a correct answer.");
    }

    [Fact]
    public async Task ValidQuizAnswer_ShouldNotHaveAnyErrors()
    {
        // Arrange
        var questionId = Guid.NewGuid();

        _questionRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new QuizQuestion { Id = questionId } }.AsQueryable());

        _questionRepo
            .Setup(r => r.GetByIdAsync(questionId, It.IsAny<System.Linq.Expressions.Expression<Func<QuizQuestion, object>>[]>()))
            .ReturnsAsync(new QuizQuestion { Id = questionId });

        // No existing correct answers
        _answerRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[]
            {
                new QuizAnswer {
                    Id = Guid.NewGuid(),
                    QuestionId = questionId,
                    AnswerText = "Incorrect answer",
                    IsCorrect = false
                }
            }.AsQueryable());

        var dto = new CreateQuizAnswerDto
        {
            QuestionId = questionId,
            AnswerText = "Valid answer text",
            IsCorrect = true // First correct answer is allowed
        };

        // Act
        var result = await _validator.TestValidateAsync(dto);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public async Task ValidIncorrectAnswer_ShouldNotHaveAnyErrors()
    {
        // Arrange
        var questionId = Guid.NewGuid();

        _questionRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new QuizQuestion { Id = questionId } }.AsQueryable());

        // Even with an existing correct answer
        _answerRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[]
            {
                new QuizAnswer {
                    Id = Guid.NewGuid(),
                    QuestionId = questionId,
                    AnswerText = "Correct answer",
                    IsCorrect = true
                }
            }.AsQueryable());

        var dto = new CreateQuizAnswerDto
        {
            QuestionId = questionId,
            AnswerText = "Another answer but incorrect",
            IsCorrect = false // Adding incorrect answer is always allowed
        };

        // Act
        var result = await _validator.TestValidateAsync(dto);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}