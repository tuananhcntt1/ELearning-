using ELearningAPI.Application.DTOs.Quiz;
using ELearningAPI.Application.DTOs.QuizAnswer;
using ELearningAPI.Application.DTOs.QuizQuestion;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using FluentValidation;

namespace ELearningAPI.Application.Validators
{
    public class CreateQuizValidator : BaseValidator<CreateQuizDto>
    {
        public CreateQuizValidator(IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            RuleFor(q => q.Title)
                .NotEmpty()
                .WithMessage("Title is required.")
                .MinimumLength(3)
                .WithMessage("Title must be at least 3 characters long.");

            RuleFor(q => q.TimeLimit)
                .GreaterThan(0)
                .WithMessage("Time limit must be greater than 0.");

            RuleFor(q => q.TotalQuestion)
                .GreaterThan(0)
                .WithMessage("Total questions must be greater than 0.");

            RuleFor(q => q.PassingScore)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Passing score must be 0 or greater.");

            RuleFor(q => q.SectionId)
                .NotEmpty()
                .WithMessage("Section ID is required.")
                .MustAsync(
                    async (sectionId, cancellation) =>
                        await EntityExistsAsync<Section>(sectionId, "Section")
                )
                .WithMessage("The specified Section does not exist.");
        }
    }

    public class UpdateQuizValidator : BaseValidator<UpdateQuizDto>
    {
        public UpdateQuizValidator(IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            RuleFor(q => q.Id)
                .NotEmpty()
                .WithMessage("Quiz ID is required.")
                .MustAsync(async (id, cancellation) => await EntityExistsAsync<Quiz>(id, "Quiz"));

            RuleFor(q => q.Title)
                .MinimumLength(3)
                .WithMessage("Title must be at least 3 characters long.")
                .When(q => !string.IsNullOrEmpty(q.Title));

            RuleFor(q => q.TimeLimit)
                .GreaterThan(0)
                .WithMessage("Time limit must be greater than 0.")
                .When(q => q.TimeLimit.HasValue);

            RuleFor(q => q.PassingScore)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Passing score must be 0 or greater.")
                .When(q => q.PassingScore.HasValue);
        }
    }

    public class CreateQuizWithDetailsValidator : BaseValidator<CreateQuizWithDetailsDto>
    {
        public CreateQuizWithDetailsValidator(IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            RuleFor(q => q.Title)
                .NotEmpty()
                .WithMessage("Title is required.")
                .MinimumLength(3)
                .WithMessage("Title must be at least 3 characters long.");

            RuleFor(q => q.TimeLimit)
                .GreaterThan(0)
                .WithMessage("Time limit must be greater than 0.");

            RuleFor(q => q.PassingScore)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Passing score must be 0 or greater.");

            RuleFor(q => q.SectionId)
                .NotEmpty()
                .WithMessage("Section ID is required.")
                .MustAsync(
                    async (sectionId, cancellation) =>
                        await EntityExistsAsync<Section>(sectionId, "Section")
                )
                .WithMessage("The specified Section does not exist.");

            RuleFor(q => q.QuizQuestions)
                .NotEmpty()
                .WithMessage("At least one question is required.");

            RuleForEach(q => q.QuizQuestions)
                .SetValidator(new CreateQuizQuestionForQuizValidator());
        }
    }

    public class UpdateQuizWithDetailsValidator : BaseValidator<UpdateQuizWithDetailsDto>
    {
        public UpdateQuizWithDetailsValidator(IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            RuleFor(q => q.Id)
                .NotEmpty()
                .WithMessage("Quiz ID is required.")
                .MustAsync(async (id, cancellation) => await EntityExistsAsync<Quiz>(id, "Quiz"))
                .WithMessage("The specified Quiz does not exist.");

            RuleFor(q => q.Title)
                .MinimumLength(3)
                .WithMessage("Title must be at least 3 characters long.")
                .When(q => !string.IsNullOrEmpty(q.Title));

            RuleFor(q => q.TimeLimit)
                .GreaterThan(0)
                .WithMessage("Time limit must be greater than 0.")
                .When(q => q.TimeLimit.HasValue);

            RuleFor(q => q.PassingScore)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Passing score must be 0 or greater.")
                .When(q => q.PassingScore.HasValue);

            RuleForEach(q => q.QuizQuestions)
                .SetValidator(new UpdateQuizQuestionWithDetailsValidator());
        }
    }

