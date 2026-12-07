using FluentValidation;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using ParkNow.Common.Services.Crypto;
using ParkNow.Model.Constants;
using ParkNow.Model.Enums;
using ParkNow.Model.Exceptions;
using ParkNow.Model.Requests;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;
using ParkNow.Services.Access;
using ParkNow.Services.Database;
using ParkNow.Services.Images;

namespace ParkNow.Services;

public class UserService : BaseCRUDService<User, UserResponse, UserSearch, UserInsertRequest, UserUpdateRequest>, IUserService
{
    private const string WrongCredentials = "Pogrešno korisničko ime ili lozinka.";

    private readonly ICryptoService _crypto;
    private readonly IAuthenticatedUserAccessor _currentUser;
    private readonly IRefreshTokenService _refreshTokens;
    private readonly IValidator<UserRegisterRequest> _registerValidator;
    private readonly IValidator<MyProfileUpdateRequest> _profileValidator;
    private readonly IValidator<UserPasswordChangeRequest> _passwordValidator;

    public UserService(
        ParkNowDbContext dbContext,
        IMapper mapper,
        IValidator<UserInsertRequest> insertValidator,
        IValidator<UserUpdateRequest> updateValidator,
        IValidator<UserRegisterRequest> registerValidator,
        IValidator<MyProfileUpdateRequest> profileValidator,
        IValidator<UserPasswordChangeRequest> passwordValidator,
        ICryptoService crypto,
        IAuthenticatedUserAccessor currentUser,
        IRefreshTokenService refreshTokens)
        : base(dbContext, mapper, insertValidator, updateValidator)
    {
        _crypto = crypto;
        _currentUser = currentUser;
        _refreshTokens = refreshTokens;
        _registerValidator = registerValidator;
        _profileValidator = profileValidator;
        _passwordValidator = passwordValidator;
    }

    protected override string EntityDisplayName => "Korisnik";

    protected override IReadOnlyCollection<string> AllowedSortColumns =>
        new[] { "Id", "FirstName", "LastName", "Username", "Email", "CreatedAt", "LastLoginAt" };

    protected override string DefaultSort => "LastName asc";

    protected override IQueryable<User> IncludeRelatedEntities(IQueryable<User> query, UserSearch search) =>
        query.Include(u => u.City).Include(u => u.UserRoles).ThenInclude(ur => ur.Role);

    protected override IQueryable<User> IncludeDetails(IQueryable<User> query) =>
        query.Include(u => u.City).Include(u => u.UserRoles).ThenInclude(ur => ur.Role);

    protected override IQueryable<User> ApplyFilters(IQueryable<User> query, UserSearch search)
    {
        if (!string.IsNullOrWhiteSpace(search.FTS))
        {
            var term = search.FTS.Trim();
            query = query.Where(u =>
                u.FirstName.Contains(term) ||
                u.LastName.Contains(term) ||
                u.Username.Contains(term) ||
                u.Email.Contains(term) ||
                (u.FirstName + " " + u.LastName).Contains(term));
        }

        if (search.RoleId.HasValue)
        {
            query = query.Where(u => u.UserRoles.Any(ur => ur.RoleId == search.RoleId));
        }

        if (search.CityId.HasValue)
        {
            query = query.Where(u => u.CityId == search.CityId);
        }

        if (search.IsActive.HasValue)
        {
            query = query.Where(u => u.IsActive == search.IsActive);
        }

        if (search.IsBlocked.HasValue)
        {
            query = query.Where(u => u.IsBlocked == search.IsBlocked);
        }

        return query;
    }

    protected override async Task EnrichAsync(IReadOnlyList<UserResponse> items, CancellationToken cancellationToken)
    {
        if (items.Count == 0)
        {
            return;
        }

        var ids = items.Select(i => i.Id).ToList();
        var withReservations = await _dbContext.Reservations
            .Where(r => ids.Contains(r.UserId))
            .Select(r => r.UserId)
            .Distinct()
            .ToListAsync(cancellationToken);
        var withPayments = await _dbContext.Payments
            .Where(p => ids.Contains(p.UserId))
            .Select(p => p.UserId)
            .Distinct()
            .ToListAsync(cancellationToken);
        var withAnnouncements = await _dbContext.Announcements
            .Where(a => ids.Contains(a.CreatedByUserId))
            .Select(a => a.CreatedByUserId)
            .Distinct()
            .ToListAsync(cancellationToken);
        var withAudit = await _dbContext.ReservationAuditLogs
            .Where(a => a.ChangedByUserId != null && ids.Contains(a.ChangedByUserId.Value))
            .Select(a => a.ChangedByUserId!.Value)
            .Distinct()
            .ToListAsync(cancellationToken);
        var currentUserId = _currentUser.GetUserId();

        foreach (var item in items)
        {
            item.DeleteBlockedReason =
                item.Id == currentUserId ? "Ne možete obrisati vlastiti nalog."
                : withReservations.Contains(item.Id) || withPayments.Contains(item.Id)
                    ? "Korisnik ima rezervacije ili plaćanja. Umjesto brisanja ga blokirajte ili deaktivirajte."
                : withAnnouncements.Contains(item.Id) ? "Korisnik je autor obavijesti."
                : withAudit.Contains(item.Id) ? "Korisnik se pojavljuje u historiji promjena rezervacija."
                : null;
            item.CanDelete = item.DeleteBlockedReason == null;
        }
    }

