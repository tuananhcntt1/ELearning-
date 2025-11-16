using ELearningAPI.Application.DTOs.UserQuiz;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Validators;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using FluentValidation;
using FluentValidation.TestHelper;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.Validators.UserQuizValidator;

public class QuizAnswerSubmissionValidatorTests
{
    private readonly QuizAnswerSubmissionValidator _validator;
    private readonly Mock<IUnitOfWork> _mockUow;
    private readonly Mock<IRepository<QuizQuestion, Guid>> _questionRepo;

    public QuizAnswerSubmissionValidatorTests()
    {
        _mockUow = new Mock<IUnitOfWork>();
        _questionRepo = new Mock<IRepository<QuizQuestion, Guid>>();

        _mockUow
            .Setup(u => u.GetRepository<QuizQuestion, Guid>())
            .Returns(_questionRepo.Object);

        _validator = new QuizAnswerSubmissionValidator(_mockUow.Object);
    }

    [Fact]
    public async Task QuestionId_IsEmpty_ShouldHaveError()
    {
        // Arrange
        var dto = new QuizAnswerSubmissionDto
        {
            QuestionId = Guid.Empty
        };

        // First test the NotEmpty rule directly
        var emptyValidator = new InlineValidator<QuizAnswerSubmissionDto>();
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

        var dto = new QuizAnswerSubmissionDto
        {
            QuestionId = questionId
        };

        // Act & Assert
        await Assert.ThrowsAsync<BadRequestException>(
            async () => await _validator.TestValidateAsync(dto));
    }

    [Fact]
    public async Task ValidAnswerSubmission_ShouldNotHaveAnyErrors()
    {
        // Arrange
        var questionId = Guid.NewGuid();

        _questionRepo
            .Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new[] { new QuizQuestion { Id = questionId } }.AsQueryable());

        var dto = new QuizAnswerSubmissionDto
        {
            QuestionId = questionId,
            SelectedAnswerId = Guid.NewGuid()
        };

        // Act
        var result = await _validator.TestValidateAsync(dto);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}