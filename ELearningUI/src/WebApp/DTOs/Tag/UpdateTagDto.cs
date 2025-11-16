using System.ComponentModel.DataAnnotations;

namespace WebApp.DTOs.Tag
{
    public class UpdateTagDto
    {
        public required string Id { get; set; }
        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; } = null!;
    }
}
