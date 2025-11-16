using System.ComponentModel.DataAnnotations;

namespace WebApp.ViewModels.Lesson
{
    public class CreateLessonVm
    {
        public Guid SectionId { get; set; }
        [Required(ErrorMessage = "Title is required.")]
        public string Title { get; set; } = null!;

        public string? Description { get; set; }
        public string? VideoUrl { get; set; }

        public string? Content { get; set; }
        public Guid? PreviousId { get; set; }
        public Guid? NextId { get; set; }

        [Required(ErrorMessage = "Duration is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Duration must be greater than 0.")]
        public int DurationInMinutes { get; set; }
    }
}
