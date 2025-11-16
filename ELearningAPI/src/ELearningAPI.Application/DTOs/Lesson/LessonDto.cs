using ELearningAPI.Application.DTOs.LessonMaterial;

namespace ELearningAPI.Application.DTOs.Lesson
{
    public class LessonDto
    {
        public Guid Id { get; set; }
        public Guid SectionId { get; set; }
        public string Title { get; set; } = null!;

        public string? Description { get; set; }
        public string Slug { get; set; } = null!;
        public string? VideoUrl { get; set; }

        public string? Content { get; set; }
        public Guid? PreviousId { get; set; }
        public Guid? NextId { get; set; }
        public int DurationInMinutes { get; set; }

        public DateTime CreatedDate { get; set; }
        public Guid CreatedBy { get; set; } = default!;
        public DateTime? LastModified { get; set; }
        public Guid? LastModifiedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }

        public UserLessonProgressDto UserLessonProgress { get; set; } = new UserLessonProgressDto();
        public IEnumerable<LessonMaterialDto> LessonMaterials { get; set; } = [];
    }

    public record UserLessonProgressDto
    {
        public bool IsCompleted { get; set; } = false;
        public DateTime? CompletedAt { get; set; }
        public int WatchTimeInSeconds { get; set; } = 0;
    }
}
