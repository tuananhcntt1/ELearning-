using System.Linq.Expressions;
using ELearningAPI.Application.DTOs.QuizAnswer;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Validators;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using FluentAssertions;
using FluentValidation;
using FluentValidation.TestHelper;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.Validators.QuizAnswerValidator;

public class UpdateQuizAnswerValidatorTests
{
  private readonly UpdateQuizAnswerValidator _validator;
  private readonly Mock<IUnitOfWork> _mockUow;
  private readonly Mock<IRepository<QuizQuestion, Guid>> _questionRepo;
  private readonly Mock<IRepository<QuizAnswer, Guid>> _answerRepo;

  public UpdateQuizAnswerValidatorTests()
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

    _validator = new UpdateQuizAnswerValidator(_mockUow.Object);
  }

  [Fact]
  public async Task Id_IsEmpty_ShouldHaveError()
  {
    // Arrange
    var dto = new UpdateQuizAnswerDto
    {
      Id = Guid.Empty,
      AnswerText = "Updated answer text"
    };

    // First test the NotEmpty rule directly
    var emptyValidator = new InlineValidator<UpdateQuizAnswerDto>();
    emptyValidator.RuleFor(x => x.Id).NotEmpty().WithMessage("Quiz Answer ID is required.");

    var emptyResult = emptyValidator.TestValidate(dto);
    emptyResult.ShouldHaveValidationErrorFor(x => x.Id)
               .WithErrorMessage("Quiz Answer ID is required.");

    // Then verify that our actual validator throws the expected exception
    await Assert.ThrowsAsync<BadRequestException>(
        async () => await _validator.TestValidateAsync(dto));
  }

  [Fact]
  public async Task Id_NotFound_ShouldThrowException()
  {
    // Arrange
    var answerId = Guid.NewGuid();

    _answerRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new List<QuizAnswer>().AsQueryable());

    var dto = new UpdateQuizAnswerDto
    {
      Id = answerId,
      AnswerText = "Updated answer text"
    };

    // Act & Assert
    await Assert.ThrowsAsync<BadRequestException>(
        async () => await _validator.TestValidateAsync(dto));
  }

  [Fact]
  public async Task QuestionId_NotFound_ShouldThrowException()
  {
    // Arrange
    var answerId = Guid.NewGuid();
    var questionId = Guid.NewGuid();

    // Set up existing answer
    _answerRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new[] { new QuizAnswer { Id = answerId } }.AsQueryable());

    _answerRepo
        .Setup(r => r.GetByIdAsync(answerId, It.IsAny<System.Linq.Expressions.Expression<Func<QuizAnswer, object>>[]>()))
        .ReturnsAsync(new QuizAnswer { Id = answerId });

    // But no matching question
    _questionRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new List<QuizQuestion>().AsQueryable());

    var dto = new UpdateQuizAnswerDto
    {
      Id = answerId,
      QuestionId = questionId,
      AnswerText = "Updated answer text"
    };

    // Act & Assert
    await Assert.ThrowsAsync<BadRequestException>(
        async () => await _validator.TestValidateAsync(dto));
  }

  [Fact]
  public async Task AnswerText_IsEmpty_ShouldHaveError()
  {
    // Arrange
    var answerId = Guid.NewGuid();

    _answerRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new[] { new QuizAnswer { Id = answerId } }.AsQueryable());

    var dto = new UpdateQuizAnswerDto
    {
      Id = answerId,
      AnswerText = ""
    };

    // Act
    var result = await _validator.TestValidateAsync(dto);

    // Assert
    result.ShouldHaveValidationErrorFor(x => x.AnswerText)
          .WithErrorMessage("Answer text is required.");
  }
  [Fact]
  public async Task SetToCorrect_AnotherCorrectAnswerExists_ShouldHaveError()
  {
    // Arrange
    var answerId = Guid.NewGuid();
    var questionId = Guid.NewGuid();

    // Setup answer repository
    _answerRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new[]
        {
            // The answer being updated
            new QuizAnswer
            {
                Id = answerId,
                QuestionId = questionId,
                AnswerText = "Answer to update",
                IsCorrect = false
            },
            // Another answer for the same question that's already correct
            new QuizAnswer
            {
                Id = Guid.NewGuid(), // Different ID
                QuestionId = questionId,
                AnswerText = "Existing correct answer",
                IsCorrect = true
            }
        }.AsQueryable());

    // Setup answer repository GetById
    _answerRepo
        .Setup(r => r.GetByIdAsync(answerId))
        .ReturnsAsync(new QuizAnswer
        {
          Id = answerId,
          QuestionId = questionId,
          AnswerText = "Answer to update",
          IsCorrect = false
        });

    var dto = new UpdateQuizAnswerDto
    {
      Id = answerId,
      IsCorrect = true // Trying to set this answer to correct
    };

    // Act
    var result = await _validator.TestValidateAsync(dto);

    // Assert - Check for validation error on the model level (empty property name)
    result.ShouldHaveValidationErrorFor(string.Empty)
          .WithErrorMessage("This question already has a correct answer.");
  }
  [Fact]
  public async Task SetToCorrect_NoOtherCorrectAnswerExists_ShouldNotHaveAnyErrors()
  {
    // Arrange
    var answerId = Guid.NewGuid();
    var questionId = Guid.NewGuid();

    // Current answer being updated
    var currentAnswer = new QuizAnswer
    {
      Id = answerId,
      QuestionId = questionId,
      AnswerText = "Current answer",
      IsCorrect = false
    };

    // Other answers that are not correct
    var otherAnswer = new QuizAnswer
    {
      Id = Guid.NewGuid(),
      QuestionId = questionId,
      AnswerText = "Another answer",
      IsCorrect = false
    };

    _answerRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new[] { currentAnswer, otherAnswer }.AsQueryable());

    _answerRepo
        .Setup(r => r.GetByIdAsync(answerId, It.IsAny<System.Linq.Expressions.Expression<Func<QuizAnswer, object>>[]>()))
        .ReturnsAsync(currentAnswer);

    _questionRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new[] { new QuizQuestion { Id = questionId } }.AsQueryable());

    var dto = new UpdateQuizAnswerDto
    {
      Id = answerId,
      AnswerText = "Updated answer text",
      IsCorrect = true // Setting to correct is allowed when no other answer is correct
    };

    // Act
    var result = await _validator.TestValidateAsync(dto);

    // Assert
    result.ShouldNotHaveAnyValidationErrors();
  }

  [Fact]
  public async Task KeepingCorrect_ShouldNotHaveAnyErrors()
  {
    // Arrange
    var answerId = Guid.NewGuid();
    var questionId = Guid.NewGuid();

    // Current answer that's already correct
    var currentAnswer = new QuizAnswer
    {
      Id = answerId,
      QuestionId = questionId,
      AnswerText = "Current correct answer",
      IsCorrect = true
    };

    _answerRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new[] { currentAnswer }.AsQueryable());

    _answerRepo
        .Setup(r => r.GetByIdAsync(answerId, It.IsAny<System.Linq.Expressions.Expression<Func<QuizAnswer, object>>[]>()))
        .ReturnsAsync(currentAnswer);

    var dto = new UpdateQuizAnswerDto
    {
      Id = answerId,
      AnswerText = "Updated text for correct answer",
      IsCorrect = true // Keeping it correct should be allowed
    };

    // Act
    var result = await _validator.TestValidateAsync(dto);

    // Assert
    result.ShouldNotHaveAnyValidationErrors();
  }

  [Fact]
  public async Task SetToIncorrect_ShouldNotHaveAnyErrors()
  {
    // Arrange
    var answerId = Guid.NewGuid();
    var questionId = Guid.NewGuid();

    // Current answer that's correct
    var currentAnswer = new QuizAnswer
    {
      Id = answerId,
      QuestionId = questionId,
      AnswerText = "Current correct answer",
      IsCorrect = true
    };

    _answerRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new[] { currentAnswer }.AsQueryable());

    _answerRepo
        .Setup(r => r.GetByIdAsync(answerId, It.IsAny<System.Linq.Expressions.Expression<Func<QuizAnswer, object>>[]>()))
        .ReturnsAsync(currentAnswer);

    var dto = new UpdateQuizAnswerDto
    {
      Id = answerId,
      AnswerText = "Updated answer text",
      IsCorrect = false // Setting to incorrect is always allowed
    };

    // Act
    var result = await _validator.TestValidateAsync(dto);

    // Assert
    result.ShouldNotHaveAnyValidationErrors();
  }

  [Fact]
  public async Task ValidUpdateWithChangedQuestion_ShouldNotHaveAnyErrors()
  {
    // Arrange
    var answerId = Guid.NewGuid();
    var oldQuestionId = Guid.NewGuid();
    var newQuestionId = Guid.NewGuid();

    // Current answer in old question
    var currentAnswer = new QuizAnswer
    {
      Id = answerId,
      QuestionId = oldQuestionId,
      AnswerText = "Current answer",
      IsCorrect = false
    };

    _answerRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new[] { currentAnswer }.AsQueryable());

    _answerRepo
        .Setup(r => r.GetByIdAsync(answerId, It.IsAny<System.Linq.Expressions.Expression<Func<QuizAnswer, object>>[]>()))
        .ReturnsAsync(currentAnswer);

    _questionRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new[] {
                new QuizQuestion { Id = oldQuestionId },
                new QuizQuestion { Id = newQuestionId }
        }.AsQueryable());

    var dto = new UpdateQuizAnswerDto
    {
      Id = answerId,
      QuestionId = newQuestionId,
      AnswerText = "Updated answer text",
      IsCorrect = true // First correct answer for the new question
    };

    // Act
    var result = await _validator.TestValidateAsync(dto);

    // Assert
    result.ShouldNotHaveAnyValidationErrors();
  }
}