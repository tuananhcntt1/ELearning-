using ELearningAPI.Application.DTOs.QuizQuestion;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using FluentValidation;

namespace ELearningAPI.Application.Validators
{
    public class CreateQuizQuestionValidator : BaseValidator<CreateQuizQuestionDto>
    {
        public CreateQuizQuestionValidator(IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            RuleFor(qq => qq.QuizId)
                .NotEmpty()
                .WithMessage("Quiz ID is required.")
                .MustAsync(
                    async (quizId, cancellation) => await EntityExistsAsync<Quiz>(quizId, "Quiz")
                )
                .WithMessage("This message won't be used as 404 will be thrown.");

            RuleFor(qq => qq.Question)
                .NotEmpty()
                .WithMessage("Question is required.")
                .MinimumLength(5)
                .WithMessage("Question must be at least 5 characters long.");

            RuleFor(qq => qq.Points).GreaterThan(0).WithMessage("Points must be greater than 0.");
        }
    }

    public class UpdateQuizQuestionValidator : BaseValidator<UpdateQuizQuestionDto>
    {
        public UpdateQuizQuestionValidator(IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            RuleFor(qq => qq.Id)
                .NotEmpty()
                .WithMessage("Quiz Question ID is required.")
                .MustAsync(
                    async (id, cancellation) =>
                        await EntityExistsAsync<QuizQuestion>(id, "Quiz Question")
                )
                .WithMessage("The specified Quiz Question does not exist.");

            RuleFor(qq => qq.QuizId)
                .NotEmpty()
                .WithMessage("Quiz ID cannot be empty.")
                .MustAsync(
                    async (quizId, cancellation) =>
                        quizId.HasValue && await EntityExistsAsync<Quiz>(quizId.Value, "Quiz")
                )
                .WithMessage("The specified Quiz does not exist.");

            RuleFor(qq => qq.Question)
                .NotEmpty()
                .WithMessage("Question is required.")
                .MinimumLength(5)
                .WithMessage("Question must be at least 5 characters long.");

            RuleFor(qq => qq.Points)
                .GreaterThan(0)
                .WithMessage("Points must be greater than 0.")
                .When(qq => qq.Points.HasValue);
        }
    }
}
