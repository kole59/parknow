using FluentValidation;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using ParkNow.Model.Enums;
using ParkNow.Model.Exceptions;
using ParkNow.Model.Requests;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;
using ParkNow.Services.Database;

namespace ParkNow.Services;

/// <summary>
/// Promo codes (admin only). UsedCount is increased by the server when a reservation with the code is paid,
/// never from a request. A code used by any reservation cannot be deleted, only deactivated.
/// </summary>
public class PromoCodeService : BaseCRUDService<PromoCode, PromoCodeResponse, PromoCodeSearch, PromoCodeUpsertRequest, PromoCodeUpsertRequest>, IPromoCodeService
{
    public PromoCodeService(ParkNowDbContext dbContext, IMapper mapper, IValidator<PromoCodeUpsertRequest> validator)
        : base(dbContext, mapper, validator, validator)
    {
    }

    protected override string EntityDisplayName => "Promo kod";

    protected override IReadOnlyCollection<string> AllowedSortColumns => new[] { "Code", "ValidFrom", "ValidTo", "UsedCount" };

    protected override string DefaultSort => "ValidTo desc";

    protected override IQueryable<PromoCode> ApplyFilters(IQueryable<PromoCode> query, PromoCodeSearch search)
    {
        if (!string.IsNullOrWhiteSpace(search.Code)) query = query.Where(p => p.Code.Contains(search.Code.Trim().ToUpper()));
        if (search.IsActive.HasValue) query = query.Where(p => p.IsActive == search.IsActive);
        if (search.ValidOn.HasValue) query = query.Where(p => p.ValidFrom <= search.ValidOn && p.ValidTo >= search.ValidOn);
        return query;
    }

    protected override async Task EnrichAsync(IReadOnlyList<PromoCodeResponse> items, CancellationToken cancellationToken)
    {
        var ids = items.Select(i => i.Id).ToList();
        var used = await _dbContext.Reservations.Where(r => r.PromoCodeId != null && ids.Contains(r.PromoCodeId.Value))
            .CountByAsync(r => r.PromoCodeId!.Value, cancellationToken);
        var discounts = await _dbContext.Reservations
            .Where(r => r.PromoCodeId != null && ids.Contains(r.PromoCodeId.Value) &&
                (r.Status.Code == ReservationStatusCode.Confirmed || r.Status.Code == ReservationStatusCode.Completed))
            .GroupBy(r => r.PromoCodeId!.Value)
            .Select(g => new { Id = g.Key, Sum = g.Sum(r => r.PromoDiscount) })
            .ToDictionaryAsync(x => x.Id, x => x.Sum, cancellationToken);

        var now = DateTime.UtcNow;
        foreach (var item in items)
        {
            item.IsValidNow = item.IsActive && item.ValidFrom <= now && item.ValidTo >= now && (item.MaxUses == null || item.UsedCount < item.MaxUses);
            item.TotalDiscount = discounts.GetValueOrDefault(item.Id);
        }

        DeleteGuard.Apply(items, p =>
        {
            var count = used.Count(p.Id);
            return count > 0
                ? $"Promo kod se ne može obrisati jer je vezan za {DeleteGuard.Plural(count, "rezervaciju", "rezervacije", "rezervacija")}. Možete ga deaktivirati."
                : null;
        });
    }

    protected override Task BeforeInsertAsync(PromoCodeUpsertRequest request, PromoCode entity, CancellationToken cancellationToken)
    {
        entity.UsedCount = 0;
        return EnsureUniqueAsync(entity, cancellationToken);
    }

    protected override async Task BeforeUpdateAsync(PromoCodeUpsertRequest request, PromoCode entity, CancellationToken cancellationToken)
    {
        await EnsureUniqueAsync(entity, cancellationToken);
        if (entity.MaxUses.HasValue && entity.MaxUses < entity.UsedCount)
        {
            throw new ClientException($"Kod je već iskorišten {entity.UsedCount} puta, pa najveći broj korištenja ne može biti manji.");
        }
    }

    protected override async Task BeforeDeleteAsync(PromoCode entity, CancellationToken cancellationToken)
    {
        var response = new PromoCodeResponse { Id = entity.Id };
        await EnrichAsync(new[] { response }, cancellationToken);
        if (!response.CanDelete)
        {
            throw new ClientException(response.DeleteBlockedReason!);
        }
    }

    private async Task EnsureUniqueAsync(PromoCode entity, CancellationToken cancellationToken)
    {
        if (await _dbContext.PromoCodes.AnyAsync(p => p.Code == entity.Code && p.Id != entity.Id, cancellationToken))
        {
            throw new ClientException($"Promo kod '{entity.Code}' već postoji.");
        }
    }
}
