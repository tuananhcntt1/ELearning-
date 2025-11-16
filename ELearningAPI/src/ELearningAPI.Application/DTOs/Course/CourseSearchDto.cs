namespace ELearningAPI.Application.DTOs.Course
{
    public class CourseSearchDto
    {
        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? SearchTerm { get; set; }
        public Guid? CategoryId { get; set; }
        public string? CategorySlug { get; set; }
        public Guid? TagId { get; set; }
        public string? TagSlug { get; set; }
        public int? Level { get; set; }
        public string? OrderBy { get; set; } = nameof(ELearningAPI.Domain.Entities.Course.CreatedDate);
        public bool IsDescending { get; set; } = false;
    }
}
