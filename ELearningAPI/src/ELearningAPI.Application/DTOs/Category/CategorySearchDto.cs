namespace ELearningAPI.Application.DTOs.Category
{
    public class CategorySearchDto
    {
        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? SearchTerm { get; set; }
        public string? OrderBy { get; set; } = nameof(ELearningAPI.Domain.Entities.Category.CreatedDate);
        public bool IsDescending { get; set; } = false;
    }
}
