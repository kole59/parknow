using FluentValidation;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ParkNow.Model.Constants;
using ParkNow.Model.Enums;
using ParkNow.Model.Exceptions;
using ParkNow.Model.Requests;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;
using ParkNow.Services.Database;
using ParkNow.Services.Options;

namespace ParkNow.Services;

/// <summary>
/// Parking reviews. A user reviews a parking once, from one of their completed reservations,
/// within ReviewWindowDays after it ended, and may change or remove the review for 48 hours.
/// Admins remove inappropriate reviews. Ratings feed the recommender and the parking's average.
/// </summary>
public class ReviewService : BaseReadService<Review, ReviewResponse, ReviewSearch>, IReviewService
{
    public static readonly TimeSpan EditWindow = TimeSpan.FromHours(48);

    private readonly IAuthenticatedUserAccessor _currentUser;
    private readonly IValidator<ReviewInsertRequest> _insertValidator;
    private readonly IValidator<ReviewUpdateRequest> _updateValidator;
    private readonly ReservationOptions _options;

    public ReviewService(
        ParkNowDbContext dbContext,
        IMapper mapper,
        IAuthenticatedUserAccessor currentUser,
        IValidator<ReviewInsertRequest> insertValidator,
        IValidator<ReviewUpdateRequest> updateValidator,
        IOptions<ReservationOptions> options)
        : base(dbContext, mapper)
    {
        _currentUser = currentUser;
        _insertValidator = insertValidator;
        _updateValidator = updateValidator;
        _options = options.Value;
    }

    protected override string EntityDisplayName => "Recenzija";

    protected override IReadOnlyCollection<string> AllowedSortColumns => new[] { "CreatedAt", "Rating" };

    protected override string DefaultSort => "CreatedAt desc";

    protected override IQueryable<Review> IncludeRelatedEntities(IQueryable<Review> query, ReviewSearch search)
        => query.Include(r => r.User).Include(r => r.Parking);

    protected override IQueryable<Review> IncludeDetails(IQueryable<Review> query)
        => query.Include(r => r.User).Include(r => r.Parking);

    protected override IQueryable<Review> ApplyFilters(IQueryable<Review> query, ReviewSearch search)
    {
        if (search.ParkingId.HasValue) query = query.Where(r => r.ParkingId == search.ParkingId);
        if (search.UserId.HasValue) query = query.Where(r => r.UserId == search.UserId);
        if (search.Rating.HasValue) query = query.Where(r => r.Rating == search.Rating);
        if (search.Mine == true)
        {
            var userId = _currentUser.GetRequiredUserId();
            query = query.Where(r => r.UserId == userId);
        }

        if (!string.IsNullOrWhiteSpace(search.Text))
        {
            var text = search.Text.Trim();
            query = query.Where(r => (r.Comment != null && r.Comment.Contains(text))
                || (r.User.FirstName + " " + r.User.LastName).Contains(text)
                || r.Parking.Name.Contains(text));
        }

        return query;
    }

    protected override Task EnrichAsync(IReadOnlyList<ReviewResponse> items, CancellationToken cancellationToken)
    {
        var userId = _currentUser.GetUserId();
        var isAdmin = _currentUser.IsInRole(Roles.Admin);
        var now = DateTime.UtcNow;
        foreach (var item in items)
        {
            var ownAndFresh = item.UserId == userId && now - item.CreatedAt <= EditWindow;
            item.CanEdit = ownAndFresh;
            item.CanDelete = ownAndFresh || isAdmin;
        }

        return Task.CompletedTask;
    }

    public async Task<ReviewResponse> InsertAsync(ReviewInsertRequest request, CancellationToken cancellationToken = default)
    {
        await _insertValidator.ValidateAndThrowAsync(request, cancellationToken);
        var userId = _currentUser.GetRequiredUserId();

        var reservation = await _dbContext.Reservations.AsNoTracking()
            .Where(r => r.Id == request.ReservationId && r.UserId == userId)
            .Select(r => new { r.Id, r.EndTime, r.ParkingSpot.ParkingId, StatusCode = r.Status.Code })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException("Rezervacija nije pronađena.");

        if (reservation.StatusCode != ReservationStatusCode.Completed)
        {
            throw new ClientException("Recenziju možete napisati tek kada se rezervacija završi.");
        }

        if (DateTime.UtcNow > reservation.EndTime.AddDays(_options.ReviewWindowDays))
        {
            throw new ClientException($"Recenzija se može napisati najviše {_options.ReviewWindowDays} dana nakon završetka rezervacije.");
        }

        if (await _dbContext.Reviews.AnyAsync(r => r.UserId == userId && r.ParkingId == reservation.ParkingId, cancellationToken))
        {
            throw new ClientException(AlreadyReviewedMessage);
        }

        var entity = new Review
        {
            UserId = userId,
            ParkingId = reservation.ParkingId,
            ReservationId = reservation.Id,
            Rating = request.Rating,
            Comment = Normalize(request.Comment)
        };
        _dbContext.Reviews.Add(entity);

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex)
        {
            // Two parallel submits: the unique (UserId, ParkingId) index keeps only one.
            throw new ClientException(AlreadyReviewedMessage, ex);
        }

        return await GetByIdAsync(entity.Id, cancellationToken);
    }

    public async Task<ReviewResponse> UpdateAsync(int id, ReviewUpdateRequest request, CancellationToken cancellationToken = default)
    {
        await _updateValidator.ValidateAndThrowAsync(request, cancellationToken);
        var entity = await FindOwnAsync(id, cancellationToken);
        EnsureEditable(entity, "urediti");

        entity.Rating = request.Rating;
        entity.Comment = Normalize(request.Comment);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        Review entity;
        if (_currentUser.IsInRole(Roles.Admin))
        {
            entity = await _dbContext.Reviews.FirstOrDefaultAsync(r => r.Id == id, cancellationToken)
                ?? throw new NotFoundException("Recenzija nije pronađena.");
        }
        else
        {
            entity = await FindOwnAsync(id, cancellationToken);
            EnsureEditable(entity, "obrisati");
        }

        _dbContext.Reviews.Remove(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private const string AlreadyReviewedMessage = "Ovaj parking ste već ocijenili. Jedan korisnik ostavlja jednu recenziju po parkingu.";

    private async Task<Review> FindOwnAsync(int id, CancellationToken cancellationToken)
    {
        var userId = _currentUser.GetRequiredUserId();
        return await _dbContext.Reviews.FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId, cancellationToken)
            ?? throw new NotFoundException("Recenzija nije pronađena.");
    }

    private static void EnsureEditable(Review entity, string verb)
    {
        if (DateTime.UtcNow - entity.CreatedAt > EditWindow)
        {
            throw new ClientException($"Recenziju možete {verb} samo u prvih {EditWindow.TotalHours:0} sati nakon pisanja.");
        }
    }

    private static string? Normalize(string? comment) => string.IsNullOrWhiteSpace(comment) ? null : comment.Trim();
}
