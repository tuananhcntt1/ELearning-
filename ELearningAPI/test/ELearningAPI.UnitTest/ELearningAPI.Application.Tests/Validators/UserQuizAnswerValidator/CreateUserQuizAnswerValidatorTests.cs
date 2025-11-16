using ELearningAPI.Application.DTOs.UserQuizAnswer;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Validators;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using FluentValidation.TestHelper;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.Validators.UserQuizAnswerValidator;

public class CreateUserQuizAnswerValidatorTests
{
  private readonly CreateUserQuizAnswerValidator _validator;
  private readonly Mock<IUnitOfWork> _mockUow;
  private readonly Mock<IRepository<UserQuiz, Guid>> _userQuizRepo;
  private readonly Mock<IRepository<QuizAnswer, Guid>> _quizAnswerRepo;

  public CreateUserQuizAnswerValidatorTests()
  {
    _mockUow = new Mock<IUnitOfWork>();
    _userQuizRepo = new Mock<IRepository<UserQuiz, Guid>>();
    _quizAnswerRepo = new Mock<IRepository<QuizAnswer, Guid>>();

    _mockUow
        .Setup(u => u.GetRepository<UserQuiz, Guid>())
        .Returns(_userQuizRepo.Object);
    _mockUow
        .Setup(u => u.GetRepository<QuizAnswer, Guid>())
        .Returns(_quizAnswerRepo.Object);

    _validator = new CreateUserQuizAnswerValidator(_mockUow.Object);
  }

  [Fact]
  public async Task UserQuizId_IsEmpty_ShouldHaveError()
  {
    // Arrange
    var dto = new CreateUserQuizAnswerDto
    {
      UserQuizId = Guid.Empty,
      QuizAnswerId = Guid.NewGuid()
    };

    // Add this: Mock the repository to return an entity with empty GUID
    _userQuizRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new[] { new UserQuiz { Id = Guid.Empty } }.AsQueryable());

    _quizAnswerRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new[] { new QuizAnswer { Id = dto.QuizAnswerId } }.AsQueryable());

    // Act
    var result = await _validator.TestValidateAsync(dto);

    // Assert
    result.ShouldHaveValidationErrorFor(x => x.UserQuizId)
          .WithErrorMessage("User quiz ID is required.");
  }

  [Fact]
  public async Task UserQuizId_NotFound_ShouldThrowException()
  {
    // Arrange
    var dto = new CreateUserQuizAnswerDto
    {
      UserQuizId = Guid.NewGuid(),
      QuizAnswerId = Guid.NewGuid()
    };

    _userQuizRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(Enumerable.Empty<UserQuiz>().AsQueryable());

    _quizAnswerRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new[] { new QuizAnswer { Id = dto.QuizAnswerId } }.AsQueryable());

    // Act & Assert
    await Assert.ThrowsAsync<BadRequestException>(() =>
        _validator.TestValidateAsync(dto));
  }

  [Fact]
  public async Task QuizAnswerId_IsEmpty_ShouldHaveError()
  {
    // Arrange
    var dto = new CreateUserQuizAnswerDto
    {
      UserQuizId = Guid.NewGuid(),
      QuizAnswerId = Guid.Empty
    };

    _userQuizRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new[] { new UserQuiz { Id = dto.UserQuizId } }.AsQueryable());

    // Mock the repository to return an entity with empty GUID
    // This is required because BaseValidator.EntityExistsAsync throws
    // a BadRequestException for non-existent entities
    _quizAnswerRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new[] { new QuizAnswer { Id = Guid.Empty } }.AsQueryable());

    // Act
    var result = await _validator.TestValidateAsync(dto);

    // Assert
    result.ShouldHaveValidationErrorFor(x => x.QuizAnswerId)
          .WithErrorMessage("Quiz answer ID is required.");
  }

  [Fact]
  public async Task QuizAnswerId_NotFound_ShouldThrowException()
  {
    // Arrange
    var dto = new CreateUserQuizAnswerDto
    {
      UserQuizId = Guid.NewGuid(),
      QuizAnswerId = Guid.NewGuid()
    };

    _userQuizRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new[] { new UserQuiz { Id = dto.UserQuizId } }.AsQueryable());

    _quizAnswerRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(Enumerable.Empty<QuizAnswer>().AsQueryable());

    // Act & Assert
    await Assert.ThrowsAsync<BadRequestException>(() =>
        _validator.TestValidateAsync(dto));
  }

  [Fact]
  public async Task ValidUserQuizAnswer_ShouldNotHaveAnyErrors()
  {
    // Arrange
    var dto = new CreateUserQuizAnswerDto
    {
      UserQuizId = Guid.NewGuid(),
      QuizAnswerId = Guid.NewGuid()
    };

    _userQuizRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new[] { new UserQuiz { Id = dto.UserQuizId } }.AsQueryable());

    _quizAnswerRepo
        .Setup(r => r.GetQueryAsync())
        .ReturnsAsync(new[] { new QuizAnswer { Id = dto.QuizAnswerId } }.AsQueryable());

    // Act
    var result = await _validator.TestValidateAsync(dto);

    // Assert
    result.ShouldNotHaveAnyValidationErrors();
  }
}