    public class CreateQuizQuestionForQuizValidator
        : AbstractValidator<CreateQuizQuestionForQuizDto>
    {
        public CreateQuizQuestionForQuizValidator()
        {
            RuleFor(qq => qq.Question)
                .NotEmpty()
                .WithMessage("Question is required.")
                .MinimumLength(5)
                .WithMessage("Question must be at least 5 characters long.");

            RuleFor(qq => qq.Points).GreaterThan(0).WithMessage("Points must be greater than 0.");

            RuleFor(qq => qq.QuizAnswers)
                .NotEmpty()
                .WithMessage("At least one answer is required per question.");
            RuleFor(qq => qq.QuizAnswers)
                .Must(answers => answers.Any(a => a.IsCorrect))
                .WithMessage("At least one answer must be marked as correct.")
                .When(qq => qq.QuizAnswers != null && qq.QuizAnswers.Any());

            RuleFor(qq => qq.QuizAnswers)
                .Must(answers => answers.Count(a => a.IsCorrect) <= 1)
                .WithMessage("Only one answer can be marked as correct per question.")
                .When(qq => qq.QuizAnswers != null && qq.QuizAnswers.Any());

            RuleForEach(qq => qq.QuizAnswers)
                .SetValidator(new CreateQuizAnswerForQuestionValidator());
        }
    }

    public class UpdateQuizQuestionWithDetailsValidator
        : AbstractValidator<UpdateQuizQuestionWithDetailsDto>
    {
        public UpdateQuizQuestionWithDetailsValidator()
        {
            RuleFor(qq => qq.Question)
                .MinimumLength(5)
                .WithMessage("Question must be at least 5 characters long.")
                .When(qq => !string.IsNullOrEmpty(qq.Question));

            RuleFor(qq => qq.Points)
                .GreaterThan(0)
                .WithMessage("Points must be greater than 0.")
                .When(qq => qq.Points.HasValue);

            RuleFor(qq => qq.QuizAnswers)
                .NotEmpty()
                .WithMessage("At least one answer is required per question.")
                .When(qq => qq.QuizAnswers != null);
            RuleFor(qq => qq.QuizAnswers)
                .Must(answers => answers.Any(a => a.IsCorrect == true))
                .WithMessage("At least one answer must be marked as correct.")
                .When(qq => qq.QuizAnswers != null && qq.QuizAnswers.Any());

            RuleFor(qq => qq.QuizAnswers)
                .Must(answers => answers.Count(a => a.IsCorrect == true) <= 1)
                .WithMessage("Only one answer can be marked as correct per question.")
                .When(qq => qq.QuizAnswers != null && qq.QuizAnswers.Any());

            RuleForEach(qq => qq.QuizAnswers)
                .SetValidator(new UpdateQuizAnswerWithDetailsValidator());
        }
    }

    public class CreateQuizAnswerForQuestionValidator
        : AbstractValidator<CreateQuizAnswerForQuestionDto>
    {
        public CreateQuizAnswerForQuestionValidator()
        {
            RuleFor(qa => qa.AnswerText).NotEmpty().WithMessage("Answer text is required.");
        }
    }

    public class UpdateQuizAnswerWithDetailsValidator
        : AbstractValidator<UpdateQuizAnswerWithDetailsDto>
    {
        public UpdateQuizAnswerWithDetailsValidator()
        {
            RuleFor(qa => qa.AnswerText)
                .NotEmpty()
                .WithMessage("Answer text is required.")
                .When(qa => qa.AnswerText != null);
        }
    }
}
