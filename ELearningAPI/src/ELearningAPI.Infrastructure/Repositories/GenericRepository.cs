using System.Linq.Expressions;
using ELearningAPI.Domain.Common;
using ELearningAPI.Domain.Interfaces;
using ELearningAPI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ELearningAPI.Infrastructure.Repositories
{
    /// <summary>
    /// Generic repository implementation that provides common data access operations for entities.
    /// </summary>
    /// <typeparam name="T">The entity type that inherits from BaseEntity.</typeparam>
    /// <typeparam name="K">The type of the primary key.</typeparam>
    public class GenericRepository<T, K> : IRepository<T, K>
        where T : BaseEntity<K>
    {
        private readonly ApplicationDbContext _context;
        private readonly DbSet<T> _dbSet;

        /// <summary>
        /// Initializes a new instance of the GenericRepository class.
        /// </summary>
        /// <param name="context">The database context.</param>
        /// <exception cref="ArgumentNullException">Thrown when context is null.</exception>
        public GenericRepository(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _dbSet = _context.Set<T>();
        }

        /// <summary>
        /// Gets an entity by its primary key.
        /// </summary>
        /// <param name="id">The primary key value of the entity to retrieve.</param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains the entity of type T if found; otherwise, null.
        /// </returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the entity type T is not found in the model or when no primary key is defined for the entity type.
        /// </exception>
        /// <remarks>
        /// This is a generic method that can be used for any entity type that inherits from BaseEntity.
        /// <para>
        /// <strong>Deprecated:</strong> Use GetOneAsync instead for better flexibility.
        /// </para>
        /// </remarks>
        public virtual async Task<T?> GetByIdAsync(object id)
        {
            IQueryable<T> query = _dbSet;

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

        /// <summary>
        /// Gets an entity by its primary key with the specified related entities included.
        /// </summary>
        /// <param name="id">The primary key value of the entity to retrieve.</param>
        /// <param name="includes">The related entities to include in the query.</param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains the entity of type T with included relations if found; otherwise, null.
        /// </returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the entity type T is not found in the model or when no primary key is defined for the entity type.
        /// </exception>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="source" /> or <paramref name="predicate" /> is <see langword="null" />.
        /// </exception>
        /// <remarks>
        /// This is a generic method that can be used for any entity type that inherits from BaseEntity.
        /// <para>
        /// <strong>Deprecated:</strong> Use GetOneAsync instead for better flexibility.
        /// </para>
        /// </remarks>
        public async Task<T?> GetByIdAsync(object id, params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _dbSet;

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

            if (includes != null && includes.Length > 0)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            var keyName = primaryKey.Properties[0].Name;

            return await query.FirstOrDefaultAsync(e => EF.Property<object>(e, keyName).Equals(id));
        }

        /// <summary>
        /// Gets a single entity that matches the specified predicate.
        /// </summary>
        /// <param name="predicate">The condition to filter entities.</param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains the first entity that matches the predicate; otherwise, null.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="source" /> or <paramref name="predicate" /> is <see langword="null" />.
        /// </exception>
        public async Task<T?> GetOneAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.FirstOrDefaultAsync(predicate);
        }

        /// <summary>
        /// Gets a single entity that matches the specified predicate with the specified related entities included.
        /// </summary>
        /// <param name="predicate">The condition to filter entities.</param>
        /// <param name="includes">The related entities to include in the query.</param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains the first entity that matches the predicate with included relations; otherwise, null.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="source" /> or <paramref name="predicate" /> is <see langword="null" />.
        /// </exception>
        public async Task<T?> GetOneAsync(
            Expression<Func<T, bool>> predicate,
            params Expression<Func<T, object>>[] includes
        )
        {
            IQueryable<T> query = _dbSet;

            if (includes != null && includes.Length > 0)
            {
                foreach (var include in includes)
                {
                    query = ProcessInclude(query, include);
                }
            }

            return await query.FirstOrDefaultAsync(predicate);
        }

        /// <summary>
        /// Gets a single entity that matches the specified predicate with the specified related entities included using string navigation properties.
        /// </summary>
        /// <param name="predicate">The condition to filter entities.</param>
        /// <param name="includes">The names of the related entities to include in the query.</param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains the first entity that matches the predicate with included relations; otherwise, null.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="source" /> or <paramref name="predicate" /> is <see langword="null" />.
        /// </exception>
        public async Task<T?> GetOneAsync(
            Expression<Func<T, bool>> predicate,
            params string[] includes
        )
        {
            IQueryable<T> query = _dbSet;

            if (includes != null && includes.Length > 0)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            return await query.FirstOrDefaultAsync(predicate);
        }

        /// <summary>
        /// Gets a queryable collection of entities.
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains an IQueryable of entities with no tracking enabled.
        /// </returns>
        /// <remarks>
        /// This method returns a queryable with AsNoTracking() enabled for better performance when entities are not being modified.
        /// </remarks>
        public virtual async Task<IQueryable<T>> GetQueryAsync()
        {
            IQueryable<T> query = _dbSet.AsNoTracking();

            return await Task.FromResult(query);
        }

        /// <summary>
        /// Gets a queryable collection of entities with the specified related entities included.
        /// Supports nested includes using include path syntax.
        /// </summary>
        /// <param name="includes">The related entities to include in the query. Supports nested includes.</param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains an IQueryable of entities with no tracking enabled.
        /// </returns>
        /// <remarks>
        /// This method returns a queryable with AsNoTracking() enabled for better performance when entities are not being modified.
        /// </remarks>
        public async Task<IQueryable<T>> GetQueryAsync(
            params string[] includes
        )
        {
            IQueryable<T> query = _dbSet.AsNoTracking();

            if (includes != null && includes.Length > 0)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            return await Task.FromResult(query);
        }

        /// <summary>
        /// Gets a queryable collection of entities with the specified related entities included.
        /// Supports nested includes using Select() syntax.
        /// </summary>
        /// <param name="includes">The related entities to include in the query. Supports nested includes.</param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains an IQueryable of entities with no tracking enabled.
        /// </returns>
        /// <remarks>
        /// This method returns a queryable with AsNoTracking() enabled for better performance when entities are not being modified.
        /// Supports nested includes using Select() syntax, e.g., q => q.QuizQuestions.Select(qq => qq.QuizAnswers)
        /// </remarks>
        public virtual async Task<IQueryable<T>> GetQueryAsync(
            params Expression<Func<T, object>>[] includes
        )
        {
            IQueryable<T> query = _dbSet.AsNoTracking();

            if (includes != null && includes.Length > 0)
            {
                foreach (var include in includes)
                {
                    query = ProcessInclude(query, include);
                }
            }

            return await Task.FromResult(query);
        }

        /// <summary>
        /// Processes an include expression and applies it to the query.
        /// Handles both simple and nested includes using Select() syntax.
        /// </summary>
        /// <param name="query">The current query</param>
        /// <param name="include">The include expression to process</param>
        /// <returns>The query with the include applied</returns>
        protected IQueryable<T> ProcessInclude(
            IQueryable<T> query,
            Expression<Func<T, object>> include
        )
        {
            Expression? expression = include.Body;

            // Handle boxing conversion
            if (expression is UnaryExpression unary && unary.NodeType == ExpressionType.Convert)
            {
                expression = unary.Operand;
            }

            string path = "";

            while (expression != null)
            {
                switch (expression)
                {
                    case MemberExpression memberExpression:
                        path = string.IsNullOrEmpty(path)
                            ? memberExpression.Member.Name
                            : memberExpression.Member.Name + "." + path;
                        expression =
                            memberExpression.Expression is ParameterExpression
                                ? null
                                : memberExpression.Expression;
                        break;

                    case MethodCallExpression methodCall when methodCall.Method.Name == "Select":
                        var sourceExp = methodCall.Arguments[0];
                        var selectorExp = methodCall.Arguments[1];

                        if (
                            selectorExp is UnaryExpression selectorUnary
                            && selectorUnary.Operand is LambdaExpression selectorLambda
                        )
                        {
                            path = string.IsNullOrEmpty(path)
                                ? GetMemberName(selectorLambda.Body)
                                : GetMemberName(selectorLambda.Body) + "." + path;
                        }
                        else if (selectorExp is LambdaExpression directLambda)
                        {
                            path = string.IsNullOrEmpty(path)
                                ? GetMemberName(directLambda.Body)
                                : GetMemberName(directLambda.Body) + "." + path;
                        }

                        expression = sourceExp;
                        break;

                    default:
                        throw new ArgumentException(
                            $"Unsupported expression type: {expression.GetType().Name}"
                        );
                }
            }

            return query.Include(path);
        }

        private string GetMemberName(Expression expression)
        {
            return expression is MemberExpression memberExp
                ? memberExp.Member.Name
                : throw new ArgumentException(
                    $"Unsupported expression type: {expression.GetType().Name}"
                );
        }

        /// <summary>
        /// Adds a new entity to the repository.
        /// </summary>
        /// <param name="entity">The entity to add.</param>
        /// <returns>A task that represents the asynchronous add operation.</returns>
        /// <exception cref="InvalidOperationException">Thrown when the entity cannot be added to the database.</exception>
        /// <remarks>
        /// This method only adds the entity to the context. Call SaveChanges to persist changes to the database.
        /// </remarks>
        public async Task AddAsync(T entity)
        {
            var entry = await _dbSet.AddAsync(entity);
        }

        /// <summary>
        /// Updates an existing entity in the repository.
        /// </summary>
        /// <param name="entity">The entity to update.</param>
        /// <returns>A task that represents the asynchronous update operation.</returns>
        /// <remarks>
        /// This method marks the entity as modified in the context. Call SaveChanges to persist changes to the database.
        /// If the entity is detached, it will be attached to the context before updating.
        /// </remarks>
        public Task UpdateAsync(T entity)
        {
            if (_context.Entry(entity).State == EntityState.Detached)
            {
                _dbSet.Attach(entity);
            }

            _dbSet.Update(entity);
            return Task.CompletedTask;
        }

        /// <summary>
        /// Deletes an entity from the repository.
        /// </summary>
        /// <param name="entity">The entity to delete.</param>
        /// <returns>A task that represents the asynchronous delete operation.</returns>
        /// <remarks>
        /// <para>
        /// If the entity implements SoftDeletableEntity, it will be soft deleted by calling the Delete() method.
        /// Otherwise, the entity will be permanently removed from the database.
        /// </para>
        /// <para>
        /// This method only marks the entity for deletion in the context. Call SaveChanges to persist changes to the database.
        /// If the entity is detached, it will be attached to the context before deleting.
        /// </para>
        /// </remarks>
        public Task DeleteAsync(T entity)
        {
            if (entity is SoftDeletableEntity<K> softDeletable)
            {
                softDeletable.Delete();
                _dbSet.Update(entity);
                return Task.CompletedTask;
            }

            if (_context.Entry(entity).State == EntityState.Detached)
            {
                _dbSet.Attach(entity);
            }

            _dbSet.Remove(entity);
            return Task.CompletedTask;
        }

        public async Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null)
        {
            if (predicate != null)
                return await _dbSet.AsNoTracking().CountAsync(predicate);
            return await _dbSet.AsNoTracking().CountAsync();
        }

    }
}
