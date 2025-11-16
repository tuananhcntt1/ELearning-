using System.ComponentModel.DataAnnotations;

namespace WebApp.DTOs.Tag
{
    public class CreateTagDto
    {
        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; } = null!;
    }
}
