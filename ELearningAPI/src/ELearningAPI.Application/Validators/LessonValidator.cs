using ELearningAPI.Application.DTOs.Lesson;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using FluentValidation;

namespace ELearningAPI.Application.Validators
{
    public class LessonValidator
    {
        public class CreateLessonValidator : AbstractValidator<CreateLessonDto>
        {
            private readonly IUnitOfWork _unitOfWork;
            private IQueryable<Lesson> _lessonsQuery;

            public CreateLessonValidator(IUnitOfWork unitOfWork)
            {
                _unitOfWork = unitOfWork;
                _lessonsQuery = _unitOfWork.GetRepository<Lesson, Guid>().GetQueryAsync().Result; // Fetch lessons query once

                ClassLevelCascadeMode = CascadeMode.Stop;

                RuleFor(s => s.SectionId)
                    .NotEmpty().WithMessage("SectionId is required.")
                    .MustAsync(IsValidSectionId).WithMessage("SectionId is invalid or does not exist.");

                RuleFor(s => s.Title)
                    .NotEmpty().WithMessage("Title is required.")
                    .MaximumLength(200).WithMessage("Title cannot exceed 200 characters.");

                RuleFor(s => s.VideoUrl)
                    .MaximumLength(1000).WithMessage("Video URL cannot exceed 1000 characters.");

                RuleFor(s => s.PreviousId)
                    .NotEqual(s => s.NextId)
                        .When(x => x.PreviousId.HasValue && x.NextId.HasValue)
                        .WithMessage("PreviousId and NextId cannot be the same.")
                    .Must(IsValidLessonId)
                        .WithMessage("PreviousId is invalid or does not exist.");

                RuleFor(s => s.NextId)
                    .Must(IsValidLessonId)
                        .WithMessage("NextId is invalid or does not exist.");

                RuleFor(s => s)
                    .Must(IsAdjacentLessons)
                        .WithMessage("Previous and Next pointers must reference two lessons that are already adjacent.")
                    .Must(IsHeadOrTailLesson)
                        .WithMessage("If just one of PreviousId or NextId is not set, it should be the id of the head or tail lesson respectively.");

                RuleFor(s => s.DurationInMinutes)
                    .GreaterThan(0).WithMessage("DurationInMinutes must be greater than 0.");
            }

            protected async Task<bool> IsValidSectionId(Guid sectionId, CancellationToken ct)
            {
                var query = await _unitOfWork.GetRepository<Section, Guid>().GetQueryAsync();
                return query.Any(c => c.Id == sectionId);
            }

            protected bool IsValidLessonId(CreateLessonDto dto, Guid? lessonId)
            {
                if (lessonId == null) return true;
                return _lessonsQuery.Any(l => l.SectionId == dto.SectionId && l.Id == lessonId);
            }

            protected bool IsAdjacentLessons(CreateLessonDto dto)
            {
                if (dto.PreviousId != null && dto.NextId != null)
                {
                    return _lessonsQuery.Any(l =>
                        l.SectionId == dto.SectionId &&
                        l.Id == dto.PreviousId &&
                        l.NextId == dto.NextId);
                }
                return true;
            }

            protected bool IsHeadOrTailLesson(CreateLessonDto dto)
            {
                if (dto.PreviousId == null && dto.NextId == null)
                {
                    return true; // This will be a tail lesson
                }

                if (dto.PreviousId.HasValue && dto.NextId is null)
                {
                    return _lessonsQuery.Any(l =>
                        l.SectionId == dto.SectionId &&
                        l.Id == dto.PreviousId.Value &&
                        l.NextId == null);
                }
                else if (dto.PreviousId is null && dto.NextId.HasValue)
                {
                    return _lessonsQuery.Any(l =>
                        l.SectionId == dto.SectionId &&
                        l.Id == dto.NextId.Value &&
                        l.PreviousId == null);
                }
                return true;
            }
        }

        public class UpdateLessonValidator : AbstractValidator<UpdateLessonDto>
        {
            private readonly IUnitOfWork _unitOfWork;
            private IQueryable<Lesson> _lessonsQuery;

