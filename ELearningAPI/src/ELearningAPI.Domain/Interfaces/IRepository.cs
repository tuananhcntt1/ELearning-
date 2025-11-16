using ELearningAPI.Domain.Common;
using System.Linq.Expressions;

namespace ELearningAPI.Domain.Interfaces
{
    public interface IRepository<T, K>
        where T : BaseEntity<K>
    {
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
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="source" /> or <paramref name="predicate" /> is <see langword="null" />.
        /// </exception>
        /// <remarks>
        /// This is a generic method that can be used for any entity type that inherits from BaseEntity.
        /// <para>
        /// <strong>Deprecated:</strong> Use GetOneAsync instead for better flexibility.
        /// </para>
        /// </remarks>
        Task<T?> GetByIdAsync(object id);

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
        Task<T?> GetByIdAsync(object id, params Expression<Func<T, object>>[] includes);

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
        Task<T?> GetOneAsync(Expression<Func<T, bool>> predicate);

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
        Task<T?> GetOneAsync(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes);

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
        Task<T?> GetOneAsync(Expression<Func<T, bool>> predicate, params string[] includes);

        /// <summary>
        /// Gets a queryable collection of entities.
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains an IQueryable of entities with no tracking enabled.
        /// </returns>
        /// <remarks>
        /// This method returns a queryable with AsNoTracking() enabled for better performance when entities are not being modified.
        /// </remarks>
        Task<IQueryable<T>> GetQueryAsync();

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
        Task<IQueryable<T>> GetQueryAsync(params string[] includes);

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
        Task<IQueryable<T>> GetQueryAsync(params Expression<Func<T, object>>[] includes);

        /// <summary>
        /// Adds a new entity to the repository.
        /// </summary>
        /// <param name="entity">The entity to add.</param>
        /// <returns>A task that represents the asynchronous add operation.</returns>
        /// <exception cref="InvalidOperationException">Thrown when the entity cannot be added to the database.</exception>
        /// <remarks>
        /// This method only adds the entity to the context. Call SaveChanges to persist changes to the database.
        /// </remarks>
        Task AddAsync(T entity);

        /// <summary>
        /// Updates an existing entity in the repository.
        /// </summary>
        /// <param name="entity">The entity to update.</param>
        /// <returns>A task that represents the asynchronous update operation.</returns>
        /// <remarks>
        /// This method marks the entity as modified in the context. Call SaveChanges to persist changes to the database.
        /// If the entity is detached, it will be attached to the context before updating.
        /// </remarks>
        Task UpdateAsync(T entity);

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
        Task DeleteAsync(T entity);


        Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null);

    }
}
