namespace ParkNow.Model.SearchObjects;

public class UserSearch : BaseSearchObject
{
    /// <summary>Matches first name, last name, username or e-mail.</summary>
    public string? FTS { get; set; }

    public int? RoleId { get; set; }

    public int? CityId { get; set; }

    public bool? IsActive { get; set; }

    public bool? IsBlocked { get; set; }
}