    // ------------------------------------------------------------------ admin CRUD

    protected override async Task BeforeInsertAsync(UserInsertRequest request, User entity, CancellationToken cancellationToken)
    {
        Normalize(entity);
        await EnsureUniqueAsync(entity.Email, entity.Username, null, cancellationToken);
        await EnsureCityAsync(entity.CityId, cancellationToken);
        SetPassword(entity, request.Password);
        await SetRolesAsync(entity, request.RoleIds, cancellationToken);
    }

    protected override async Task BeforeUpdateAsync(UserUpdateRequest request, User entity, CancellationToken cancellationToken)
    {
        Normalize(entity);
        await EnsureUniqueAsync(entity.Email, null, entity.Id, cancellationToken);
        await EnsureCityAsync(entity.CityId, cancellationToken);

        var isSelf = entity.Id == _currentUser.GetUserId();
        if (isSelf && (!entity.IsActive || entity.IsBlocked))
        {
            throw new ClientException("Ne možete blokirati ili deaktivirati vlastiti nalog.");
        }

        await _dbContext.Entry(entity).Collection(u => u.UserRoles).LoadAsync(cancellationToken);
        var adminRoleId = await GetRoleIdAsync(Roles.Admin, cancellationToken);
        var wasAdmin = entity.UserRoles.Any(ur => ur.RoleId == adminRoleId);
        var staysAdmin = request.RoleIds.Contains(adminRoleId) && entity.IsActive && !entity.IsBlocked;

        if (isSelf && wasAdmin && !request.RoleIds.Contains(adminRoleId))
        {
            throw new ClientException("Ne možete sebi ukloniti ulogu administratora.");
        }

        if (wasAdmin && !staysAdmin && !await OtherActiveAdminExistsAsync(entity.Id, adminRoleId, cancellationToken))
        {
            throw new ClientException("Sistem mora imati barem jednog aktivnog administratora.");
        }

        await SetRolesAsync(entity, request.RoleIds, cancellationToken);

        if (request.ChangePassword)
        {
            SetPassword(entity, request.Password!);
        }

        if (!entity.IsActive || entity.IsBlocked || request.ChangePassword)
        {
            await _refreshTokens.RevokeAllAsync(entity.Id, cancellationToken);
        }
    }

    protected override async Task BeforeDeleteAsync(User entity, CancellationToken cancellationToken)
    {
        var response = new UserResponse { Id = entity.Id };
        await EnrichAsync(new[] { response }, cancellationToken);
        if (!response.CanDelete)
        {
            throw new ClientException(response.DeleteBlockedReason!);
        }

        var adminRoleId = await GetRoleIdAsync(Roles.Admin, cancellationToken);
        var isAdmin = await _dbContext.UserRoles.AnyAsync(ur => ur.UserId == entity.Id && ur.RoleId == adminRoleId, cancellationToken);
        if (isAdmin && !await OtherActiveAdminExistsAsync(entity.Id, adminRoleId, cancellationToken))
        {
            throw new ClientException("Sistem mora imati barem jednog aktivnog administratora.");
        }

        // Vehicles, reviews and subscriptions restrict the delete; remove dependants a user without reservations can have.
        await _dbContext.Vehicles.Where(v => v.UserId == entity.Id).ExecuteDeleteAsync(cancellationToken);
    }

    // ------------------------------------------------------------------ registration and login

    public async Task<UserResponse> RegisterAsync(UserRegisterRequest request, CancellationToken cancellationToken = default)
    {
        await _registerValidator.ValidateAndThrowAsync(request, cancellationToken);

        var entity = _mapper.Map<User>(request);
        Normalize(entity);
        await EnsureUniqueAsync(entity.Email, entity.Username, null, cancellationToken);
        await EnsureCityAsync(entity.CityId, cancellationToken);
        entity.IsActive = true;
        entity.IsBlocked = false;
        SetPassword(entity, request.Password);

        var userRoleId = await GetRoleIdAsync(Roles.User, cancellationToken);
        entity.UserRoles.Add(new UserRole { RoleId = userRoleId, DateAssigned = DateTime.UtcNow });

        _dbContext.Users.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(entity.Id, cancellationToken);
    }

