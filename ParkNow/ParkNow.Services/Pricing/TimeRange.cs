namespace ParkNow.Services.Pricing;

/// <summary>
/// Daily time window of a tariff or opening hours. From == To means the whole day; From &gt; To crosses midnight.
/// </summary>
public readonly record struct TimeRange(TimeOnly From, TimeOnly To)
{
    public bool IsWholeDay => From == To;

    public bool Contains(TimeOnly time) =>
        IsWholeDay || (From < To ? time >= From && time < To : time >= From || time < To);

    /// <summary>The window as minute intervals [start, end) within 0..1440, split at midnight.</summary>
    public IEnumerable<(int Start, int End)> ToMinuteIntervals()
    {
        var from = From.Hour * 60 + From.Minute;
        var to = To.Hour * 60 + To.Minute;
        if (from == to)
        {
            yield return (0, 1440);
        }
        else if (from < to)
        {
            yield return (from, to);
        }
        else
        {
            yield return (from, 1440);
            if (to > 0)
            {
                yield return (0, to);
            }
        }
    }

    public bool Overlaps(TimeRange other) =>
        ToMinuteIntervals().Any(a => other.ToMinuteIntervals().Any(b => a.Start < b.End && b.Start < a.End));

    /// <summary>Minutes from midnight at which this window starts or ends.</summary>
    public IEnumerable<int> Boundaries()
    {
        if (!IsWholeDay)
        {
            yield return From.Hour * 60 + From.Minute;
            yield return To.Hour * 60 + To.Minute;
        }
    }
}
