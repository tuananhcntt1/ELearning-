using ELearningAPI.Domain.Common;
using ELearningAPI.Domain.Interfaces;
using ELearningAPI.Domain.Interfaces.Repositories;
using ELearningAPI.Infrastructure.Data;
using ELearningAPI.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore.Storage;

namespace ELearningAPI.Infrastructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private IDbContextTransaction? _transaction;
        private readonly Dictionary<Type, object> _repositories = new();

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        // ***************************************
        // IRepository<T,K> factory
        // ***************************************
        public IRepository<T, K> GetRepository<T, K>()
            where T : BaseEntity<K>
        {
            var entityType = typeof(T);

            if (!_repositories.TryGetValue(entityType, out var repositoryObj))
            {
                // Create a new GenericRepository<T,K> and store it
                var repoType = typeof(GenericRepository<,>).MakeGenericType(entityType, typeof(K));
                var repoInstance = Activator.CreateInstance(repoType, _context);

                if (repoInstance == null)
                    throw new InvalidOperationException(
                        $"Cannot create repository for {entityType.Name}"
                    );

                _repositories[entityType] = repoInstance;
                repositoryObj = repoInstance;
            }

            return (IRepository<T, K>)repositoryObj;
        }

        // ***************************************
        // IAdminRepository<T,K> factory
        // ***************************************
        public IAdminRepository<T, K> GetAdminRepository<T, K>() where T : BaseEntity<K>
        {
            var entityType = typeof(T);

            if (!_repositories.TryGetValue(entityType, out var repositoryObj))
            {
                // Create a new AdminGenericRepository<T,K> and store it
                var repoType = typeof(AdminRepository<,>).MakeGenericType(entityType, typeof(K));
                var repoInstance = Activator.CreateInstance(repoType, _context);

                if (repoInstance == null)
                    throw new InvalidOperationException(
                        $"Cannot create admin repository for {entityType.Name}"
                    );

                _repositories[entityType] = repoInstance;
                repositoryObj = repoInstance;
            }

            return (IAdminRepository<T, K>)repositoryObj;
        }

        // ***************************************
        // SaveChanges (without cancellation)
        // ***************************************
        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        // ***************************************
        // SaveChanges (with CancellationToken)
        // ***************************************
        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        // ***************************************
        // BeginTransaction (without cancellation)
        // ***************************************
        public async Task BeginTransactionAsync()
        {
            if (_transaction is not null)
            {
                // Already in a transaction—just return
                return;
            }

            _transaction = await _context.Database.BeginTransactionAsync();
        }

        // ***************************************
        // BeginTransaction (with CancellationToken)
        // ***************************************
        public async Task BeginTransactionAsync(CancellationToken cancellationToken)
        {
            if (_transaction is not null)
            {
                return;
            }

            _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        }

        // ***************************************
        // CommitTransaction (without cancellation)
        // ***************************************
        public async Task CommitTransactionAsync()
        {
            if (_transaction is null)
            {
                throw new InvalidOperationException("No active transaction to commit.");
            }

            try
            {
                await _context.SaveChangesAsync();
                await _transaction.CommitAsync();
            }
            finally
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        // ***************************************
        // CommitTransaction (with CancellationToken)
        // ***************************************
        public async Task CommitTransactionAsync(CancellationToken cancellationToken)
        {
            if (_transaction is null)
            {
                throw new InvalidOperationException("No active transaction to commit.");
            }

            try
            {
                await _context.SaveChangesAsync(cancellationToken);
                await _transaction.CommitAsync(cancellationToken);
            }
            finally
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        // ***************************************
        // RollbackTransaction (without cancellation)
        // ***************************************
        public async Task RollbackTransactionAsync()
        {
            if (_transaction is null)
            {
                return;
            }

            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }

        // ***************************************
        // RollbackTransaction (with CancellationToken)
        // ***************************************
        public async Task RollbackTransactionAsync(CancellationToken cancellationToken)
        {
            if (_transaction is null)
            {
                return;
            }

            await _transaction.RollbackAsync(cancellationToken);
            await _transaction.DisposeAsync();
            _transaction = null;
        }

        // ***************************************
        // Check for active transaction
        // ***************************************
        public bool HasActiveTransaction => _transaction is not null;

        // ***************************************
        // Dispose pattern
        // ***************************************
        public void Dispose()
        {
            // If a transaction is still open, dispose it gently
            if (_transaction is not null)
            {
                _transaction.Dispose();
                _transaction = null;
            }

            // Dispose the DbContext
            _context.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
