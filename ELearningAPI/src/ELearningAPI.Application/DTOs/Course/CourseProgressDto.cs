using ELearningAPI.Domain.Enums;

namespace ELearningAPI.Application.DTOs.Course
{
    public class CourseProgressDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;

        public string Slug { get; set; } = null!;
        public string? ImageUrl { get; set; }

        public Guid InstructorId { get; set; }
        public string InstructorName { get; set; } = null!;
        public Guid CategoryId { get; set; }
        public string CategoryName { get; set; } = null!;
        public int TotalLesson { get; set; }
        public int DurationInHours { get; set; }
        public CourseLevel Level { get; set; } = CourseLevel.Beginner;

        public int LearningProgress { get; set; } = 0;

        public IEnumerable<CourseTagDto> Tags { get; set; } = new List<CourseTagDto>();

        public DateTime CreatedDate { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime? LastModified { get; set; }
        public Guid? LastModifiedBy { get; set; }
    }

    public enum LearningProgressFilter
    {
        All,
        Completed,
        Incompleted
    }
}
