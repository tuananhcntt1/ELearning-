namespace WebApp.Interfaces
{
    public interface ILinkableLesson
    {
        Guid Id { get; }
        Guid? PreviousId { get; }
        Guid? NextId { get; }
    }
}
