using ELearningAPI.Domain.Common;
using ELearningAPI.Domain.Enums;

namespace ELearningAPI.Domain.Entities
{
    public class Course : SoftDeletableEntity<Guid>
    {
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string? ShortDescription { get; set; }
        public string Slug { get; set; } = null!;
        public string? ImageUrl { get; set; }

        public Guid InstructorId { get; set; }
        public Guid CategoryId { get; set; }
        public int DurationInHours { get; set; }
        public int TotalLesson { get; set; }
        public CourseLevel Level { get; set; } = CourseLevel.Beginner;

        // Navigation properties
        public DomainUser Instructor { get; set; } = null!;
        public Category Category { get; set; } = null!;
        public ICollection<Section> Sections { get; set; } = new List<Section>();
        public ICollection<Tag> Tags { get; set; } = new List<Tag>();
        public ICollection<UserCourse> UserCourses { get; set; } = new List<UserCourse>();
    }
}
