namespace ParkNow.Model.Responses;

public class AvailableSpotsResponse
{
    public int ParkingId { get; set; }

    public DateTime From { get; set; }

    public DateTime To { get; set; }

    public int TotalSpots { get; set; }

    public List<ParkingSpotResponse> Spots { get; set; } = new();
}
