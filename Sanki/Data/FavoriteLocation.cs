using SQLite;
namespace Sanki.Data;
[Table("FavoriteLocations")]
public class FavoriteLocation
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    [Indexed]
    public string LocationId { get; set; } = string.Empty;
    public string? UserId { get; set; }
    public string LocationName { get; set; } = string.Empty;
    public string? Address { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;
}