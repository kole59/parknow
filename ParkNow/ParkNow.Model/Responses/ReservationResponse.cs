using ParkNow.Model.Enums;

namespace ParkNow.Model.Responses;

public class ReservationResponse
{
    public int Id { get; set; }

    public string Code { get; set; } = string.Empty;

    public int UserId { get; set; }

    public string UserFullName { get; set; } = string.Empty;

    public int ParkingId { get; set; }

    public string ParkingName { get; set; } = string.Empty;

    public string ParkingAddress { get; set; } = string.Empty;

    public string CityName { get; set; } = string.Empty;

    public string ZoneName { get; set; } = string.Empty;

    public int ParkingSpotId { get; set; }

    public string SpotLabel { get; set; } = string.Empty;

    public int VehicleId { get; set; }

    public string LicensePlate { get; set; } = string.Empty;

    public string VehicleTypeName { get; set; } = string.Empty;

    public int StatusId { get; set; }

    public ReservationStatusCode StatusCode { get; set; }

    public string StatusName { get; set; } = string.Empty;

    public string StatusColorHex { get; set; } = string.Empty;

    public int? EventId { get; set; }

    public string? EventName { get; set; }

    public string? PromoCode { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public DateTime? PaymentDeadline { get; set; }

    public decimal BasePrice { get; set; }

    public decimal SubscriptionDiscount { get; set; }

    public decimal PromoDiscount { get; set; }

    public decimal TotalPrice { get; set; }

    public string? AppliedTariffSummary { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    /// <summary>What the current user may do now: values from ReservationActions.</summary>
    public List<string> AllowedActions { get; set; } = new();

    public bool IsPaid { get; set; }

    /// <summary>Amount actually charged (from the payment), null when unpaid.</summary>
    public decimal? AmountPaid { get; set; }

    /// <summary>Total refunded so far.</summary>
    public decimal? AmountRefunded { get; set; }

    public bool CanReview { get; set; }

    /// <summary>What cancelling now would return; null when cancelling is not possible.</summary>
    public CancelRefundPreview? CancelRefundPreview { get; set; }

    /// <summary>Filled on the details endpoint only.</summary>
    public List<ReservationAuditLogResponse>? AuditLog { get; set; }
}

public class CancelRefundPreview
{
    public int Percent { get; set; }

    public decimal Amount { get; set; }

    /// <summary>Conditions shown in the cancel dialog, e.g. "Otkazivanje 2 h ili više prije početka: povrat 100%".</summary>
    public string Message { get; set; } = string.Empty;
}

public class ReservationAuditLogResponse
{
    public string? FromStatusName { get; set; }

    public string ToStatusName { get; set; } = string.Empty;

    public string ToStatusColorHex { get; set; } = string.Empty;

    /// <summary>"Sistem" when the change was automatic (expiry, completion).</summary>
    public string ChangedBy { get; set; } = string.Empty;

    public DateTime ChangedAt { get; set; }

    public string? Reason { get; set; }
}
