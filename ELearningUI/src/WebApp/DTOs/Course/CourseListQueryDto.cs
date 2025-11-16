namespace WebApp.DTOs.Course
{
    public class CourseListQueryDto
    {
        public Guid? Id { get; set; }

        public string? Title { get; set; }

        public string? Description { get; set; }

        public string? ShortDescription { get; set; }

        public string? Slug { get; set; }

        public string? ImageUrl { get; set; }

        public Guid? CategoryId { get; set; }

        public string? CategorySlug { get; set; }

        public Guid? TagId { get; set; }

        public string? TagSlug { get; set; }

        public string? SearchTerm { get; set; }

        public bool IsDescending { get; set; } = false;

        public string? OrderBy { get; set; } = "CreatedDate";

        public int? Level { get; set; }

        public int CurrentPage { get; set; } = 1;

        public int PageSize { get; set; } = 9;
    }
}
