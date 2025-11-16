using WebApp.Interfaces;

namespace WebApp.ViewModels.Section
{
    public class SectionVm
    {
        public Guid Id { get; set; }
        public Guid CourseId { get; set; }
        public string Name { get; set; } = null!;

        public Guid? PreviousId { get; set; }
        public Guid? NextId { get; set; }

        public SectionQuizVm? Quiz { get; set; } = new SectionQuizVm();
        public IEnumerable<SectionLessonVm> Lessons { get; set; } = new List<SectionLessonVm>();

        public DateTime CreatedDate { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime? LastModified { get; set; }
        public Guid? LastModifiedBy { get; set; }
    }

    public record SectionQuizVm
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public int TimeLimit { get; set; }
        public int TotalQuestion { get; set; }
        public int PassingScore { get; set; }
    }

    public record SectionLessonVm : ILinkableLesson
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
