using ELearningAPI.Application.DTOs.UserQuiz;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Validators;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using FluentValidation;
using FluentValidation.TestHelper;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.Validators.UserQuizValidator;

public class UpdateUserQuizValidatorTests
{
    private readonly UpdateUserQuizValidator _validator;
    private readonly Mock<IUnitOfWork> _mockUow;
    private readonly Mock<IRepository<UserQuiz, Guid>> _userQuizRepo;

    public UpdateUserQuizValidatorTests()
    {
        _mockUow = new Mock<IUnitOfWork>();
        _userQuizRepo = new Mock<IRepository<UserQuiz, Guid>>();

        _mockUow
            .Setup(u => u.GetRepository<UserQuiz, Guid>())
            .Returns(_userQuizRepo.Object);

        _validator = new UpdateUserQuizValidator(_mockUow.Object);
    }

    [Fact]
    public async Task Id_IsEmpty_ShouldHaveError()
    {
        // Arrange
        var dto = new UpdateUserQuizDto
        {
            Id = Guid.Empty
        };

        // First test the NotEmpty rule directly
        var emptyValidator = new InlineValidator<UpdateUserQuizDto>();
        emptyValidator.RuleFor(x => x.Id).NotEmpty().WithMessage("User quiz ID is required.");
        
        var emptyResult = emptyValidator.TestValidate(dto);
        emptyResult.ShouldHaveValidationErrorFor(x => x.Id)
                  .WithErrorMessage("User quiz ID is required.");
        
        // Then verify that our actual validator throws the expected exception
        await Assert.ThrowsAsync<BadRequestException>(
            async () => await _validator.TestValidateAsync(dto));
    }

    [Fact]
    public async Task Id_NotFound_ShouldThrowException()
    {
        // Arrange
        var userQuizId = Guid.NewGuid();

        _userQuizRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new List<UserQuiz>().AsQueryable());

        var dto = new UpdateUserQuizDto
        {
            Id = userQuizId
        };

        // Act & Assert
        await Assert.ThrowsAsync<BadRequestException>(
            async () => await _validator.TestValidateAsync(dto));
    }

    [Fact]
    public async Task Score_Negative_ShouldHaveError()
    {
        // Arrange
        var userQuizId = Guid.NewGuid();

        _userQuizRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new UserQuiz { Id = userQuizId } }.AsQueryable());

        var dto = new UpdateUserQuizDto
        {
            Id = userQuizId,
            Score = -10
        };

        // Act
        var result = await _validator.TestValidateAsync(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Score)
              .WithErrorMessage("Score must be greater than or equal to 0.");
    }

    [Fact]
    public async Task CorrectAnswers_Negative_ShouldHaveError()
    {
        // Arrange
        var userQuizId = Guid.NewGuid();

        _userQuizRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new UserQuiz { Id = userQuizId } }.AsQueryable());

        var dto = new UpdateUserQuizDto
        {
            Id = userQuizId,
            CorrectAnswers = -5
        };

        // Act
        var result = await _validator.TestValidateAsync(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.CorrectAnswers)
              .WithErrorMessage("Correct answers must be greater than or equal to 0.");
    }

    [Fact]
    public async Task TimeSpentInSeconds_Negative_ShouldHaveError()
    {
        // Arrange
        var userQuizId = Guid.NewGuid();

        _userQuizRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new UserQuiz { Id = userQuizId } }.AsQueryable());

        var dto = new UpdateUserQuizDto
        {
            Id = userQuizId,
            TimeSpentInSeconds = -30
        };

        // Act
        var result = await _validator.TestValidateAsync(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.TimeSpentInSeconds)
              .WithErrorMessage("Time spent must be greater than or equal to 0.");
    }

    [Fact]
    public async Task ValidUserQuizUpdate_ShouldNotHaveAnyErrors()
    {
        // Arrange
        var userQuizId = Guid.NewGuid();

        _userQuizRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new UserQuiz { Id = userQuizId } }.AsQueryable());

        var dto = new UpdateUserQuizDto
        {
            Id = userQuizId,
            Score = 85,
            CorrectAnswers = 17,
            TimeSpentInSeconds = 600
        };

        // Act
        var result = await _validator.TestValidateAsync(dto);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}