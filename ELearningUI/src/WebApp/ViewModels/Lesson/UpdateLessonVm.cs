using System.ComponentModel.DataAnnotations;

namespace WebApp.ViewModels.Lesson
{
    public class UpdateLessonVm
    {
        public Guid Id { get; set; }
        public Guid SectionId { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        public string Title { get; set; } = null!;

        public string? Description { get; set; }
        public string Slug { get; set; } = null!;
        public string? VideoUrl { get; set; }

        public string? Content { get; set; }
        public Guid? PreviousId { get; set; }
        public Guid? NextId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Duration must be greater than 0.")]
        public int DurationInMinutes { get; set; }
        public string? JsonLessonVm { get; set; }
        public string? OriginalTitle { get; set; }
    }
}
