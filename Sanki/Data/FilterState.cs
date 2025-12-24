using SQLite;
using System.Text.Json;
namespace Sanki.Data;
[Table("FilterStates")]
public class FilterState
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    [Indexed]
    public string? UserId { get; set; }
    public string SelectedActivities { get; set; } = "[]";
    public double? MaxDistance { get; set; }
    public string Amenities { get; set; } = "{}";
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public List<string> GetSelectedActivitiesList()
    {
        try
        {
            return JsonSerializer.Deserialize<List<string>>(SelectedActivities) ?? new List<string>();
        }
        catch
        {
            return new List<string>();
        }
    }
    public void SetSelectedActivitiesList(List<string> activities)
    {
        SelectedActivities = JsonSerializer.Serialize(activities);
    }
    public Dictionary<string, bool> GetAmenitiesDict()
    {
        try
        {
            return JsonSerializer.Deserialize<Dictionary<string, bool>>(Amenities) ?? new Dictionary<string, bool>();
        }
        catch
        {
            return new Dictionary<string, bool>();
        }
    }
    public void SetAmenitiesDict(Dictionary<string, bool> amenities)
    {
        Amenities = JsonSerializer.Serialize(amenities);
    }
}