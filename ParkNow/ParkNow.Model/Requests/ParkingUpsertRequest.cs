namespace ParkNow.Model.Requests;

public class ParkingUpsertRequest
{
    public string Name { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string? Description { get; set; }

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    public int CityId { get; set; }

    public int ZoneId { get; set; }

    public decimal BaseHourlyRate { get; set; }

    public decimal? DailyMaxPrice { get; set; }

    public TimeOnly? OpenFrom { get; set; }

    public TimeOnly? OpenTo { get; set; }

    public bool IsActive { get; set; } = true;
}
