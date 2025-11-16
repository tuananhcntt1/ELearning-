using WebApp.ViewModels.LessonMaterial;

namespace WebApp.ViewModels.Lesson
{
    public class LessonVm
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

        public UserLessonProgressVm UserLessonProgress { get; set; } = new UserLessonProgressVm();
        public IEnumerable<LessonMaterialVm> LessonMaterials { get; set; } = [];
    }

    public record UserLessonProgressVm
    {
        public bool IsCompleted { get; set; } = false;
        public DateTime? CompletedAt { get; set; }
        public int WatchTimeInSeconds { get; set; } = 0;
    }
}
