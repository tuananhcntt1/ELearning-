using ELearningAPI.Domain.Common;
using ELearningAPI.Domain.Interfaces;

namespace ELearningAPI.Application.Services.Interfaces
{
    public interface ILinkedListService
    {
        Task InsertIntoLinkedListAsync<T>(T entity, List<T> entities) where T : BaseEntity<Guid>, ILinkedList;
        Task RemoveFromLinkedListAsync<T>(T entity, List<T> entities) where T : BaseEntity<Guid>, ILinkedList;
        List<T> OrderByLinkedList<T>(IEnumerable<T> items, Func<T, Guid> getId, Func<T, Guid?> getPrev, Func<T, Guid?> getNext);
    }
}
