namespace ParkNow.Model.Responses;

/// <summary>
/// Response that tells the client whether the record can be deleted and, if not, why.
/// The desktop app disables the delete button and shows the reason.
/// </summary>
public interface IDeletableResponse
{
    int Id { get; }

    bool CanDelete { get; set; }

    string? DeleteBlockedReason { get; set; }
}