            public UpdateLessonValidator(IUnitOfWork unitOfWork)
            {
                _unitOfWork = unitOfWork;
                _lessonsQuery = _unitOfWork.GetRepository<Lesson, Guid>().GetQueryAsync().Result; // Fetch lessons query once

                ClassLevelCascadeMode = CascadeMode.Stop;

                RuleFor(s => s.Id)
                    .NotEmpty().WithMessage("Id is required.");

                RuleFor(s => s.SectionId)
                    .NotEmpty().WithMessage("SectionId is required.")
                    .MustAsync(IsValidSectionId).WithMessage("SectionId is invalid or does not exist.");

                RuleFor(s => s.Title)
                    .NotEmpty().WithMessage("Title is required.")
                    .MaximumLength(200).WithMessage("Title cannot exceed 200 characters.");

                When(PositionChanged, () =>
                {
                    RuleFor(s => s.PreviousId)
                        .NotEqual(s => s.Id).WithMessage("PreviousId cannot be the same as Id.")
                        .NotEqual(s => s.NextId)
                            .When(x => x.PreviousId.HasValue && x.NextId.HasValue)
                            .WithMessage("PreviousId and NextId cannot be the same.")
                        .Must(IsValidLessonId)
                            .WithMessage("PreviousId is invalid or does not exist.");

                    RuleFor(s => s.NextId)
                        .NotEqual(s => s.Id).WithMessage("NextId cannot be the same as Id.")
                        .Must(IsValidLessonId)
                            .WithMessage("NextId is invalid or does not exist.");

                    RuleFor(s => s)
                        .Must(IsAdjacentLessons)
                            .WithMessage("Previous and Next pointers must reference two lessons that are already adjacent.")
                        .Must(IsHeadOrTailLesson)
                            .WithMessage("If just one of PreviousId or NextId is not set, it should be the id of the head or tail lesson respectively.");
                });
            }

            protected bool PositionChanged(UpdateLessonDto dto)
            {
                var currentLesson = _lessonsQuery.FirstOrDefault(s => s.SectionId == dto.SectionId && s.Id == dto.Id);
                if (currentLesson == null) return true;

                return currentLesson.PreviousId != dto.PreviousId
                    || currentLesson.NextId != dto.NextId;
            }

            protected async Task<bool> IsValidSectionId(Guid sectionId, CancellationToken ct)
            {
                var query = await _unitOfWork.GetRepository<Section, Guid>().GetQueryAsync();
                return query.Any(c => c.Id == sectionId);
            }

            protected bool IsValidLessonId(UpdateLessonDto dto, Guid? lessonId)
            {
                if (lessonId == null) return true;
                return _lessonsQuery.Any(l => l.SectionId == dto.SectionId && l.Id == lessonId);
            }

            protected bool IsAdjacentLessons(UpdateLessonDto dto)
            {
                if (dto.PreviousId != null && dto.NextId != null)
                {
                    var currentLesson = _lessonsQuery.FirstOrDefault(l => l.SectionId == dto.SectionId && l.Id == dto.Id);
                    if (currentLesson!.PreviousId == dto.PreviousId &&
                       currentLesson.NextId == dto.NextId)
                    {
                        return true; // Already adjacent
                    }

                    return _lessonsQuery.Any(l =>
                        l.SectionId == dto.SectionId &&
                        l.Id == dto.PreviousId &&
                        l.NextId == dto.NextId);
                }
                return true;
            }

            protected bool IsHeadOrTailLesson(UpdateLessonDto dto)
            {
                if (dto.PreviousId == null && dto.NextId == null)
                {
                    return true; // This will be a tail lesson
                }

                if (dto.PreviousId.HasValue && dto.NextId is null)
                {
                    return _lessonsQuery.Any(l =>
                        l.SectionId == dto.SectionId &&
                        l.Id == dto.PreviousId.Value &&
                        l.NextId == null);
                }
                else if (dto.PreviousId is null && dto.NextId.HasValue)
                {
                    return _lessonsQuery.Any(l =>
                        l.SectionId == dto.SectionId &&
                        l.Id == dto.NextId.Value &&
                        l.PreviousId == null);
                }
                return true;
            }
        }
    }
}
