using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Common;
using ELearningAPI.Domain.Interfaces;

namespace ELearningAPI.Application.Services
{
    public class LinkedListService : ILinkedListService
    {
        private readonly IUnitOfWork _uow;

        public LinkedListService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task InsertIntoLinkedListAsync<T>(T entity, List<T> entities) where T : BaseEntity<Guid>, ILinkedList
        {
            // Update the previous entity's next pointer
            if (entity.PreviousId.HasValue)
            {
                var previousEntity = entities.Find(s => s.Id == entity.PreviousId);
                if (previousEntity is not null)
                {
                    previousEntity.NextId = entity.Id;
                    await _uow.GetRepository<T, Guid>().UpdateAsync(previousEntity);
                }
            }
            // Update the next entity's previous pointer
            if (entity.NextId.HasValue)
            {
                var nextEntity = entities.Find(s => s.Id == entity.NextId);
                if (nextEntity is not null)
                {
                    nextEntity.PreviousId = entity.Id;
                    await _uow.GetRepository<T, Guid>().UpdateAsync(nextEntity);
                }
            }
        }

        public async Task RemoveFromLinkedListAsync<T>(T entity, List<T> entities) where T : BaseEntity<Guid>, ILinkedList
        {
            // Update the previous entity's next pointer
            if (entity.PreviousId.HasValue)
            {
                var previousEntity = entities.Find(s => s.Id == entity.PreviousId);
                if (previousEntity is not null)
                {
                    previousEntity.NextId = entity.NextId;
                    await _uow.GetRepository<T, Guid>().UpdateAsync(previousEntity);
                }
            }
            // Update the next entity's previous pointer
            if (entity.NextId.HasValue)
            {
                var nextEntity = entities.Find(s => s.Id == entity.NextId);
                if (nextEntity != null)
                {
                    nextEntity.PreviousId = entity.PreviousId;
                    await _uow.GetRepository<T, Guid>().UpdateAsync(nextEntity);
                }
            }
        }

        public List<T> OrderByLinkedList<T>(
            IEnumerable<T> items,
            Func<T, Guid> getId,
            Func<T, Guid?> getPrev,
            Func<T, Guid?> getNext)
        {
            var dict = items.ToDictionary(getId);
            // Find head
            var head = dict.Values.SingleOrDefault(x => getPrev(x) == null);
            if (head == null)
                return items.ToList(); // Fallback to whatever order it got

            // Walk forward
            var ordered = new List<T>();
            var current = head;
            while (current != null)
            {
                ordered.Add(current);

                var nextId = getNext(current);
                if (nextId == null || !dict.TryGetValue(nextId.Value, out var next))
                    break;

                current = next;
            }

            return ordered;
        }
    }
}
