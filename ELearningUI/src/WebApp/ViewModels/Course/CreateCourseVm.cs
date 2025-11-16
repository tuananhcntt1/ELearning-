using System.ComponentModel.DataAnnotations;
using WebApp.DTOs.Enums;

namespace WebApp.ViewModels.Course
{
    public class CreateCourseVm
    {
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string? ShortDescription { get; set; }
        public string? ImageUrl { get; set; }
        [Required(ErrorMessage = "Category is required.")]
        public Guid CategoryId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Duration must be greater than 0.")]
        public int DurationInHours { get; set; }
        public CourseLevel Level { get; set; }

        public List<CreateCourseSectionVm> Sections { get; set; } = new List<CreateCourseSectionVm>();
        public HashSet<Guid>? TagIds { get; set; } = new HashSet<Guid>();
    }

    public class CreateCourseSectionVm
    {
        public string Name { get; set; } = null!;

        public List<CreateCourseSectionLessonVm> Lessons { get; set; } = new List<CreateCourseSectionLessonVm>();
    }

    public class CreateCourseSectionLessonVm
    {
        public string Title { get; set; } = null!;

        public string? Description { get; set; }
        public string? VideoUrl { get; set; }

        public string? Content { get; set; }
        public int DurationInMinutes { get; set; }
    }
}
