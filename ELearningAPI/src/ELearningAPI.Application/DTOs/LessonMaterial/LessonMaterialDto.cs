namespace ELearningAPI.Application.DTOs.LessonMaterial
{
    public class LessonMaterialDto
    {
        public Guid Id { get; set; }
        public Guid LessonId { get; set; }
        public string Title { get; set; } = null!;
        public string FileUrl { get; set; } = null!;
        public DateTime CreatedDate { get; set; }
        public Guid CreatedBy { get; set; } = default!;
        public DateTime? LastModified { get; set; }
        public Guid? LastModifiedBy { get; set; }
    }
}
