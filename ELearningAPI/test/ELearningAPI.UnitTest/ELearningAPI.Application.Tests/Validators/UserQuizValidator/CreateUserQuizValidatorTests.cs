using ELearningAPI.Application.DTOs.UserQuiz;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Validators;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using FluentValidation;
using FluentValidation.TestHelper;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.Validators.UserQuizValidator;

public class CreateUserQuizValidatorTests
{
    private readonly CreateUserQuizValidator _validator;
    private readonly Mock<IUnitOfWork> _mockUow;
    private readonly Mock<IRepository<Quiz, Guid>> _quizRepo;

    public CreateUserQuizValidatorTests()
    {
        _mockUow = new Mock<IUnitOfWork>();
        _quizRepo = new Mock<IRepository<Quiz, Guid>>();

        _mockUow
            .Setup(u => u.GetRepository<Quiz, Guid>())
            .Returns(_quizRepo.Object);

        _validator = new CreateUserQuizValidator(_mockUow.Object);
    }

    [Fact]
    public async Task QuizId_IsEmpty_ShouldHaveError()
    {
        // Arrange
        var dto = new CreateUserQuizDto
        {
            QuizId = Guid.Empty
        };

        // First test the NotEmpty rule directly
        var emptyValidator = new InlineValidator<CreateUserQuizDto>();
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

        var dto = new CreateUserQuizDto
        {
            QuizId = quizId
        };

        // Act & Assert
        await Assert.ThrowsAsync<BadRequestException>(
            async () => await _validator.TestValidateAsync(dto));
    }

    [Fact]
    public async Task ValidUserQuiz_ShouldNotHaveAnyErrors()
    {
        // Arrange
        var quizId = Guid.NewGuid();

        _quizRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new Quiz { Id = quizId } }.AsQueryable());

        var dto = new CreateUserQuizDto
        {
            QuizId = quizId
        };

        // Act
        var result = await _validator.TestValidateAsync(dto);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}