using ParkNow.Model.Requests;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;

namespace ParkNow.Services;

public interface IReservationService : IBaseReadService<ReservationResponse, ReservationSearch>
{
    Task<ReservationQuoteResponse> QuoteAsync(ReservationQuoteRequest request, CancellationToken cancellationToken = default);

    Task<ReservationResponse> InsertAsync(ReservationInsertRequest request, CancellationToken cancellationToken = default);

    Task<ReservationResponse> CancelAsync(int id, ReservationCancelRequest request, CancellationToken cancellationToken = default);

    /// <summary>Server only (payment webhook or server-side verification); never exposed as an endpoint.</summary>
    Task ConfirmPaymentAsync(int reservationId, CancellationToken cancellationToken = default);

    /// <summary>Cancels Pending reservations whose payment deadline has passed. Returns how many.</summary>
    Task<int> ExpireOverdueAsync(CancellationToken cancellationToken = default);

    /// <summary>Completes Confirmed reservations whose end time has passed. Returns how many.</summary>
    Task<int> CompleteFinishedAsync(CancellationToken cancellationToken = default);

    /// <summary>Notifies owners of reservations that end within EndingSoonMinutes (once per reservation).</summary>
    Task<int> NotifyEndingSoonAsync(CancellationToken cancellationToken = default);
}
