using ELearningAPI.Application.DTOs.UserQuiz;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using FluentValidation;

namespace ELearningAPI.Application.Validators
{
    public class CreateUserQuizValidator : BaseValidator<CreateUserQuizDto>
    {
        public CreateUserQuizValidator(IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            RuleFor(uq => uq.QuizId)
                .NotEmpty()
                .WithMessage("Quiz ID is required.")
                .MustAsync(
                    async (sectionId, cancellation) =>
                        await EntityExistsAsync<Quiz>(sectionId, "Quiz")
                )
                .WithMessage("Quiz does not exist.");
        }
    }

    public class UpdateUserQuizValidator : BaseValidator<UpdateUserQuizDto>
    {
        public UpdateUserQuizValidator(IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            RuleFor(uq => uq.Id)
                .NotEmpty()
                .WithMessage("User quiz ID is required.")
                .MustAsync(
                    async (id, cancellation) => await EntityExistsAsync<UserQuiz>(id, "User Quiz")
                )
                .WithMessage("User quiz does not exist.");

            RuleFor(uq => uq.Score)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Score must be greater than or equal to 0.")
                .When(uq => uq.Score.HasValue);

            RuleFor(uq => uq.CorrectAnswers)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Correct answers must be greater than or equal to 0.")
                .When(uq => uq.CorrectAnswers.HasValue);

            RuleFor(uq => uq.TimeSpentInSeconds)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Time spent must be greater than or equal to 0.")
                .When(uq => uq.TimeSpentInSeconds.HasValue);
        }
    }

    public class UserQuizSubmissionValidator : BaseValidator<UserQuizSubmissionDto>
    {
        public UserQuizSubmissionValidator(IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            RuleFor(uqs => uqs.UserQuizId)
                .NotEmpty()
                .WithMessage("User quiz ID is required.")
                .MustAsync(
                    async (id, cancellation) => await EntityExistsAsync<UserQuiz>(id, "User Quiz")
                )
                .WithMessage("User quiz does not exist.");

            RuleFor(uqs => uqs.TimeSpentInSeconds)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Time spent must be greater than or equal to 0.");

            RuleFor(uqs => uqs.Answers).NotEmpty().WithMessage("At least one answer is required.");

            RuleForEach(uqs => uqs.Answers)
                .SetValidator(new QuizAnswerSubmissionValidator(unitOfWork));
        }
    }

    public class QuizAnswerSubmissionValidator : BaseValidator<QuizAnswerSubmissionDto>
    {
        public QuizAnswerSubmissionValidator(IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            RuleFor(qas => qas.QuestionId)
                .NotEmpty()
                .WithMessage("Question ID is required.")
                .MustAsync(
                    async (id, cancellation) =>
                        await EntityExistsAsync<QuizQuestion>(id, "Quiz Question")
                )
                .WithMessage("Question does not exist.");
        }
    }
}
