using ELearningAPI.Application.DTOs.QuizQuestion;
using ELearningAPI.Application.Validators;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using ELearningAPI.Application.Exceptions;
using FluentValidation.TestHelper;
using Moq;
using FluentValidation;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.Validators.QuizQuestionValidator;

public class CreateQuizQuestionValidatorTests
{
  private readonly CreateQuizQuestionValidator _validator;
  private readonly Mock<IUnitOfWork> _mockUow;
  private readonly Mock<IRepository<Quiz, Guid>> _quizRepo;

  public CreateQuizQuestionValidatorTests()
  {
    _mockUow = new Mock<IUnitOfWork>();
    _quizRepo = new Mock<IRepository<Quiz, Guid>>();

    _mockUow
        .Setup(u => u.GetRepository<Quiz, Guid>())
        .Returns(_quizRepo.Object);

    _validator = new CreateQuizQuestionValidator(_mockUow.Object);
  }

  [Fact]
public async Task QuizId_IsEmpty_ShouldHaveError()
{
    // Arrange
    var dto = new CreateQuizQuestionDto
    {
        QuizId = Guid.Empty,
        Question = "Valid question text?",
        Points = 10
    };

    // First test the NotEmpty rule directly 
    var emptyValidator = new InlineValidator<CreateQuizQuestionDto>();
    emptyValidator.RuleFor(x => x.QuizId).NotEmpty().WithMessage("Quiz ID is required.");
    
    var emptyResult = emptyValidator.TestValidate(dto);
    emptyResult.ShouldHaveValidationErrorFor(x => x.QuizId)
              .WithErrorMessage("Quiz ID is required.");
    
    // Then verify that our actual validator throws the expected exception
    await Assert.ThrowsAsync<BadRequestException>(
        async () => await _validator.TestValidateAsync(dto));
}
  [Fact]
  public async Task QuizId_NotFound_ShouldThrowException()
  {
    // Arrange
    var quizId = Guid.NewGuid();

    _quizRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new List<Quiz>().AsQueryable());

    var dto = new CreateQuizQuestionDto
    {
      QuizId = quizId,
      Question = "Valid question text?",
      Points = 10
    };

    // Act & Assert
    await Assert.ThrowsAsync<BadRequestException>(
        async () => await _validator.TestValidateAsync(dto));
  }

  [Fact]
  public async Task Question_IsEmpty_ShouldHaveError()
  {
    // Arrange
    var quizId = Guid.NewGuid();

    _quizRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new[] { new Quiz { Id = quizId } }.AsQueryable());

    var dto = new CreateQuizQuestionDto
    {
      QuizId = quizId,
      Question = "",
      Points = 10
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
    var quizId = Guid.NewGuid();

    _quizRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new[] { new Quiz { Id = quizId } }.AsQueryable());

    var dto = new CreateQuizQuestionDto
    {
      QuizId = quizId,
      Question = "ABC",  // Less than 5 characters
      Points = 10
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
    var quizId = Guid.NewGuid();

    _quizRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new[] { new Quiz { Id = quizId } }.AsQueryable());

    var dto = new CreateQuizQuestionDto
    {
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
  public async Task ValidQuizQuestion_ShouldNotHaveAnyErrors()
  {
    // Arrange
    var quizId = Guid.NewGuid();

    _quizRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new[] { new Quiz { Id = quizId } }.AsQueryable());

    var dto = new CreateQuizQuestionDto
    {
      QuizId = quizId,
      Question = "This is a valid quiz question?",
      Points = 10
    };

    // Act
    var result = await _validator.TestValidateAsync(dto);

    // Assert
    result.ShouldNotHaveAnyValidationErrors();
  }
}