using WebApp.DTOs.Tag;

namespace WebApp.ViewModels.Tag
{
    public class TagVm : TagDto
    {
        public required string CreateName { get; set; }
        public string? ModifyName { get; set; }

    }
}
