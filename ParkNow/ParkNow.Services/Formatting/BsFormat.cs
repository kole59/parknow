using System.Globalization;

namespace ParkNow.Services.Formatting;

/// <summary>
/// Bosnian number formatting (decimal comma) without depending on ICU culture data in the container.
/// </summary>
public static class BsFormat
{
    public static string Number(double value, int decimals = 1)
        => value.ToString("N" + decimals, CultureInfo.InvariantCulture).Replace(",", " ").Replace('.', ',').Replace(" ", ".");

    public static string Number(decimal value, int decimals = 2) => Number((double)value, decimals);

    public static string Money(decimal value) => Number(value, 2) + " KM";

    public static string Percent(double value, int decimals = 1) => Number(value, decimals) + " %";

    public static string Plural(int count, string one, string few, string many) => DeleteGuard.Plural(count, one, few, many);
}
