using ParkNow.Model.Responses;

namespace ParkNow.Services;

/// <summary>
/// Fills CanDelete / DeleteBlockedReason from a list of usage checks, first match wins.
/// </summary>
public static class DeleteGuard
{
    public static void Apply<T>(IEnumerable<T> items, Func<T, string?> reason) where T : IDeletableResponse
    {
        foreach (var item in items)
        {
            item.DeleteBlockedReason = reason(item);
            item.CanDelete = item.DeleteBlockedReason == null;
        }
    }

    /// <summary>
    /// Counts per key as a dictionary, e.g. parkings per city. Missing keys mean zero.
    /// </summary>
    public static int Count(this IReadOnlyDictionary<int, int> counts, int id) => counts.TryGetValue(id, out var c) ? c : 0;

    /// <summary>
    /// "1 parking", "3 parkinga" style text for Bosnian messages.
    /// </summary>
    public static string Plural(int count, string one, string few, string many)
    {
        var lastTwo = count % 100;
        var last = count % 10;
        var word = last == 1 && lastTwo != 11 ? one
            : last is >= 2 and <= 4 && lastTwo is < 12 or > 14 ? few
            : many;
        return $"{count} {word}";
    }
}
