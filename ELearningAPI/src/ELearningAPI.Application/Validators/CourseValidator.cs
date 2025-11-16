using ELearningAPI.Application.DTOs.Course;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using FluentValidation;

namespace ELearningAPI.Application.Validators
{
    public class CreateCourseValidator : AbstractValidator<CreateCourseDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateCourseValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            ClassLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required.")
                .MaximumLength(200).WithMessage("Title must not exceed 200 characters.");

            RuleFor(x => x.ShortDescription)
                .MaximumLength(200).WithMessage("ShortDescription must not exceed 200 characters.");

            RuleFor(x => x.CategoryId)
                .NotEmpty().WithMessage("CategoryId is required and cannot be empty.")
                .MustAsync(IsValidCategoryId).WithMessage("CategoryId is invalid or does not exist.");

            RuleFor(x => x.DurationInHours)
                .GreaterThan(0).WithMessage("DurationInHours must be greater than 0.");

            RuleFor(x => x.Level)
                .IsInEnum().WithMessage("Level must be a valid CourseLevel enum value.");

            RuleForEach(x => x.Sections).ChildRules(section =>
            {
                section.RuleFor(s => s.Name)
                    .NotEmpty().WithMessage("Section name is required.")
                    .MaximumLength(200).WithMessage("Section name must not exceed 200 characters.");

                section.RuleForEach(s => s.Lessons).ChildRules(lesson =>
                {
                    lesson.RuleFor(l => l.Title)
                        .NotEmpty().WithMessage("Lesson title is required.")
                        .MaximumLength(200).WithMessage("Lesson title must not exceed 200 characters.");

                    lesson.RuleFor(l => l.VideoUrl)
                        .MaximumLength(500).WithMessage("Video URL must not exceed 500 characters.");

                    lesson.RuleFor(l => l.DurationInMinutes)
                        .GreaterThan(0).WithMessage("DurationInMinutes must be greater than 0.");
                });
            });

            RuleFor(x => x.TagIds)
                .CustomAsync(IsValidTagIds);
        }

        protected async Task<bool> IsValidCategoryId(Guid categoryId, CancellationToken ct)
        {
            var query = await _unitOfWork.GetRepository<Category, Guid>().GetQueryAsync();
            return query.Any(c => c.Id == categoryId);
        }

        protected async Task IsValidTagIds(
            HashSet<Guid> tagIds,
            ValidationContext<CreateCourseDto> context,
            CancellationToken ct)
        {
            var query = await _unitOfWork.GetRepository<Tag, Guid>().GetQueryAsync();
            var existingTagIds = query.Select(t => t.Id).ToList();

            var missing = tagIds.Except(existingTagIds).ToList();

            if (missing.Any())
            {
                context.AddFailure(
                    "TagIds",
                    $"These TagIds do not exist: {string.Join(", ", missing)}");
            }
        }
    }

    public class UpdateCourseValidator : AbstractValidator<UpdateCourseDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateCourseValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            ClassLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Id is required.");

            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required.")
                .MaximumLength(200).WithMessage("Title must not exceed 200 characters.");

            RuleFor(x => x.Description)
                .MaximumLength(5000).WithMessage("Description must not exceed 5000 characters.");

            RuleFor(x => x.ShortDescription)
                .MaximumLength(200).WithMessage("ShortDescription must not exceed 200 characters.");

            RuleFor(x => x.CategoryId)
                .NotEmpty().WithMessage("CategoryId is required and cannot be empty.")
                .MustAsync(IsValidCategoryId).WithMessage("CategoryId is invalid or does not exist.");

            RuleFor(x => x.DurationInHours)
                .GreaterThan(0).WithMessage("DurationInHours must be greater than 0.");

            RuleFor(x => x.Level)
                .IsInEnum().WithMessage("Level must be a valid CourseLevel enum value.");

            RuleFor(x => x.TagIds)
                .CustomAsync(IsValidTagIds);
        }

        protected async Task<bool> IsValidCategoryId(Guid categoryId, CancellationToken ct)
        {
            var query = await _unitOfWork.GetRepository<Category, Guid>().GetQueryAsync();
            return query.Any(c => c.Id == categoryId);
        }

        protected async Task IsValidTagIds(
            HashSet<Guid> tagIds,
            ValidationContext<UpdateCourseDto> context,
            CancellationToken ct)
        {
            var query = await _unitOfWork.GetRepository<Tag, Guid>().GetQueryAsync();
            var existingTagIds = query.Select(t => t.Id).ToList();

            var missing = tagIds.Except(existingTagIds).ToList();

            if (missing.Any())
            {
                context.AddFailure(
                    "TagIds",
                    $"These TagIds do not exist: {string.Join(", ", missing)}");
            }
        }
    }

    public class CourseSearchValidator : AbstractValidator<CourseSearchDto>
    {
        public CourseSearchValidator()
        {
            ClassLevelCascadeMode = CascadeMode.Stop;
            RuleFor(x => x.PageSize)
                .GreaterThan(0).WithMessage("PageSize must be greater than 0.");
            RuleFor(x => x.CurrentPage)
                .GreaterThan(0).WithMessage("CurrentPage must be greater than 0.");
        }
    }
}
