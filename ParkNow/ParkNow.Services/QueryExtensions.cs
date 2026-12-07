using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace ParkNow.Services;

public static class QueryExtensions
{
    /// <summary>
    /// Number of rows per key, computed in SQL (GROUP BY ... COUNT). Rows themselves are never loaded.
    /// </summary>
    public static Task<Dictionary<int, int>> CountByAsync<T>(
        this IQueryable<T> query, Expression<Func<T, int>> key, CancellationToken cancellationToken = default)
    {
        return query
            .GroupBy(key)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count, cancellationToken);
    }
}
