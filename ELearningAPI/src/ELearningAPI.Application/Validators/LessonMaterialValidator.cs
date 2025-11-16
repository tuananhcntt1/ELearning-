using ELearningAPI.Application.DTOs.LessonMaterial;
using ELearningAPI.Domain.Interfaces;
using FluentValidation;
using Microsoft.Extensions.Configuration;

namespace ELearningAPI.Application.Validators
{
    public class CreateLessonMaterialValidator : AbstractValidator<CreateLessonMaterialDto>
    {
        private readonly int _maxFileSizeInMB;
        private readonly string[] _allowedExtensions;

        public CreateLessonMaterialValidator(
            IUnitOfWork unitOfWork,
            IConfiguration configuration)
        {
            _maxFileSizeInMB = configuration.GetValue("FileUpload:MaxFileSizeInMB", 10);
            _allowedExtensions = configuration.GetSection("FileUpload:AllowedExtensions")
                .Get<string[]>() ?? throw new ArgumentNullException(nameof(configuration), "AllowedExtensions configuration is missing or empty.");

            RuleFor(x => x.LessonId)
                .NotEmpty()
                .WithMessage("LessonId is required")
                .MustAsync(async (lessonId, cancellation) =>
                {
                    var lesson = await unitOfWork.GetRepository<Domain.Entities.Lesson, Guid>()
                        .GetByIdAsync(lessonId);
                    return lesson != null;
                })
                .WithMessage("Specified lesson does not exist");

            RuleFor(x => x.File)
                .NotNull()
                .WithMessage("File is required")
                .Must(file => file == null || file.Length > 0)
                .WithMessage("File cannot be empty")
                .Must(file => file == null || file.Length <= _maxFileSizeInMB * 1024 * 1024)
                .WithMessage($"File size cannot exceed {_maxFileSizeInMB}MB")
                .Must(file => file == null || _allowedExtensions.Contains(Path.GetExtension(file.FileName).ToLowerInvariant()))
                .WithMessage($"File type not allowed. Allowed types are: {string.Join(", ", _allowedExtensions)}");
        }
    }
}
