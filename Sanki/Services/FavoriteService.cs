using Sanki.Data;
using Sanki.Models;
using Sanki.Services;
namespace Sanki.Services;
public class FavoriteService
{
    private readonly DatabaseContext _database;
    private readonly AuthService _authService;
    public FavoriteService()
    {
        _database = new DatabaseContext();
        _authService = AuthService.Instance;
    }
    public async Task<List<LocationModel>> GetFavoriteLocationsAsync()
    {
        try
        {
            var userId = _authService.CurrentUser?.Email;
            var favorites = await _database.GetFavoritesAsync(userId);
            var locations = new List<LocationModel>();
            foreach (var fav in favorites)
            {
                locations.Add(new LocationModel
                {
                    Name = fav.LocationName,
                    Address = fav.Address ?? string.Empty,
                    Latitude = fav.Latitude,
                    Longitude = fav.Longitude,
                    IsFavorite = true
                });
            }
            return locations;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка получения избранного: {ex.Message}");
            return new List<LocationModel>();
        }
    }
    public async Task<bool> AddToFavoritesAsync(LocationModel location)
    {
        try
        {
            var userId = _authService.CurrentUser?.Email;
            var favorite = new FavoriteLocation
            {
                LocationId = GetLocationId(location),
                UserId = userId,
                LocationName = location.Name,
                Address = location.Address,
                Latitude = location.Latitude,
                Longitude = location.Longitude,
                AddedAt = DateTime.UtcNow
            };
            return await _database.AddFavoriteAsync(favorite);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка добавления в избранное: {ex.Message}");
            return false;
        }
    }
    public async Task<bool> RemoveFromFavoritesAsync(LocationModel location)
    {
        try
        {
            var userId = _authService.CurrentUser?.Email;
            var locationId = GetLocationId(location);
            return await _database.RemoveFavoriteAsync(locationId, userId);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка удаления из избранного: {ex.Message}");
            return false;
        }
    }
    public async Task<bool> IsFavoriteAsync(LocationModel location)
    {
        try
        {
            var userId = _authService.CurrentUser?.Email;
            var locationId = GetLocationId(location);
            return await _database.IsFavoriteAsync(locationId, userId);
        }
        catch
        {
            return false;
        }
    }
    public async Task LoadFavoritesStatusAsync(List<LocationModel> locations)
    {
        try
        {
            var userId = _authService.CurrentUser?.Email;
            foreach (var location in locations)
            {
                var locationId = GetLocationId(location);
                location.IsFavorite = await _database.IsFavoriteAsync(locationId, userId);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка загрузки статуса избранного: {ex.Message}");
        }
    }
    private string GetLocationId(LocationModel location)
    {
        if (location.Latitude.HasValue && location.Longitude.HasValue)
        {
            return $"{location.Latitude.Value:F6}_{location.Longitude.Value:F6}";
        }
        return location.Address ?? location.Name;
    }
}