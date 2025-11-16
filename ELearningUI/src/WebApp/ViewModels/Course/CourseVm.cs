using WebApp.DTOs.Enums;
using WebApp.Interfaces;

namespace WebApp.ViewModels.Course
{
    public class CourseVm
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

        public IEnumerable<CourseTagVm> Tags { get; set; } = new List<CourseTagVm>();
        public DateTime CreatedDate { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime? LastModified { get; set; }
        public Guid? LastModifiedBy { get; set; }
    }

    public class CourseProgressVm : CourseVm
    {
        public required int LearningProgress { get; set; }
    }

    public class CourseDetailVm : CourseVm
    {
        public IEnumerable<CourseSectionVm> Sections { get; set; } = new List<CourseSectionVm>();
        public int LearningProgress { get; set; }
    }

    public class CourseSectionVm
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public Guid? PreviousId { get; set; }
        public Guid? NextId { get; set; }

        public CourseSectionQuizVm? Quiz { get; set; }
        public IEnumerable<CourseSectionLessonVm> Lessons { get; set; } = new List<CourseSectionLessonVm>();
    }

    public record CourseSectionQuizVm
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public bool IsPassed { get; set; } = false;
        public int TimeLimit { get; set; }
    }

    public record CourseSectionLessonVm : ILinkableLesson
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public string Slug { get; set; } = null!;
        public int DurationInMinutes { get; set; }
        public bool IsCompleted { get; set; } = false;
        public Guid? PreviousId { get; set; }
        public Guid? NextId { get; set; }
    }

    public record CourseTagVm
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string Slug { get; set; } = null!;
    }
}
