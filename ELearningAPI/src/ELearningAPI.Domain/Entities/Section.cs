using ELearningAPI.Domain.Common;
using ELearningAPI.Domain.Interfaces;

namespace ELearningAPI.Domain.Entities
{
    public class Section : SoftDeletableEntity<Guid>, ILinkedList
    {
        public Guid CourseId { get; set; }
        public string Name { get; set; } = null!;
        public Guid? PreviousId { get; set; }
        public Guid? NextId { get; set; }

        // Navigation properties
        public Course Course { get; set; } = null!;
        public Quiz? Quiz { get; set; } = null!;
        public ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
    }
}
