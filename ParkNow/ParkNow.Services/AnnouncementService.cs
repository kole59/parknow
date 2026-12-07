using FluentValidation;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using ParkNow.Model.Constants;
using ParkNow.Model.Enums;
using ParkNow.Model.Exceptions;
using ParkNow.Model.Requests;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;
using ParkNow.Services.Database;
using ParkNow.Services.Images;
using ParkNow.Services.Realtime;

namespace ParkNow.Services;

/// <summary>
/// News published by admins (title, text, image, date). Publishing notifies users of the chosen city, or everyone.
/// </summary>
public class AnnouncementService : BaseCRUDService<Announcement, AnnouncementResponse, AnnouncementSearch, AnnouncementUpsertRequest, AnnouncementUpsertRequest>, IAnnouncementService
{
    private readonly IAuthenticatedUserAccessor _currentUser;
    private readonly RealtimeDispatcher _realtime;

    public AnnouncementService(ParkNowDbContext dbContext, IMapper mapper, IValidator<AnnouncementUpsertRequest> validator,
        IAuthenticatedUserAccessor currentUser, RealtimeDispatcher realtime)
        : base(dbContext, mapper, validator, validator)
    {
        _currentUser = currentUser;
        _realtime = realtime;
    }

    protected override string EntityDisplayName => "Obavijest";

    protected override IReadOnlyCollection<string> AllowedSortColumns => new[] { "PublishedAt", "Title" };

    protected override string DefaultSort => "PublishedAt desc";

    protected override IQueryable<Announcement> IncludeRelatedEntities(IQueryable<Announcement> query, AnnouncementSearch search)
        => query.Include(a => a.City).Include(a => a.CreatedByUser);

    protected override IQueryable<Announcement> IncludeDetails(IQueryable<Announcement> query)
        => query.Include(a => a.City).Include(a => a.CreatedByUser);

    protected override IQueryable<Announcement> ApplyFilters(IQueryable<Announcement> query, AnnouncementSearch search)
    {
        if (!string.IsNullOrWhiteSpace(search.Title)) query = query.Where(a => a.Title.Contains(search.Title.Trim()));
        if (search.CityId.HasValue) query = query.Where(a => a.CityId == search.CityId);
        if (search.ForCityId.HasValue) query = query.Where(a => a.CityId == null || a.CityId == search.ForCityId);
        if (search.DateFrom.HasValue) query = query.Where(a => a.PublishedAt >= search.DateFrom);
        if (search.DateTo.HasValue) query = query.Where(a => a.PublishedAt < search.DateTo);
        return query;
    }

    public override async Task<AnnouncementResponse> InsertAsync(AnnouncementUpsertRequest request, CancellationToken cancellationToken = default)
    {
        var response = await base.InsertAsync(request, cancellationToken);
        await _realtime.FlushNotificationsAsync(cancellationToken);
        return response;
    }

    protected override async Task BeforeInsertAsync(AnnouncementUpsertRequest request, Announcement entity, CancellationToken cancellationToken)
    {
        await NormalizeAndCheckAsync(entity, cancellationToken);
        entity.PublishedAt = DateTime.UtcNow;
        entity.CreatedByUserId = _currentUser.GetRequiredUserId();

        // Saved in the same SaveChanges as the announcement.
        var userIds = await _dbContext.Users
            .Where(u => u.IsActive && !u.IsBlocked && u.UserRoles.Any(ur => ur.Role.Name == Roles.User))
            .Where(u => entity.CityId == null || u.CityId == entity.CityId)
            .Select(u => u.Id)
            .ToListAsync(cancellationToken);
        var body = entity.Content.Length > 200 ? entity.Content[..197] + "..." : entity.Content;
        foreach (var userId in userIds)
        {
            _dbContext.Notifications.Add(new Notification { UserId = userId, Type = NotificationType.Announcement, Title = entity.Title, Body = body });
        }
    }

    protected override Task BeforeUpdateAsync(AnnouncementUpsertRequest request, Announcement entity, CancellationToken cancellationToken)
        => NormalizeAndCheckAsync(entity, cancellationToken);

    public async Task<(byte[] Content, string MimeType)> GetImageAsync(int id, CancellationToken cancellationToken = default)
    {
        var image = await _dbContext.Announcements.AsNoTracking()
            .Where(a => a.Id == id)
            .Select(a => new { a.Image, a.ImageMimeType })
            .FirstOrDefaultAsync(cancellationToken);
        if (image?.Image == null || image.Image.Length == 0 || image.ImageMimeType == null)
        {
            throw new NotFoundException("Slika nije pronađena.");
        }

        return (image.Image, image.ImageMimeType);
    }

    public async Task<AnnouncementResponse> SetImageAsync(int id, byte[] content, CancellationToken cancellationToken = default)
    {
        var mimeType = ImageContent.Validate(content, ImageContent.MaxParkingImageBytes);
        var entity = await FindTrackedAsync(id, cancellationToken);
        entity.Image = content;
        entity.ImageMimeType = mimeType;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task<AnnouncementResponse> RemoveImageAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await FindTrackedAsync(id, cancellationToken);
        entity.Image = null;
        entity.ImageMimeType = null;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return await GetByIdAsync(id, cancellationToken);
    }

    private async Task NormalizeAndCheckAsync(Announcement entity, CancellationToken cancellationToken)
    {
        entity.Title = entity.Title.Trim();
        entity.Content = entity.Content.Trim();
        if (entity.CityId.HasValue && !await _dbContext.Cities.AnyAsync(c => c.Id == entity.CityId, cancellationToken))
        {
            throw new ClientException("Odabrani grad ne postoji.");
        }
    }
}
