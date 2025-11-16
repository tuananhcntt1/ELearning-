using System.Linq.Expressions;
using System.Reflection;

namespace ELearningAPI.Application.Common
{
    public static class FilterHelper
    {
        /// <summary>
        /// Applies dynamic sorting to an <see cref="IQueryable{T}"/> based on a specified property name and sort direction.
        /// </summary>
        /// <typeparam name="T">The type of the elements in the query.</typeparam>
        /// <param name="query">The queryable data source to apply sorting to.</param>
        /// <param name="orderBy">The property name to sort by (case-insensitive).</param>
        /// <param name="isDescending">Whether the sorting should be in descending order.</param>
        /// <returns>
        /// A new <see cref="IQueryable{T}"/> with the sorting applied if the property is valid; 
        /// otherwise, returns the original query without any sorting.
        /// </returns>
        public static IQueryable<T> ApplySorting<T>(this IQueryable<T> query, string? orderBy, bool isDescending)
        {
            if (string.IsNullOrWhiteSpace(orderBy)) return query;

            var property = typeof(T).GetProperty(orderBy, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
            if (property == null) return query;

            var param = Expression.Parameter(typeof(T), "x");
            var propertyAccess = Expression.MakeMemberAccess(param, property);
            var orderByExp = Expression.Lambda(propertyAccess, param);

            string methodName = isDescending ? "OrderByDescending" : "OrderBy";

            var resultExp = Expression.Call(
                typeof(Queryable),
                methodName,
                new Type[] { typeof(T), property.PropertyType },
                query.Expression,
                Expression.Quote(orderByExp));

            return query.Provider.CreateQuery<T>(resultExp);
        }

        public static IQueryable<T> ApplyPagination<T>(this IQueryable<T> query, int page, int pageSize)
        {
            int skip = (page - 1) * pageSize;
            return query.Skip(skip).Take(pageSize);
        }
    }
}
