namespace ELearningAPI.Application.Services.Interfaces
{
    public interface ICurrentUserService
    {
        Guid? UserId { get; }
        IEnumerable<string> Roles { get; }
    }
}
