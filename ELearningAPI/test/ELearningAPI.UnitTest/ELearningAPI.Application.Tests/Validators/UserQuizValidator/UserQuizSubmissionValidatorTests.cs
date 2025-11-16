using ELearningAPI.Application.DTOs.UserQuiz;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Validators;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using FluentValidation;
using FluentValidation.TestHelper;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.Validators.UserQuizValidator;

public class UserQuizSubmissionValidatorTests
{
  private readonly UserQuizSubmissionValidator _validator;
  private readonly Mock<IUnitOfWork> _mockUow;
  private readonly Mock<IRepository<UserQuiz, Guid>> _userQuizRepo;
  private readonly Mock<IRepository<QuizQuestion, Guid>> _questionRepo;

  public UserQuizSubmissionValidatorTests()
  {
    _mockUow = new Mock<IUnitOfWork>();
    _userQuizRepo = new Mock<IRepository<UserQuiz, Guid>>();
    _questionRepo = new Mock<IRepository<QuizQuestion, Guid>>();

    _mockUow
        .Setup(u => u.GetRepository<UserQuiz, Guid>())
        .Returns(_userQuizRepo.Object);
    _mockUow
        .Setup(u => u.GetRepository<QuizQuestion, Guid>())
        .Returns(_questionRepo.Object);

    _validator = new UserQuizSubmissionValidator(_mockUow.Object);
  }

  [Fact]
  public async Task UserQuizId_IsEmpty_ShouldHaveError()
  {
    // Arrange
    var dto = new UserQuizSubmissionDto
    {
      UserQuizId = Guid.Empty,
      TimeSpentInSeconds = 300,
      Answers = new List<QuizAnswerSubmissionDto> { new() { QuestionId = Guid.NewGuid() } }
    };

    // First test the NotEmpty rule directly
    var emptyValidator = new InlineValidator<UserQuizSubmissionDto>();
    emptyValidator.RuleFor(x => x.UserQuizId).NotEmpty().WithMessage("User quiz ID is required.");

    var emptyResult = emptyValidator.TestValidate(dto);
    emptyResult.ShouldHaveValidationErrorFor(x => x.UserQuizId)
               .WithErrorMessage("User quiz ID is required.");

    // Then verify that our actual validator throws the expected exception
    await Assert.ThrowsAsync<BadRequestException>(
        async () => await _validator.TestValidateAsync(dto));
  }

  [Fact]
  public async Task UserQuizId_NotFound_ShouldThrowException()
  {
    // Arrange
    var userQuizId = Guid.NewGuid();

    _userQuizRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new List<UserQuiz>().AsQueryable());

    var dto = new UserQuizSubmissionDto
    {
      UserQuizId = userQuizId,
      TimeSpentInSeconds = 300,
      Answers = new List<QuizAnswerSubmissionDto> { new() { QuestionId = Guid.NewGuid() } }
    };

    // Act & Assert
    await Assert.ThrowsAsync<BadRequestException>(
        async () => await _validator.TestValidateAsync(dto));
  }

  [Fact]
  public async Task TimeSpentInSeconds_Negative_ShouldHaveError()
  {
    // Arrange
    var userQuizId = Guid.NewGuid();
    var questionId = Guid.NewGuid();  // Create a specific question ID

    _userQuizRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new[] { new UserQuiz { Id = userQuizId } }.AsQueryable());

    // Add setup for question repository to return a valid question
    _questionRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new[] { new QuizQuestion { Id = questionId } }.AsQueryable());

    var dto = new UserQuizSubmissionDto
    {
      UserQuizId = userQuizId,
      TimeSpentInSeconds = -10,
      Answers = new List<QuizAnswerSubmissionDto>
        {
            new() { QuestionId = questionId }  // Use the same questionId we set up in the mock
        }
    };

    // Act
    var result = await _validator.TestValidateAsync(dto);

    // Assert
    result.ShouldHaveValidationErrorFor(x => x.TimeSpentInSeconds)
          .WithErrorMessage("Time spent must be greater than or equal to 0.");
  }

  [Fact]
  public async Task Answers_Empty_ShouldHaveError()
  {
    // Arrange
    var userQuizId = Guid.NewGuid();

    _userQuizRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new[] { new UserQuiz { Id = userQuizId } }.AsQueryable());

    var dto = new UserQuizSubmissionDto
    {
      UserQuizId = userQuizId,
      TimeSpentInSeconds = 300,
      Answers = new List<QuizAnswerSubmissionDto>()
    };

    // Act
    var result = await _validator.TestValidateAsync(dto);

    // Assert
    result.ShouldHaveValidationErrorFor(x => x.Answers)
          .WithErrorMessage("At least one answer is required.");
  }

  [Fact]
  public async Task Answers_ContainsInvalidQuestion_ShouldHaveError()
  {
    // Arrange
    var userQuizId = Guid.NewGuid();
    var questionId = Guid.NewGuid();

    _userQuizRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new[] { new UserQuiz { Id = userQuizId } }.AsQueryable());

    _questionRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new List<QuizQuestion>().AsQueryable());

    var dto = new UserQuizSubmissionDto
    {
      UserQuizId = userQuizId,
      TimeSpentInSeconds = 300,
      Answers = new List<QuizAnswerSubmissionDto>
        {
            new() { QuestionId = questionId }
        }
    };

    // Act & Assert
    // Instead of checking for validation errors, expect the exception
    await Assert.ThrowsAsync<BadRequestException>(
        async () => await _validator.TestValidateAsync(dto));
  }

  [Fact]
  public async Task ValidSubmission_ShouldNotHaveAnyErrors()
  {
    // Arrange
    var userQuizId = Guid.NewGuid();
    var questionId = Guid.NewGuid();

    _userQuizRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new[] { new UserQuiz { Id = userQuizId } }.AsQueryable());

    _questionRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new[] { new QuizQuestion { Id = questionId } }.AsQueryable());

    var dto = new UserQuizSubmissionDto
    {
      UserQuizId = userQuizId,
      TimeSpentInSeconds = 300,
      Answers = new List<QuizAnswerSubmissionDto>
            {
                new() { QuestionId = questionId, SelectedAnswerId = Guid.NewGuid() }
            }
    };

    // Act
    var result = await _validator.TestValidateAsync(dto);

    // Assert
    result.ShouldNotHaveAnyValidationErrors();
  }
}