    public async Task<UserResponse> AuthenticateAsync(string username, string password, CancellationToken cancellationToken = default)
    {
        var name = username.Trim();
        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Username == name, cancellationToken);

        if (user == null || !_crypto.Verify(password, user.PasswordHash, user.PasswordSalt))
        {
            throw new UnauthorizedException(WrongCredentials);
        }

        EnsureCanSignIn(user);

        user.LastLoginAt = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(user.Id, cancellationToken);
    }

    public async Task<UserResponse> GetForTokenAsync(int userId, CancellationToken cancellationToken = default)
    {
        var user = await _dbContext.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId, cancellationToken)
            ?? throw new UnauthorizedException("Sesija nije važeća. Prijavite se ponovo.");

        EnsureCanSignIn(user);
        return await GetByIdAsync(userId, cancellationToken);
    }

    // ------------------------------------------------------------------ my profile

    public Task<UserResponse> GetMeAsync(CancellationToken cancellationToken = default)
    {
        return GetByIdAsync(_currentUser.GetRequiredUserId(), cancellationToken);
    }

    public async Task<UserStatsResponse> GetMyStatsAsync(CancellationToken cancellationToken = default)
    {
        var userId = _currentUser.GetRequiredUserId();
        var reservations = _dbContext.Reservations.AsNoTracking().Where(r => r.UserId == userId);

        var paid = await _dbContext.Payments.AsNoTracking()
            .Where(p => p.UserId == userId && p.ReservationId != null && p.AmountReceived != null)
            .SumAsync(p => (decimal?)p.AmountReceived, cancellationToken) ?? 0;
        var refunded = await _dbContext.Refunds.AsNoTracking()
            .Where(r => r.Reservation.UserId == userId && r.Status == RefundStatus.Succeeded)
            .SumAsync(r => (decimal?)r.Amount, cancellationToken) ?? 0;

        var favorite = await reservations
            .Where(r => r.Status.Code != ReservationStatusCode.Cancelled)
            .GroupBy(r => new { r.ParkingSpot.ParkingId, r.ParkingSpot.Parking.Name })
            .OrderByDescending(g => g.Count())
            .ThenBy(g => g.Key.Name)
            .Select(g => g.Key)
            .FirstOrDefaultAsync(cancellationToken);

        return new UserStatsResponse
        {
            ReservationCount = await reservations.CountAsync(cancellationToken),
            CompletedCount = await reservations.CountAsync(r => r.Status.Code == ReservationStatusCode.Completed, cancellationToken),
            TotalSpent = Math.Max(0, paid - refunded),
            FavoriteParkingId = favorite?.ParkingId,
            FavoriteParkingName = favorite?.Name,
        };
    }

    public async Task<UserResponse> UpdateMeAsync(MyProfileUpdateRequest request, CancellationToken cancellationToken = default)
    {
        await _profileValidator.ValidateAndThrowAsync(request, cancellationToken);

        var entity = await FindTrackedAsync(_currentUser.GetRequiredUserId(), cancellationToken);
        _mapper.Map(request, entity);
        Normalize(entity);
        await EnsureUniqueAsync(entity.Email, null, entity.Id, cancellationToken);
        await EnsureCityAsync(entity.CityId, cancellationToken);

        await _dbContext.SaveChangesAsync(cancellationToken);
        return await GetByIdAsync(entity.Id, cancellationToken);
    }

    public async Task ChangeMyPasswordAsync(UserPasswordChangeRequest request, CancellationToken cancellationToken = default)
    {
        await _passwordValidator.ValidateAndThrowAsync(request, cancellationToken);

        var entity = await FindTrackedAsync(_currentUser.GetRequiredUserId(), cancellationToken);
        if (!_crypto.Verify(request.OldPassword, entity.PasswordHash, entity.PasswordSalt))
        {
            throw new ClientException("Trenutna lozinka nije ispravna.");
        }

        SetPassword(entity, request.NewPassword);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<UserResponse> SetMyProfileImageAsync(byte[] content, CancellationToken cancellationToken = default)
    {
        var mimeType = ImageContent.Validate(content);

        var entity = await FindTrackedAsync(_currentUser.GetRequiredUserId(), cancellationToken);
        entity.ProfileImage = content;
        entity.ProfileImageMimeType = mimeType;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(entity.Id, cancellationToken);
    }

    public async Task<UserResponse> RemoveMyProfileImageAsync(CancellationToken cancellationToken = default)
    {
        var entity = await FindTrackedAsync(_currentUser.GetRequiredUserId(), cancellationToken);
        entity.ProfileImage = null;
        entity.ProfileImageMimeType = null;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(entity.Id, cancellationToken);
    }

    public async Task<(byte[] Content, string MimeType)?> GetProfileImageAsync(int userId, CancellationToken cancellationToken = default)
    {
        var image = await _dbContext.Users
            .AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => new { u.ProfileImage, u.ProfileImageMimeType })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException("Korisnik nije pronađen.");

        if (image.ProfileImage == null || image.ProfileImage.Length == 0)
        {
            return null;
        }

        return (image.ProfileImage, image.ProfileImageMimeType ?? "image/jpeg");
    }

    public async Task DeactivateMeAsync(string password, CancellationToken cancellationToken = default)
    {
        var entity = await FindTrackedAsync(_currentUser.GetRequiredUserId(), cancellationToken);
        if (string.IsNullOrEmpty(password) || !_crypto.Verify(password, entity.PasswordHash, entity.PasswordSalt))
        {
            throw new ClientException("Lozinka nije ispravna.");
        }

        var adminRoleId = await GetRoleIdAsync(Roles.Admin, cancellationToken);
        var isAdmin = await _dbContext.UserRoles.AnyAsync(ur => ur.UserId == entity.Id && ur.RoleId == adminRoleId, cancellationToken);
        if (isAdmin && !await OtherActiveAdminExistsAsync(entity.Id, adminRoleId, cancellationToken))
        {
            throw new ClientException("Sistem mora imati barem jednog aktivnog administratora.");
        }

        entity.IsActive = false;
        await _dbContext.SaveChangesAsync(cancellationToken);
        await _refreshTokens.RevokeAllAsync(entity.Id, cancellationToken);
    }

    // ------------------------------------------------------------------ helpers

    private static void EnsureCanSignIn(User user)
    {
        if (user.IsBlocked)
        {
            throw new ForbiddenException("Vaš nalog je blokiran. Obratite se administratoru.");
        }

        if (!user.IsActive)
        {
            throw new ForbiddenException("Vaš nalog je deaktiviran.");
        }
    }

    private static void Normalize(User entity)
    {
        entity.FirstName = entity.FirstName.Trim();
        entity.LastName = entity.LastName.Trim();
        entity.Email = entity.Email.Trim().ToLowerInvariant();
        entity.Username = entity.Username.Trim();
    }

    private void SetPassword(User entity, string password)
    {
        entity.PasswordSalt = _crypto.GenerateSalt();
        entity.PasswordHash = _crypto.GenerateHash(password, entity.PasswordSalt);
    }

    private async Task EnsureUniqueAsync(string email, string? username, int? excludeId, CancellationToken cancellationToken)
    {
        if (await _dbContext.Users.AnyAsync(u => u.Email == email && u.Id != excludeId, cancellationToken))
        {
            throw new ClientException("Korisnik sa ovom e-mail adresom već postoji.");
        }

        if (username != null && await _dbContext.Users.AnyAsync(u => u.Username == username && u.Id != excludeId, cancellationToken))
        {
            throw new ClientException("Korisničko ime je zauzeto.");
        }
    }

    private async Task EnsureCityAsync(int? cityId, CancellationToken cancellationToken)
    {
        if (cityId.HasValue && !await _dbContext.Cities.AnyAsync(c => c.Id == cityId && c.IsActive, cancellationToken))
        {
            throw new ClientException("Odabrani grad ne postoji.");
        }
    }

    private async Task SetRolesAsync(User entity, List<int> roleIds, CancellationToken cancellationToken)
    {
        var wanted = roleIds.Distinct().ToList();
        var existing = await _dbContext.Roles.Where(r => wanted.Contains(r.Id)).Select(r => r.Id).ToListAsync(cancellationToken);
        if (existing.Count != wanted.Count)
        {
            throw new ClientException("Odabrana uloga ne postoji.");
        }

        foreach (var userRole in entity.UserRoles.Where(ur => !wanted.Contains(ur.RoleId)).ToList())
        {
            entity.UserRoles.Remove(userRole);
            _dbContext.UserRoles.Remove(userRole);
        }

        foreach (var roleId in wanted.Where(id => entity.UserRoles.All(ur => ur.RoleId != id)))
        {
            entity.UserRoles.Add(new UserRole { RoleId = roleId, DateAssigned = DateTime.UtcNow });
        }
    }

    private async Task<int> GetRoleIdAsync(string name, CancellationToken cancellationToken)
    {
        return await _dbContext.Roles.Where(r => r.Name == name).Select(r => r.Id).FirstOrDefaultAsync(cancellationToken) is var id and > 0
            ? id
            : throw new InvalidOperationException($"Role '{name}' is missing from the database.");
    }

    private Task<bool> OtherActiveAdminExistsAsync(int userId, int adminRoleId, CancellationToken cancellationToken)
    {
        return _dbContext.UserRoles.AnyAsync(ur =>
            ur.RoleId == adminRoleId &&
            ur.UserId != userId &&
            ur.User.IsActive &&
            !ur.User.IsBlocked, cancellationToken);
    }
}
