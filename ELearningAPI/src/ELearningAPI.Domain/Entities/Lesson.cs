using ELearningAPI.Domain.Common;
using ELearningAPI.Domain.Interfaces;

namespace ELearningAPI.Domain.Entities
{
    public class Lesson : SoftDeletableEntity<Guid>, ILinkedList
    {
        public Guid SectionId { get; set; }
        public string Title { get; set; } = null!;

        public string? Description { get; set; }
        public string Slug { get; set; } = null!;
        public string? VideoUrl { get; set; }

        public string? Content { get; set; }
        public Guid? PreviousId { get; set; }
        public Guid? NextId { get; set; }
        public int DurationInMinutes { get; set; }

        // Navigation properties
        public virtual Section? Section { get; set; } = null!;
        public virtual ICollection<LessonMaterial> LessonMaterials { get; set; } = new List<LessonMaterial>();
        public virtual ICollection<UserLessonProgress> UserLessonProgresses { get; set; } = new List<UserLessonProgress>();
    }
}
