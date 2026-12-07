using Microsoft.Extensions.Options;
using ParkNow.Services.Options;

namespace ParkNow.Services.Reservations;

public record RefundDecision(int Percent, decimal Amount, string Message);

/// <summary>
/// How much of the amount actually charged goes back when a paid reservation is cancelled.
/// User: 100% at least FullRefundHours before the start, PartialRefundPercent later, nothing after the start.
/// Admin: always 100%.
/// </summary>
public class RefundPolicy
{
    private readonly RefundOptions _options;

    public RefundPolicy(IOptions<RefundOptions> options)
    {
        _options = options.Value;
    }

    public RefundDecision Evaluate(decimal amountPaid, DateTime startUtc, DateTime nowUtc, bool byAdmin)
    {
        int percent;
        string message;
        if (byAdmin)
        {
            percent = 100;
            message = "Otkazivanje od strane administratora: korisniku se vraća cijeli iznos.";
        }
        else if (nowUtc >= startUtc)
        {
            percent = 0;
            message = "Rezervacija je već počela, pa otkazivanje nema povrata novca.";
        }
        else if (startUtc - nowUtc >= TimeSpan.FromHours(_options.FullRefundHours))
        {
            percent = 100;
            message = $"Otkazivanje {_options.FullRefundHours} h ili više prije početka: povrat cijelog iznosa.";
        }
        else
        {
            percent = _options.PartialRefundPercent;
            message = $"Otkazivanje manje od {_options.FullRefundHours} h prije početka: povrat {percent}% iznosa.";
        }

        var amount = Math.Round(amountPaid * percent / 100m, 2, MidpointRounding.AwayFromZero);
        return new RefundDecision(percent, amount, message);
    }
}
