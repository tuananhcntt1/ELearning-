using ELearningAPI.Application.DTOs.Section;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using FluentValidation;

namespace ELearningAPI.Application.Validators
{
    public class CreateSectionValidator : AbstractValidator<CreateSectionDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private IQueryable<Section> _sectionsQuery;

        public CreateSectionValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _sectionsQuery = _unitOfWork.GetRepository<Section, Guid>().GetQueryAsync().Result; // Fetch sections query once

            ClassLevelCascadeMode = CascadeMode.Stop;

            RuleFor(s => s.CourseId)
                .NotEmpty().WithMessage("CourseId is required.")
                .MustAsync(IsValidCourseId).WithMessage("CourseId is invalid or does not exist.");

            RuleFor(s => s.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(200).WithMessage("Name cannot exceed 200 characters.");

            RuleFor(s => s.PreviousId)
                .NotEqual(s => s.NextId).When(x => x.PreviousId.HasValue && x.NextId.HasValue).WithMessage("PreviousId and NextId cannot be the same.")
                .Must(IsValidSectionId).WithMessage("PreviousId is invalid or does not exist.");

            RuleFor(s => s.NextId)
                .Must(IsValidSectionId).WithMessage("NextId is invalid or does not exist.");

            RuleFor(s => s)
                .Must(IsAdjacentSections).WithMessage("Previous and Next pointers must reference two sections that are already adjacent.")
                .Must(IsHeadOrTailSection).WithMessage("If just one of PreviousId or NextId is not set, it should be the id of the head or tail section respectively.");
        }

        protected async Task<bool> IsValidCourseId(Guid courseId, CancellationToken ct)
        {
            var query = await _unitOfWork.GetRepository<Course, Guid>().GetQueryAsync();
            return query.Any(c => c.Id == courseId);
        }

        protected bool IsValidSectionId(CreateSectionDto dto, Guid? sectionId)
        {
            if (sectionId == null) return true;
            return _sectionsQuery.Any(s => s.CourseId == dto.CourseId && s.Id == sectionId);
        }

        protected bool IsAdjacentSections(CreateSectionDto dto)
        {
            if (dto.PreviousId != null && dto.NextId != null)
            {
                return _sectionsQuery.Any(s =>
                    s.CourseId == dto.CourseId &&
                    s.Id == dto.PreviousId &&
                    s.NextId == dto.NextId);
            }
            return true;
        }

        protected bool IsHeadOrTailSection(CreateSectionDto dto)
        {
            if (dto.PreviousId == null && dto.NextId == null)
            {
                return true; // This will be a tail section
            }

            if (dto.PreviousId.HasValue && dto.NextId is null)
            {
                return _sectionsQuery.Any(s =>
                    s.CourseId == dto.CourseId &&
                    s.Id == dto.PreviousId.Value &&
                    s.NextId == null);
            }
            else if (dto.PreviousId is null && dto.NextId.HasValue)
            {
                return _sectionsQuery.Any(s =>
                    s.CourseId == dto.CourseId &&
                    s.Id == dto.NextId.Value &&
                    s.PreviousId == null);
            }
            return true;
        }
    }

    public class UpdateSectionValidator : AbstractValidator<UpdateSectionDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private IQueryable<Section> _sectionsQuery;

        public UpdateSectionValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _sectionsQuery = _unitOfWork.GetRepository<Section, Guid>().GetQueryAsync().Result; // Fetch sections query once

            ClassLevelCascadeMode = CascadeMode.Stop;

            RuleFor(s => s.Id)
                .NotEmpty().WithMessage("Id is required.");

            RuleFor(s => s.CourseId)
                .NotEmpty().WithMessage("CourseId is required.")
                .MustAsync(IsValidCourseId).WithMessage("CourseId is invalid or does not exist.");

            RuleFor(s => s.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(200).WithMessage("Name cannot exceed 200 characters.");

            When(PositionChanged, () =>
            {
                RuleFor(s => s.PreviousId)
                    .NotEqual(s => s.Id).WithMessage("PreviousId cannot be the same as Id.")
                    .NotEqual(s => s.NextId).When(x => x.PreviousId.HasValue && x.NextId.HasValue).WithMessage("PreviousId and NextId cannot be the same.")
                    .Must(IsValidSectionId).WithMessage("PreviousId is invalid or does not exist.");

                RuleFor(s => s.NextId)
                    .NotEqual(s => s.Id).WithMessage("NextId cannot be the same as Id.")
                    .Must(IsValidSectionId).WithMessage("NextId is invalid or does not exist.");

                RuleFor(s => s)
                    .Must(IsAdjacentSections).WithMessage("Previous and Next pointers must reference two sections that are already adjacent.")
                    .Must(IsHeadOrTailSection).WithMessage("If just one of PreviousId or NextId is not set, it should be the id of the head or tail section respectively.");
            });
        }

        protected bool PositionChanged(UpdateSectionDto dto)
        {
            var currentSection = _sectionsQuery.FirstOrDefault(s => s.CourseId == dto.CourseId && s.Id == dto.Id);
            if (currentSection == null) return true;

            return currentSection.PreviousId != dto.PreviousId
                || currentSection.NextId != dto.NextId;
        }

        protected async Task<bool> IsValidCourseId(Guid courseId, CancellationToken ct)
        {
            var query = await _unitOfWork.GetRepository<Course, Guid>().GetQueryAsync();
            return query.Any(c => c.Id == courseId);
        }

        protected bool IsValidSectionId(UpdateSectionDto dto, Guid? sectionId)
        {
            if (sectionId == null) return true;
            return _sectionsQuery.Any(s => s.CourseId == dto.CourseId && s.Id == sectionId);
        }

        protected bool IsAdjacentSections(UpdateSectionDto dto)
        {
            if (dto.PreviousId != null && dto.NextId != null)
            {
                var currentSection = _sectionsQuery.FirstOrDefault(s => s.CourseId == dto.CourseId && s.Id == dto.Id);
                if (currentSection!.PreviousId == dto.PreviousId &&
                    currentSection!.NextId == dto.NextId)
                {
                    return true; // Already adjacent
                }

                return _sectionsQuery.Any(s =>
                    s.CourseId == dto.CourseId &&
                    s.Id == dto.PreviousId &&
                    s.NextId == dto.NextId);
            }
            return true;
        }

        protected bool IsHeadOrTailSection(UpdateSectionDto dto)
        {
            if (dto.PreviousId == null && dto.NextId == null)
            {
                return true; // This will be a tail section
            }

            if (dto.PreviousId.HasValue && dto.NextId is null)
            {
                return _sectionsQuery.Any(s =>
                    s.CourseId == dto.CourseId &&
                    s.Id == dto.PreviousId.Value &&
                    s.NextId == null);
            }
            else if (dto.PreviousId is null && dto.NextId.HasValue)
            {
                return _sectionsQuery.Any(s =>
                    s.CourseId == dto.CourseId &&
                    s.Id == dto.NextId.Value &&
                    s.PreviousId == null);
            }
            return true;
        }
    }
}
