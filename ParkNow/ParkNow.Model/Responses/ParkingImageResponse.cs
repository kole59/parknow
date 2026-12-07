namespace ParkNow.Model.Responses;

/// <summary>Image metadata; the bytes are served by GET /ParkingImages/{id}.</summary>
public class ParkingImageResponse
{
    public int Id { get; set; }

    public int ParkingId { get; set; }

    public string MimeType { get; set; } = string.Empty;

    public bool IsCover { get; set; }

    public int SizeBytes { get; set; }

    public DateTime CreatedAt { get; set; }
}
