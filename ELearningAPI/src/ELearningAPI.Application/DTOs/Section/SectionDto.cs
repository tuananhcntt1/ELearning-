using ELearningAPI.Domain.Interfaces;

namespace ELearningAPI.Application.DTOs.Section
{
    public class SectionDto : IAuditable, ILinkedList
    {
        public Guid Id { get; set; }
        public Guid CourseId { get; set; }
        public string Name { get; set; } = null!;

        public Guid? PreviousId { get; set; }
        public Guid? NextId { get; set; }

        public SectionQuizDto? Quiz { get; set; } = new SectionQuizDto();
        public IEnumerable<SectionLessonDto> Lessons { get; set; } = new List<SectionLessonDto>();

        public DateTime CreatedDate { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime? LastModified { get; set; }
        public Guid? LastModifiedBy { get; set; }
    }

    public record SectionQuizDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public int TimeLimit { get; set; }
        public int TotalQuestion { get; set; }
        public int PassingScore { get; set; }
    }

    public record SectionLessonDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;

        public string? Description { get; set; }
        public string Slug { get; set; } = null!;
        public string? VideoUrl { get; set; }

        public string? Content { get; set; }
        public int DurationInMinutes { get; set; }

        public Guid? PreviousId { get; set; }
        public Guid? NextId { get; set; }
    }
}
