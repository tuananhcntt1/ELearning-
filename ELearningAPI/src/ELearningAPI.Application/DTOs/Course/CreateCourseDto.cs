using ELearningAPI.Domain.Enums;

namespace ELearningAPI.Application.DTOs.Course
{
    public class CreateCourseDto
    {
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string? ShortDescription { get; set; }
        public string? ImageUrl { get; set; }

        public Guid CategoryId { get; set; }
        public int DurationInHours { get; set; }
        public CourseLevel Level { get; set; }

        public List<CreateCourseSectionDto> Sections { get; set; } = new List<CreateCourseSectionDto>();
        public HashSet<Guid> TagIds { get; set; } = new HashSet<Guid>();
    }

    public class CreateCourseSectionDto
    {
        public string Name { get; set; } = null!;

        public List<CreateCourseSectionLessonDto> Lessons { get; set; } = new List<CreateCourseSectionLessonDto>();
    }

    public class CreateCourseSectionLessonDto
    {
        public string Title { get; set; } = null!;

        public string? Description { get; set; }
        public string? VideoUrl { get; set; }

        public string? Content { get; set; }
        public int DurationInMinutes { get; set; }
    }
}
