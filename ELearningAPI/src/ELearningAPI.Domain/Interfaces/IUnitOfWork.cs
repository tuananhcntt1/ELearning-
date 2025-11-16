using ELearningAPI.Domain.Common;
using ELearningAPI.Domain.Interfaces.Repositories;

namespace ELearningAPI.Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<T, K> GetRepository<T, K>()
            where T : BaseEntity<K>;

        IAdminRepository<T, K> GetAdminRepository<T, K>()
            where T : BaseEntity<K>;

        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
        Task BeginTransactionAsync(CancellationToken cancellationToken);
        Task CommitTransactionAsync(CancellationToken cancellationToken);
        Task RollbackTransactionAsync(CancellationToken cancellationToken);
        bool HasActiveTransaction { get; }
    }
}
