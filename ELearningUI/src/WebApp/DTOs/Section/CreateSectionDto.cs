namespace WebApp.DTOs.Section
{
    public class CreateSectionDto
    {
        public Guid CourseId { get; set; }
        public string Name { get; set; } = null!;

        public Guid? PreviousId { get; set; }
        public Guid? NextId { get; set; }
    }
}
