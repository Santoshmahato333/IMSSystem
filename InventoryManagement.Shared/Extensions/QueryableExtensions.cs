using System.Linq.Expressions;

namespace InventoryManagement.Shared.Extensions;

/// <summary>
/// Extensions for IQueryable to support common operations
/// </summary>
public static class QueryableExtensions
{
    /// <summary>
    /// Apply pagination to a queryable
    /// </summary>
    public static IQueryable<T> Paginate<T>(this IQueryable<T> query, int pageNumber, int pageSize)
    {
        return query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize);
    }
    
    /// <summary>
    /// Apply ordering dynamically
    /// </summary>
    public static IQueryable<T> OrderByProperty<T>(this IQueryable<T> source, string propertyName, bool descending = false)
    {
        if (string.IsNullOrWhiteSpace(propertyName))
            return source;
            
        var parameter = Expression.Parameter(typeof(T), "x");
        var property = Expression.Property(parameter, propertyName);
        var lambda = Expression.Lambda(property, parameter);
        
        var methodName = descending ? "OrderByDescending" : "OrderBy";
        var resultExpression = Expression.Call(
            typeof(Queryable),
            methodName,
            new Type[] { typeof(T), property.Type },
            source.Expression,
            Expression.Quote(lambda));
            
        return source.Provider.CreateQuery<T>(resultExpression);
    }
}
