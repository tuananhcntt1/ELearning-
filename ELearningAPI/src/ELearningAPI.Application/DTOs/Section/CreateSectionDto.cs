using ELearningAPI.Domain.Interfaces;

namespace ELearningAPI.Application.DTOs.Section
{
    public class CreateSectionDto : ILinkedList
    {
        public Guid CourseId { get; set; }
        public string Name { get; set; } = null!;

        public Guid? PreviousId { get; set; }
        public Guid? NextId { get; set; }
    }
}
