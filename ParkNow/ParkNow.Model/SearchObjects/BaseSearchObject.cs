namespace ParkNow.Model.SearchObjects;

public class BaseSearchObject
{
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 100;

    public int? Page { get; set; } = 1;

    public int? PageSize { get; set; } = DefaultPageSize;

    public bool? IncludeTotalCount { get; set; } = false;

    /// <summary>
    /// Column name optionally followed by "asc" or "desc", e.g. "Name desc".
    /// Only columns whitelisted by the service are accepted.
    /// </summary>
    public string? SortBy { get; set; }
}
