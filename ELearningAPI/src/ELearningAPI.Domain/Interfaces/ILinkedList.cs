namespace ELearningAPI.Domain.Interfaces
{
    public interface ILinkedList
    {
        Guid? PreviousId { get; set; }
        Guid? NextId { get; set; }
    }
}
