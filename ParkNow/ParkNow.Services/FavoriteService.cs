using FluentValidation;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using ParkNow.Model.Constants;
using ParkNow.Model.Exceptions;
using ParkNow.Model.Requests;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;
using ParkNow.Services.Database;

namespace ParkNow.Services;

/// <summary>
/// A user's favourite parkings. The owner always comes from the JWT; an admin may list anyone's favourites.
/// </summary>
public class FavoriteService : BaseReadService<Favorite, FavoriteResponse, FavoriteSearch>, IFavoriteService
{
    private readonly IAuthenticatedUserAccessor _currentUser;
    private readonly IValidator<FavoriteInsertRequest> _validator;

    public FavoriteService(
        ParkNowDbContext dbContext,
        IMapper mapper,
        IAuthenticatedUserAccessor currentUser,
        IValidator<FavoriteInsertRequest> validator)
        : base(dbContext, mapper)
    {
        _currentUser = currentUser;
        _validator = validator;
    }

    protected override string EntityDisplayName => "Favorit";

    protected override IReadOnlyCollection<string> AllowedSortColumns => new[] { "Id", "CreatedAt" };

    protected override string DefaultSort => "CreatedAt desc";

    protected override IQueryable<Favorite> IncludeRelatedEntities(IQueryable<Favorite> query, FavoriteSearch search)
        => query.Include(f => f.Parking).ThenInclude(p => p.City);

    protected override IQueryable<Favorite> IncludeDetails(IQueryable<Favorite> query)
        => ScopeToCurrentUser(query.Include(f => f.Parking).ThenInclude(p => p.City));

    protected override IQueryable<Favorite> ApplyFilters(IQueryable<Favorite> query, FavoriteSearch search)
    {
        if (_currentUser.IsInRole(Roles.Admin))
        {
            if (search.UserId.HasValue)
            {
                query = query.Where(f => f.UserId == search.UserId);
            }
        }
        else
        {
            query = ScopeToCurrentUser(query);
        }

        if (search.CityId.HasValue)
        {
            query = query.Where(f => f.Parking.CityId == search.CityId);
        }

        return query;
    }

    public async Task<FavoriteResponse> AddAsync(FavoriteInsertRequest request, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);
        var userId = _currentUser.GetRequiredUserId();

        if (!await _dbContext.Parkings.AnyAsync(p => p.Id == request.ParkingId && p.IsActive, cancellationToken))
        {
            throw new ClientException("Parking ne postoji ili nije aktivan.");
        }

        var existing = await _dbContext.Favorites
            .FirstOrDefaultAsync(f => f.UserId == userId && f.ParkingId == request.ParkingId, cancellationToken);
        if (existing != null)
        {
            return await GetByIdAsync(existing.Id, cancellationToken);
        }

        var favorite = new Favorite { UserId = userId, ParkingId = request.ParkingId };
        _dbContext.Favorites.Add(favorite);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(favorite.Id, cancellationToken);
    }

    public async Task RemoveAsync(int id, CancellationToken cancellationToken = default)
    {
        var deleted = await ScopeToCurrentUser(_dbContext.Favorites.Where(f => f.Id == id))
            .ExecuteDeleteAsync(cancellationToken);
        if (deleted == 0)
        {
            throw new NotFoundException("Favorit nije pronađen.");
        }
    }

    public async Task RemoveByParkingAsync(int parkingId, CancellationToken cancellationToken = default)
    {
        var userId = _currentUser.GetRequiredUserId();
        await _dbContext.Favorites
            .Where(f => f.UserId == userId && f.ParkingId == parkingId)
            .ExecuteDeleteAsync(cancellationToken);
    }

    // Even an admin removes only their own favourites; listing others' is read-only.
    private IQueryable<Favorite> ScopeToCurrentUser(IQueryable<Favorite> query)
    {
        var userId = _currentUser.GetRequiredUserId();
        return query.Where(f => f.UserId == userId);
    }
}
