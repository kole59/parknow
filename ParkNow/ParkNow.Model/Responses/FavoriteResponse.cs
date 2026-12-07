namespace ParkNow.Model.Responses;

public class FavoriteResponse
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int ParkingId { get; set; }

    public string ParkingName { get; set; } = string.Empty;

    public string ParkingAddress { get; set; } = string.Empty;

    public string CityName { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}
