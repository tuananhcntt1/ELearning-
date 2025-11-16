using ELearningAPI.Domain.Enums;

namespace ELearningAPI.Application.DTOs.Course
{
    public class UpdateCourseDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string? ShortDescription { get; set; }
        public string? ImageUrl { get; set; }

        public Guid CategoryId { get; set; }
        public int DurationInHours { get; set; }
        public CourseLevel Level { get; set; }

        public HashSet<Guid> TagIds { get; set; } = new HashSet<Guid>();
    }
}
