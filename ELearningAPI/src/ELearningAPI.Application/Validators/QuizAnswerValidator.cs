using ELearningAPI.Application.DTOs.QuizAnswer;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using FluentValidation;

namespace ELearningAPI.Application.Validators
{
    public class CreateQuizAnswerValidator : BaseValidator<CreateQuizAnswerDto>
    {
        public CreateQuizAnswerValidator(IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            RuleFor(qa => qa.QuestionId)
                .NotEmpty()
                .WithMessage("Question ID is required.")
                .MustAsync(
                    async (questionId, cancellation) =>
                        await EntityExistsAsync<QuizQuestion>(questionId, "Quiz Question")
                )
                .WithMessage("The specified Question does not exist.");
            RuleFor(qa => qa.AnswerText).NotEmpty().WithMessage("Answer text is required.");

            // Validate that only one correct answer per question is allowed
            RuleFor(qa => qa)
                .MustAsync(
                    async (dto, cancellation) =>
                    {
                        if (!dto.IsCorrect)
                            return true; // If this answer is not correct, no validation needed

                        var questionRepository = _unitOfWork.GetRepository<QuizQuestion, Guid>();
                        var question = await questionRepository.GetByIdAsync(dto.QuestionId);
                        if (question == null)
                            return true; // Question validation will handle this

                        var answerRepository = _unitOfWork.GetRepository<QuizAnswer, Guid>();
                        var existingAnswers = await answerRepository.GetQueryAsync();
                        var correctAnswersCount = existingAnswers.Count(a =>
                            a.QuestionId == dto.QuestionId && a.IsCorrect
                        );
                        return correctAnswersCount == 0; // No existing correct answer
                    }
                )
                .WithMessage("This question already has a correct answer.");
        }
    }

    public class UpdateQuizAnswerValidator : BaseValidator<UpdateQuizAnswerDto>
    {
        public UpdateQuizAnswerValidator(IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            RuleFor(qa => qa.Id)
                .NotEmpty()
                .WithMessage("Quiz Answer ID is required.")
                .MustAsync(
                    async (id, cancellation) =>
                        await EntityExistsAsync<QuizAnswer>(id, "Quiz Answer")
                )
                .WithMessage("The specified Quiz Answer does not exist.");

            RuleFor(qa => qa.QuestionId)
                .NotEmpty()
                .WithMessage("Question ID cannot be empty.")
                .MustAsync(
                    async (questionId, cancellation) =>
                        questionId.HasValue
                        && await EntityExistsAsync<QuizQuestion>(questionId.Value, "Quiz Question")
                )
                .WithMessage("The specified Question does not exist.")
                .When(qa => qa.QuestionId.HasValue);
            RuleFor(qa => qa.AnswerText)
                .NotEmpty()
                .WithMessage("Answer text is required.")
                .When(qa => qa.AnswerText is not null);

            // Validate that only one correct answer per question is allowed
            RuleFor(qa => qa)
                .MustAsync(
                    async (dto, cancellation) =>
                    {
                        if (!dto.IsCorrect.HasValue || !dto.IsCorrect.Value)
                            return true; // If this answer is not being set to correct, no validation needed

                        // Get the current answer to check its question
                        var answerRepository = _unitOfWork.GetRepository<QuizAnswer, Guid>();
                        var currentAnswer = await answerRepository.GetByIdAsync(dto.Id);
                        if (currentAnswer == null)
                            return true; // Answer existence validation will handle this

                        var questionId = dto.QuestionId ?? currentAnswer.QuestionId;

                        var existingAnswers = await answerRepository.GetQueryAsync();
                        var correctAnswersCount = existingAnswers.Count(a =>
                            a.QuestionId == questionId && a.IsCorrect && a.Id != dto.Id // Exclude current answer being updated
                        );
                        return correctAnswersCount == 0; // No other correct answer exists
                    }
                )
                .WithMessage("This question already has a correct answer.");
        }
    }
}
