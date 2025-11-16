namespace WebApp.DTOs.LessonMaterial
{
    public class CreateLessonMaterialDto
    {
        public Guid LessonId { get; set; }
        public IFormFile File { get; set; } = null!;
    }
}
