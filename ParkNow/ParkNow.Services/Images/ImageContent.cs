using ParkNow.Model.Exceptions;

namespace ParkNow.Services.Images;

/// <summary>
/// Validates uploaded images by their content (magic bytes), not by the file name or the declared type.
/// </summary>
public static class ImageContent
{
    public const int MaxSizeBytes = 2 * 1024 * 1024;
    public const int MaxParkingImageBytes = 5 * 1024 * 1024;

    /// <summary>
    /// Returns the detected MIME type or throws <see cref="ClientException"/>.
    /// </summary>
    public static string Validate(byte[] content, int maxSizeBytes = MaxSizeBytes)
    {
        if (content.Length == 0)
        {
            throw new ClientException("Slika je prazna.");
        }

        if (content.Length > maxSizeBytes)
        {
            throw new ClientException($"Slika može imati najviše {maxSizeBytes / (1024 * 1024)} MB.");
        }

        return Detect(content) ?? throw new ClientException("Dozvoljene su samo JPEG, PNG i WebP slike.");
    }

    public static string? Detect(ReadOnlySpan<byte> content)
    {
        if (content.Length >= 3 && content[0] == 0xFF && content[1] == 0xD8 && content[2] == 0xFF)
        {
            return "image/jpeg";
        }

        if (content.Length >= 8 && content[..8].SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }))
        {
            return "image/png";
        }

        if (content.Length >= 12
            && content[..4].SequenceEqual("RIFF"u8)
            && content[8..12].SequenceEqual("WEBP"u8))
        {
            return "image/webp";
        }

        return null;
    }
}
