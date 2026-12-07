namespace ParkNow.Model.SearchObjects;

public class FavoriteSearch : BaseSearchObject
{
    /// <summary>Admin only; a regular user always sees their own favorites.</summary>
    public int? UserId { get; set; }

    public int? CityId { get; set; }
}
