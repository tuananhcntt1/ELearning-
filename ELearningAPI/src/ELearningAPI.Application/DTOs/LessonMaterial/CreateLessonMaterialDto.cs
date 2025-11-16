using Microsoft.AspNetCore.Http;

namespace ELearningAPI.Application.DTOs.LessonMaterial
{
    public class CreateLessonMaterialDto
    {
        public Guid LessonId { get; set; }
        public IFormFile File { get; set; } = null!;
    }
}
