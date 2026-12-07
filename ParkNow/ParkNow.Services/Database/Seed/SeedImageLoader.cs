using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ParkNow.Services.Database;

/// <summary>
/// Fills image columns of seeded rows from embedded JPEG resources (SeedImages/*.jpg).
/// Seed rows are created by the migration with empty images so the migration stays small.
/// Runs only once: when seeded parking images are still empty (first start on a fresh database).
/// </summary>
public static class SeedImageLoader
{
    private const int SeededParkingImages = 40;
    private const int SeededUsers = 12;
    private const int SeededEvents = 3;
    private const int SeededAnnouncements = 4;

    public static async Task LoadAsync(ParkNowDbContext db, ILogger logger, CancellationToken cancellationToken = default)
    {
        var parkingImages = await db.ParkingImages
            .Where(x => x.Id <= SeededParkingImages && x.Content.Length == 0)
            .ToListAsync(cancellationToken);

        if (parkingImages.Count == 0)
        {
            return;
        }

        foreach (var image in parkingImages)
        {
            var index = (image.Id - 1) % 2 + 1;
            image.Content = Read($"parking-{image.ParkingId:00}-{index}.jpg");
        }

        var users = await db.Users
            .Where(x => x.Id <= SeededUsers && x.ProfileImage == null)
            .ToListAsync(cancellationToken);
        foreach (var user in users)
        {
            user.ProfileImage = Read($"user-{user.Id:00}.jpg");
        }

        var events = await db.Events
            .Where(x => x.Id <= SeededEvents && x.Image == null)
            .ToListAsync(cancellationToken);
        foreach (var item in events)
        {
            item.Image = Read($"event-{item.Id}.jpg");
        }

        var announcements = await db.Announcements
            .Where(x => x.Id <= SeededAnnouncements && x.Image == null)
            .ToListAsync(cancellationToken);
        foreach (var item in announcements)
        {
            item.Image = Read($"announcement-{item.Id}.jpg");
        }

        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation(
            "Seed images loaded: {Parking} parking, {Users} user, {Events} event, {Announcements} announcement images",
            parkingImages.Count, users.Count, events.Count, announcements.Count);
    }

    private static byte[] Read(string fileName)
    {
        var assembly = typeof(SeedImageLoader).Assembly;
        using var stream = assembly.GetManifestResourceStream($"SeedImages/{fileName}")
            ?? throw new InvalidOperationException($"Seed image '{fileName}' is not embedded.");
        using var memory = new MemoryStream();
        stream.CopyTo(memory);
        return memory.ToArray();
    }
}
