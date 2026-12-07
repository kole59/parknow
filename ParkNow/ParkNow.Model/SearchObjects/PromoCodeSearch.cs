namespace ParkNow.Model.SearchObjects;

public class PromoCodeSearch : BaseSearchObject
{
    public string? Code { get; set; }

    public bool? IsActive { get; set; }

    /// <summary>Codes valid at this moment (UTC).</summary>
    public DateTime? ValidOn { get; set; }
}
