using System.ComponentModel.DataAnnotations;

namespace WebApp.ViewModels.LessonMaterial
{
    public class CreateLessonMaterialVm
    {
        public Guid LessonId { get; set; }

        [Required(ErrorMessage = "Please select a file to upload.")]
        public IFormFile File { get; set; } = null!;
    }
}
