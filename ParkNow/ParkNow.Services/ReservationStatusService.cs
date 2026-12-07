using FluentValidation;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using ParkNow.Model.Exceptions;
using ParkNow.Model.Requests;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;
using ParkNow.Services.Database;

namespace ParkNow.Services;

/// <summary>
/// Reservation statuses are tied to the state machine by their system code. The admin can rename them and
/// change the colour; a status can be added only for a missing code and deleted only while unused.
/// </summary>
public class ReservationStatusService
    : BaseCRUDService<ReservationStatus, ReservationStatusResponse, ReservationStatusSearch, ReservationStatusInsertRequest, ReservationStatusUpdateRequest>,
      IReservationStatusService
{
    public ReservationStatusService(
        ParkNowDbContext dbContext,
        IMapper mapper,
        IValidator<ReservationStatusInsertRequest> insertValidator,
        IValidator<ReservationStatusUpdateRequest> updateValidator)
        : base(dbContext, mapper, insertValidator, updateValidator)
    {
    }

    protected override string EntityDisplayName => "Status rezervacije";

    protected override IReadOnlyCollection<string> AllowedSortColumns => new[] { "Id", "Name", "Code" };

    protected override string DefaultSort => "Code asc";

    protected override IQueryable<ReservationStatus> ApplyFilters(IQueryable<ReservationStatus> query, ReservationStatusSearch search)
    {
        if (!string.IsNullOrWhiteSpace(search.Name))
        {
            query = query.Where(s => s.Name.Contains(search.Name.Trim()));
        }

        return query;
    }

    protected override async Task EnrichAsync(IReadOnlyList<ReservationStatusResponse> items, CancellationToken cancellationToken)
    {
        var ids = items.Select(i => i.Id).ToList();
        var used = await _dbContext.Reservations.Where(r => ids.Contains(r.StatusId))
            .GroupBy(r => r.StatusId).ToDictionaryAsync(g => g.Key, g => g.Count(), cancellationToken);
        var inAudit = await _dbContext.ReservationAuditLogs.Where(a => ids.Contains(a.ToStatusId))
            .Select(a => a.ToStatusId).Distinct().ToListAsync(cancellationToken);

        DeleteGuard.Apply(items, s =>
            used.Count(s.Id) > 0 ? $"Status se ne može obrisati jer je vezan za {DeleteGuard.Plural(used.Count(s.Id), "rezervaciju", "rezervacije", "rezervacija")}."
            : inAudit.Contains(s.Id) ? "Status se ne može obrisati jer se pojavljuje u historiji rezervacija."
            : "Status koristi sistem rezervacija. Možete mu promijeniti naziv i boju.");
    }

    protected override async Task BeforeInsertAsync(ReservationStatusInsertRequest request, ReservationStatus entity, CancellationToken cancellationToken)
    {
        if (await _dbContext.ReservationStatuses.AnyAsync(s => s.Code == entity.Code, cancellationToken))
        {
            throw new ClientException("Status sa ovim sistemskim kodom već postoji. Statusi su vezani za tok rezervacije, pa se novi ne mogu dodavati.");
        }

        entity.Name = entity.Name.Trim();
        entity.ColorHex = entity.ColorHex.ToUpperInvariant();
    }

    protected override Task BeforeUpdateAsync(ReservationStatusUpdateRequest request, ReservationStatus entity, CancellationToken cancellationToken)
    {
        entity.Name = entity.Name.Trim();
        entity.ColorHex = entity.ColorHex.ToUpperInvariant();
        return Task.CompletedTask;
    }

    protected override async Task BeforeDeleteAsync(ReservationStatus entity, CancellationToken cancellationToken)
    {
        var response = new ReservationStatusResponse { Id = entity.Id };
        await EnrichAsync(new[] { response }, cancellationToken);
        throw new ClientException(response.DeleteBlockedReason!);
    }
}
