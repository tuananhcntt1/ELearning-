using System.ComponentModel.DataAnnotations;
using WebApp.DTOs.Enums;

namespace WebApp.ViewModels.Course
{
    public class UpdateCourseVm
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string? ShortDescription { get; set; }
        public string? ImageUrl { get; set; }
        [Required(ErrorMessage = "Category is required.")]
        public Guid CategoryId { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Duration must be greater than 0.")]
        public int DurationInHours { get; set; }
        public CourseLevel Level { get; set; }

        public HashSet<Guid>? TagIds { get; set; } = new HashSet<Guid>();
        public string? JsonCourseDetailVm { get; set; }
        public string? OriginalTitle { get; set; }
    }
}
