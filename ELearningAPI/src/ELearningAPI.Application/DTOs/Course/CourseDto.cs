using ELearningAPI.Domain.Enums;
using ELearningAPI.Domain.Interfaces;

namespace ELearningAPI.Application.DTOs.Course
{
    public class CourseDto : IAuditable
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string? ShortDescription { get; set; }

        public string Slug { get; set; } = null!;
        public string? ImageUrl { get; set; }

        public Guid InstructorId { get; set; }
        public string InstructorName { get; set; } = null!;
        public Guid CategoryId { get; set; }
        public string CategorySlug { get; set; } = null!;
        public string CategoryName { get; set; } = null!;
        public int TotalLesson { get; set; }
        public int DurationInHours { get; set; }
        public CourseLevel Level { get; set; } = CourseLevel.Beginner;

        public int TotalEnrolled { get; set; } = 0;
        public bool IsEnrolled { get; set; } = false;

        public IEnumerable<CourseTagDto> Tags { get; set; } = new List<CourseTagDto>();

        public DateTime CreatedDate { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime? LastModified { get; set; }
        public Guid? LastModifiedBy { get; set; }
    }

    public class CourseDetailDto : CourseDto
    {
        public int LearningProgress { get; set; } = 0;
        public IEnumerable<CourseSectionDto> Sections { get; set; } = new List<CourseSectionDto>();
    }

    public class CourseSectionDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;

        public Guid? PreviousId { get; set; }
        public Guid? NextId { get; set; }

        public CourseSectionQuizDto? Quiz { get; set; }
        public IEnumerable<CourseSectionLessonDto> Lessons { get; set; } = new List<CourseSectionLessonDto>();
    }

    public record CourseSectionQuizDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public bool IsPassed { get; set; } = false;
        public int TimeLimit { get; set; }
    }

    public record CourseSectionLessonDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public string Slug { get; set; } = null!;
        public int DurationInMinutes { get; set; }
        public bool IsCompleted { get; set; } = false;

        public Guid? PreviousId { get; set; }
        public Guid? NextId { get; set; }
    }

    public record CourseTagDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string Slug { get; set; } = null!;
    }

    public class CourseAdminDto : CourseDto, ISoftDeletable
    {
        public string CreatedByName { get; set; } = null!;
        public string? LastModifiedByName { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}
