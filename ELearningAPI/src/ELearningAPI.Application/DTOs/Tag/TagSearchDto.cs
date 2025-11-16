namespace ELearningAPI.Application.DTOs.Tag
{
    public class TagSearchDto
    {
        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? SearchTerm { get; set; }
        public string? OrderBy { get; set; } = nameof(ELearningAPI.Domain.Entities.Tag.CreatedDate);
        public bool IsDescending { get; set; } = false;
    }
}
