namespace ParkNow.Model.Requests;

public class UserPasswordChangeRequest
{
    public string OldPassword { get; set; } = string.Empty;

    public string NewPassword { get; set; } = string.Empty;

    public string PasswordConfirmation { get; set; } = string.Empty;
}
