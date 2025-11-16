using ELearningAPI.Application.DTOs.UserQuizAnswer;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using FluentValidation;

namespace ELearningAPI.Application.Validators
{
    public class CreateUserQuizAnswerValidator : BaseValidator<CreateUserQuizAnswerDto>
    {
        public CreateUserQuizAnswerValidator(IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            RuleFor(uqa => uqa.UserQuizId)
                .NotEmpty()
                .WithMessage("User quiz ID is required.")
                .MustAsync(
                    async (userQuizId, cancellation) =>
                        await EntityExistsAsync<UserQuiz>(userQuizId)
                )
                .WithMessage("The specified User Quiz does not exist.");

            RuleFor(uqa => uqa.QuizAnswerId)
                .NotEmpty()
                .WithMessage("Quiz answer ID is required.")
                .MustAsync(
                    async (quizAnswerId, cancellation) =>
                        await EntityExistsAsync<QuizAnswer>(quizAnswerId, "Quiz Answer")
                )
                .WithMessage("The specified Quiz Answer does not exist.");
        }
    }

    public class UpdateUserQuizAnswerValidator : BaseValidator<UpdateUserQuizAnswerDto>
    {
        public UpdateUserQuizAnswerValidator(IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            RuleFor(uqa => uqa.Id)
                .NotEmpty()
                .WithMessage("User Quiz Answer ID is required.")
                .MustAsync(
                    async (id, cancellation) =>
                        await EntityExistsAsync<UserQuizAnswer>(id, "User Quiz Answer")
                )
                .WithMessage("The specified User Quiz Answer does not exist.");

            RuleFor(uqa => uqa.UserQuizId)
                .NotEmpty()
                .WithMessage("User quiz ID is required.")
                .MustAsync(
                    async (userQuizId, cancellation) =>
                        userQuizId.HasValue
                        && await EntityExistsAsync<UserQuiz>(userQuizId.Value, "User Quiz")
                )
                .WithMessage("The specified User Quiz does not exist.")
                .When(uqa => uqa.UserQuizId.HasValue);

            RuleFor(uqa => uqa.QuizAnswerId)
                .NotEmpty()
                .WithMessage("Quiz answer ID is required.")
                .MustAsync(
                    async (quizAnswerId, cancellation) =>
                        quizAnswerId.HasValue
                        && await EntityExistsAsync<QuizAnswer>(quizAnswerId.Value, "Quiz Answer")
                )
                .WithMessage("The specified Quiz Answer does not exist.")
                .When(uqa => uqa.QuizAnswerId.HasValue);
        }
    }
}
