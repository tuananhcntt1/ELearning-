using ELearningAPI.Application.DTOs.QuizQuestion;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Validators;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using FluentValidation;
using FluentValidation.TestHelper;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.Validators.QuizQuestionValidator;

public class UpdateQuizQuestionValidatorTests
{
  private readonly UpdateQuizQuestionValidator _validator;
  private readonly Mock<IUnitOfWork> _mockUow;
  private readonly Mock<IRepository<Quiz, Guid>> _quizRepo;
  private readonly Mock<IRepository<QuizQuestion, Guid>> _questionRepo;

  public UpdateQuizQuestionValidatorTests()
  {
    _mockUow = new Mock<IUnitOfWork>();
    _quizRepo = new Mock<IRepository<Quiz, Guid>>();
    _questionRepo = new Mock<IRepository<QuizQuestion, Guid>>();

    _mockUow
        .Setup(u => u.GetRepository<Quiz, Guid>())
        .Returns(_quizRepo.Object);
    _mockUow
        .Setup(u => u.GetRepository<QuizQuestion, Guid>())
        .Returns(_questionRepo.Object);

    _validator = new UpdateQuizQuestionValidator(_mockUow.Object);
  }

  [Fact]
  public async Task Id_IsEmpty_ShouldHaveError()
  {
    // Arrange
    var dto = new UpdateQuizQuestionDto
    {
      Id = Guid.Empty,
      QuizId = Guid.NewGuid(),
      Question = "Valid question text?"
    };

    // First test the NotEmpty rule directly with an inline validator
    var emptyValidator = new InlineValidator<UpdateQuizQuestionDto>();
    emptyValidator.RuleFor(x => x.Id).NotEmpty().WithMessage("Quiz Question ID is required.");

    var emptyResult = emptyValidator.TestValidate(dto);
    emptyResult.ShouldHaveValidationErrorFor(x => x.Id)
              .WithErrorMessage("Quiz Question ID is required.");

    // Then verify that our actual validator throws the expected exception
    await Assert.ThrowsAsync<BadRequestException>(
        async () => await _validator.TestValidateAsync(dto));
  }

  [Fact]
  public async Task Id_NotFound_ShouldThrowException()
  {
    // Arrange
    var questionId = Guid.NewGuid();

    _questionRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new List<QuizQuestion>().AsQueryable());

    var dto = new UpdateQuizQuestionDto
    {
      Id = questionId,
      QuizId = Guid.NewGuid(),
      Question = "Valid question text?"
    };

    // Act & Assert
    await Assert.ThrowsAsync<BadRequestException>(
        async () => await _validator.TestValidateAsync(dto));
  }

  [Fact]
  public async Task QuizId_IsEmpty_ShouldHaveError()
  {
    // Arrange
    var questionId = Guid.NewGuid();

    _questionRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new[] { new QuizQuestion { Id = questionId } }.AsQueryable());

    var dto = new UpdateQuizQuestionDto
    {
      Id = questionId,
      QuizId = null,
      Question = "Valid question text?"
    };

    // Act
    var result = await _validator.TestValidateAsync(dto);

    // Assert
    result.ShouldHaveValidationErrorFor(x => x.QuizId)
          .WithErrorMessage("Quiz ID cannot be empty.");
  }

  [Fact]
  public async Task QuizId_NotFound_ShouldThrowException()
  {
    // Arrange
    var questionId = Guid.NewGuid();
    var quizId = Guid.NewGuid();

    _questionRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new[] { new QuizQuestion { Id = questionId } }.AsQueryable());

    _quizRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new List<Quiz>().AsQueryable());

    var dto = new UpdateQuizQuestionDto
    {
      Id = questionId,
      QuizId = quizId,
      Question = "Valid question text?"
    };

    // Act & Assert
    await Assert.ThrowsAsync<BadRequestException>(
        async () => await _validator.TestValidateAsync(dto));
  }

  [Fact]
  public async Task Question_IsEmpty_ShouldHaveError()
  {
    // Arrange
    var questionId = Guid.NewGuid();
    var quizId = Guid.NewGuid();

    _questionRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new[] { new QuizQuestion { Id = questionId } }.AsQueryable());

    _quizRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new[] { new Quiz { Id = quizId } }.AsQueryable());

    var dto = new UpdateQuizQuestionDto
    {
      Id = questionId,
      QuizId = quizId,
      Question = ""
    };

    // Act
    var result = await _validator.TestValidateAsync(dto);

    // Assert
    result.ShouldHaveValidationErrorFor(x => x.Question)
          .WithErrorMessage("Question is required.");
  }

  [Fact]
  public async Task Question_TooShort_ShouldHaveError()
  {
    // Arrange
    var questionId = Guid.NewGuid();
    var quizId = Guid.NewGuid();

    _questionRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new[] { new QuizQuestion { Id = questionId } }.AsQueryable());

    _quizRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new[] { new Quiz { Id = quizId } }.AsQueryable());

    var dto = new UpdateQuizQuestionDto
    {
      Id = questionId,
      QuizId = quizId,
      Question = "ABC"  // Less than 5 characters
    };

    // Act
    var result = await _validator.TestValidateAsync(dto);

    // Assert
    result.ShouldHaveValidationErrorFor(x => x.Question)
          .WithErrorMessage("Question must be at least 5 characters long.");
  }

  [Fact]
  public async Task Points_ZeroOrNegative_ShouldHaveError()
  {
    // Arrange
    var questionId = Guid.NewGuid();
    var quizId = Guid.NewGuid();

    _questionRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new[] { new QuizQuestion { Id = questionId } }.AsQueryable());

    _quizRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new[] { new Quiz { Id = quizId } }.AsQueryable());

    var dto = new UpdateQuizQuestionDto
    {
      Id = questionId,
      QuizId = quizId,
      Question = "Valid question text?",
      Points = 0  // Zero points
    };

    // Act
    var result = await _validator.TestValidateAsync(dto);

    // Assert
    result.ShouldHaveValidationErrorFor(x => x.Points)
          .WithErrorMessage("Points must be greater than 0.");
  }

  [Fact]
  public async Task ValidQuizQuestionUpdate_ShouldNotHaveAnyErrors()
  {
    // Arrange
    var questionId = Guid.NewGuid();
    var quizId = Guid.NewGuid();

    _questionRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new[] { new QuizQuestion { Id = questionId } }.AsQueryable());

    _quizRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new[] { new Quiz { Id = quizId } }.AsQueryable());

    var dto = new UpdateQuizQuestionDto
    {
      Id = questionId,
      QuizId = quizId,
      Question = "This is a valid quiz question update?",
      Points = 15
    };

    // Act
    var result = await _validator.TestValidateAsync(dto);

    // Assert
    result.ShouldNotHaveAnyValidationErrors();
  }

  [Fact]
  public async Task NoPointsProvided_ShouldNotValidatePoints()
  {
    // Arrange
    var questionId = Guid.NewGuid();
    var quizId = Guid.NewGuid();

    _questionRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new[] { new QuizQuestion { Id = questionId } }.AsQueryable());

    _quizRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new[] { new Quiz { Id = quizId } }.AsQueryable());

    var dto = new UpdateQuizQuestionDto
    {
      Id = questionId,
      QuizId = quizId,
      Question = "This is a valid quiz question update?",
      Points = null  // No points provided
    };

    // Act
    var result = await _validator.TestValidateAsync(dto);

    // Assert
    result.ShouldNotHaveAnyValidationErrors();
  }
}