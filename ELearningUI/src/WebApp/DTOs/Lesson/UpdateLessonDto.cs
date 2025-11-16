namespace WebApp.DTOs.Lesson
{
    public class UpdateLessonDto
    {
        public Guid Id { get; set; }
        public Guid SectionId { get; set; }
        public string Title { get; set; } = null!;

        public string? Description { get; set; }
        public string Slug { get; set; } = null!;
        public string? VideoUrl { get; set; }

        public string? Content { get; set; }
        public Guid? PreviousId { get; set; }
        public Guid? NextId { get; set; }
        public int DurationInMinutes { get; set; }
    }
}
