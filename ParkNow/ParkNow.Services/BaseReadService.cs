using System.Linq.Dynamic.Core;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using ParkNow.Model.Exceptions;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;
using ParkNow.Services.Database;

namespace ParkNow.Services;

/// <summary>
/// Generic read service: filtering, sorting and paging are translated to SQL (IQueryable),
/// page size is capped at <see cref="BaseSearchObject.MaxPageSize"/>.
/// </summary>
public abstract class BaseReadService<TEntity, TResponse, TSearch> : IBaseReadService<TResponse, TSearch>
    where TEntity : class
    where TSearch : BaseSearchObject, new()
{
    protected readonly ParkNowDbContext _dbContext;
    protected readonly IMapper _mapper;

    protected BaseReadService(ParkNowDbContext dbContext, IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }

    /// <summary>
    /// Columns a client may sort by. Anything else in SortBy is rejected.
    /// </summary>
    protected virtual IReadOnlyCollection<string> AllowedSortColumns => Array.Empty<string>();

    /// <summary>
    /// Sort used when the client does not ask for one. Newest records first by default.
    /// </summary>
    protected virtual string DefaultSort => "Id desc";

    /// <summary>
    /// Includes needed to map list items. Override in derived services.
    /// </summary>
    protected virtual IQueryable<TEntity> IncludeRelatedEntities(IQueryable<TEntity> query, TSearch search) => query;

    /// <summary>
    /// Includes needed to map a single record on the details endpoint.
    /// </summary>
    protected virtual IQueryable<TEntity> IncludeDetails(IQueryable<TEntity> query) => query;

    /// <summary>
    /// Search filters, applied in the database. Override in derived services.
    /// </summary>
    protected virtual IQueryable<TEntity> ApplyFilters(IQueryable<TEntity> query, TSearch search) => query;

    /// <summary>
    /// Adds computed data to mapped responses (e.g. CanDelete) with one extra query for the whole page.
    /// </summary>
    protected virtual Task EnrichAsync(IReadOnlyList<TResponse> items, CancellationToken cancellationToken) => Task.CompletedTask;

    public virtual async Task<PageResult<TResponse>> GetAllAsync(TSearch? search = null, CancellationToken cancellationToken = default)
    {
        search ??= new TSearch();

        var query = _dbContext.Set<TEntity>().AsNoTracking();
        query = IncludeRelatedEntities(query, search);
        query = ApplyFilters(query, search);

        int? totalCount = null;
        if (search.IncludeTotalCount == true)
        {
            totalCount = await query.CountAsync(cancellationToken);
        }

        query = ApplySorting(query, search.SortBy);

        var page = Math.Max(search.Page ?? 1, 1);
        var pageSize = Math.Clamp(search.PageSize ?? BaseSearchObject.DefaultPageSize, 1, BaseSearchObject.MaxPageSize);

        var entities = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var items = _mapper.Map<List<TResponse>>(entities);
        await EnrichAsync(items, cancellationToken);

        return new PageResult<TResponse>
        {
            Items = items,
            TotalCount = totalCount
        };
    }

    public virtual async Task<TResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await IncludeDetails(_dbContext.Set<TEntity>().AsNoTracking())
            .FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id, cancellationToken);

        if (entity == null)
        {
            throw new NotFoundException($"{EntityDisplayName} nije pronađen.");
        }

        var response = _mapper.Map<TResponse>(entity);
        await EnrichAsync(new[] { response }, cancellationToken);
        return response;
    }

    /// <summary>
    /// Name used in user-facing messages, e.g. "Parking". Override with a Bosnian display name.
    /// </summary>
    protected virtual string EntityDisplayName => typeof(TEntity).Name;

    private IQueryable<TEntity> ApplySorting(IQueryable<TEntity> query, string? sortBy)
    {
        if (string.IsNullOrWhiteSpace(sortBy))
        {
            return query.OrderBy(DefaultSort);
        }

        var parts = sortBy.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var column = AllowedSortColumns.FirstOrDefault(c => c.Equals(parts[0], StringComparison.OrdinalIgnoreCase));
        if (column == null || parts.Length > 2)
        {
            throw new ClientException($"Sortiranje po '{sortBy}' nije podržano.");
        }

        var descending = parts.Length == 2 && parts[1].Equals("desc", StringComparison.OrdinalIgnoreCase);
        if (parts.Length == 2 && !descending && !parts[1].Equals("asc", StringComparison.OrdinalIgnoreCase))
        {
            throw new ClientException("Smjer sortiranja mora biti 'asc' ili 'desc'.");
        }

        return query.OrderBy($"{column} {(descending ? "desc" : "asc")}");
    }
}
