using Microsoft.EntityFrameworkCore;
using ParkNow.Model.Exceptions;
using ParkNow.Model.Responses;
using ParkNow.Services.Database;
using ParkNow.Services.Images;

namespace ParkNow.Services;

/// <summary>
/// Parking photos (equivalent of Asset in the reference project). Up to 10 per parking, one is the cover.
/// Metadata queries never load the image bytes.
/// </summary>
public class ParkingImageService : IParkingImageService
{
    public const int MaxImagesPerParking = 10;

    private readonly ParkNowDbContext _dbContext;

    public ParkingImageService(ParkNowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<ParkingImageResponse>> GetByParkingAsync(int parkingId, CancellationToken cancellationToken = default)
    {
        return Metadata(_dbContext.ParkingImages.Where(i => i.ParkingId == parkingId))
            .OrderByDescending(i => i.IsCover).ThenBy(i => i.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<(byte[] Content, string MimeType)> GetContentAsync(int id, CancellationToken cancellationToken = default)
    {
        var image = await _dbContext.ParkingImages.AsNoTracking()
            .Where(i => i.Id == id)
            .Select(i => new { i.Content, i.MimeType })
            .FirstOrDefaultAsync(cancellationToken);

        if (image == null || image.Content.Length == 0)
        {
            throw new NotFoundException("Slika nije pronađena.");
        }

        return (image.Content, image.MimeType);
    }

    public async Task<ParkingImageResponse> UploadAsync(int parkingId, byte[] content, CancellationToken cancellationToken = default)
    {
        var mimeType = ImageContent.Validate(content, ImageContent.MaxParkingImageBytes);

        if (!await _dbContext.Parkings.AnyAsync(p => p.Id == parkingId, cancellationToken))
        {
            throw new NotFoundException("Parking nije pronađen.");
        }

        var count = await _dbContext.ParkingImages.CountAsync(i => i.ParkingId == parkingId, cancellationToken);
        if (count >= MaxImagesPerParking)
        {
            throw new ClientException($"Parking može imati najviše {MaxImagesPerParking} slika.");
        }

        var image = new ParkingImage
        {
            ParkingId = parkingId,
            Content = content,
            MimeType = mimeType,
            IsCover = count == 0
        };
        _dbContext.ParkingImages.Add(image);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return await GetMetadataAsync(image.Id, cancellationToken);
    }

    public async Task<ParkingImageResponse> SetCoverAsync(int id, CancellationToken cancellationToken = default)
    {
        var image = await _dbContext.ParkingImages
            .Where(i => i.Id == id)
            .Select(i => new { i.Id, i.ParkingId })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException("Slika nije pronađena.");

        await _dbContext.ParkingImages
            .Where(i => i.ParkingId == image.ParkingId)
            .ExecuteUpdateAsync(s => s.SetProperty(i => i.IsCover, i => i.Id == image.Id), cancellationToken);

        return await GetMetadataAsync(id, cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var image = await _dbContext.ParkingImages
            .Where(i => i.Id == id)
            .Select(i => new { i.Id, i.ParkingId, i.IsCover })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException("Slika nije pronađena.");

        await _dbContext.ParkingImages.Where(i => i.Id == id).ExecuteDeleteAsync(cancellationToken);

        if (image.IsCover)
        {
            var next = await _dbContext.ParkingImages
                .Where(i => i.ParkingId == image.ParkingId)
                .OrderBy(i => i.Id)
                .Select(i => (int?)i.Id)
                .FirstOrDefaultAsync(cancellationToken);
            if (next.HasValue)
            {
                await _dbContext.ParkingImages.Where(i => i.Id == next)
                    .ExecuteUpdateAsync(s => s.SetProperty(i => i.IsCover, true), cancellationToken);
            }
        }
    }

    private async Task<ParkingImageResponse> GetMetadataAsync(int id, CancellationToken cancellationToken) =>
        await Metadata(_dbContext.ParkingImages.Where(i => i.Id == id)).FirstAsync(cancellationToken);

    private static IQueryable<ParkingImageResponse> Metadata(IQueryable<ParkingImage> query) =>
        query.AsNoTracking().Select(i => new ParkingImageResponse
        {
            Id = i.Id,
            ParkingId = i.ParkingId,
            MimeType = i.MimeType,
            IsCover = i.IsCover,
            SizeBytes = i.Content.Length,
            CreatedAt = i.CreatedAt
        });
}
