using SQLite;
namespace Sanki.Data;
[Table("GeocodingCache")]
public class GeocodingCache
{
    [PrimaryKey]
    public string Address { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public DateTime CachedAt { get; set; } = DateTime.UtcNow;
}