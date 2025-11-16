using System.Linq.Expressions;
using ELearningAPI.Domain.Common;
using ELearningAPI.Domain.Interfaces.Repositories;
using ELearningAPI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ELearningAPI.Infrastructure.Repositories
{
    public class AdminRepository<T, K> : GenericRepository<T, K>, IAdminRepository<T, K>
        where T : BaseEntity<K>
    {
        private readonly ApplicationDbContext _context;
        private readonly DbSet<T> _dbSet;
        public AdminRepository(ApplicationDbContext context) : base(context)
        {
            _dbSet = context.Set<T>();
            _context = context;
        }

        public override async Task<IQueryable<T>> GetQueryAsync()
        {
            IQueryable<T> query = _dbSet.IgnoreQueryFilters().AsNoTracking();

            return await Task.FromResult(query);
        }

        public override async Task<IQueryable<T>> GetQueryAsync(params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _dbSet.IgnoreQueryFilters().AsNoTracking();

            if (includes != null && includes.Length > 0)
            {
                foreach (var include in includes)
                {
                    query = ProcessInclude(query, include);
                }
            }

            return await Task.FromResult(query);
        }

        public override async Task<T?> GetByIdAsync(object id)
        {
            IQueryable<T> query = _dbSet.IgnoreQueryFilters();

            var entityType = _context.Model.FindEntityType(typeof(T));
            if (entityType == null)
            {
                throw new InvalidOperationException(
                    $"Entity type {typeof(T).Name} not found in the model."
                );
            }

            var primaryKey = entityType.FindPrimaryKey();
            if (primaryKey == null || primaryKey.Properties.Count == 0)
            {
                throw new InvalidOperationException(
                    $"Primary key not found for entity type {typeof(T).Name}."
                );
            }

            var keyName = primaryKey.Properties[0].Name;

            return await query.FirstOrDefaultAsync(e => EF.Property<object>(e, keyName).Equals(id));
        }

    }
}
