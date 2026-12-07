namespace ParkNow.Model.Requests;

public class DeactivateAccountRequest
{
    /// <summary>Current password, required to confirm closing the account.</summary>
    public string Password { get; set; } = string.Empty;
}
