using SQLite;
using System.IO;
using Microsoft.Maui.Storage;
namespace Sanki.Data;
public class DatabaseContext
{
    private readonly SQLiteAsyncConnection _database;
    public DatabaseContext()
    {
        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "sanki.db3");
        _database = new SQLiteAsyncConnection(dbPath);
        Task.Run(async () => await InitializeAsync());
    }
    private async Task InitializeAsync()
    {
        try
        {
            await _database.CreateTableAsync<FavoriteLocation>();
            await _database.CreateTableAsync<GeocodingCache>();
            await _database.CreateTableAsync<ReviewEntity>();
            await _database.CreateTableAsync<FilterState>();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка инициализации БД: {ex.Message}");
        }
    }
    public async Task<List<FavoriteLocation>> GetFavoritesAsync(string? userId = null)
    {
        try
        {
            if (string.IsNullOrEmpty(userId))
            {
                return await _database.Table<FavoriteLocation>().ToListAsync();
            }
            return await _database.Table<FavoriteLocation>()
                .Where(f => f.UserId == userId)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка получения избранного: {ex.Message}");
            return new List<FavoriteLocation>();
        }
    }
    public async Task<bool> AddFavoriteAsync(FavoriteLocation favorite)
    {
        try
        {
            var existing = await _database.Table<FavoriteLocation>()
                .FirstOrDefaultAsync(f => f.LocationId == favorite.LocationId && f.UserId == favorite.UserId);
            if (existing != null)
                return false;
            await _database.InsertAsync(favorite);
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка добавления в избранное: {ex.Message}");
            return false;
        }
    }
    public async Task<bool> RemoveFavoriteAsync(string locationId, string? userId = null)
    {
        try
        {
            int deletedCount;
            if (string.IsNullOrEmpty(userId))
            {
                deletedCount = await _database.Table<FavoriteLocation>()
                    .DeleteAsync(f => f.LocationId == locationId);
            }
            else
            {
                deletedCount = await _database.Table<FavoriteLocation>()
                    .DeleteAsync(f => f.LocationId == locationId && f.UserId == userId);
            }
            return deletedCount > 0;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка удаления из избранного: {ex.Message}");
            return false;
        }
    }
    public async Task<bool> IsFavoriteAsync(string locationId, string? userId = null)
    {
        try
        {
            if (string.IsNullOrEmpty(userId))
            {
                var favorite = await _database.Table<FavoriteLocation>()
                    .FirstOrDefaultAsync(f => f.LocationId == locationId);
                return favorite != null;
            }
            var fav = await _database.Table<FavoriteLocation>()
                .FirstOrDefaultAsync(f => f.LocationId == locationId && f.UserId == userId);
            return fav != null;
        }
        catch
        {
            return false;
        }
    }
    public async Task<(double? Latitude, double? Longitude)?> GetGeocodingCacheAsync(string address)
    {
        try
        {
            var cache = await _database.Table<GeocodingCache>()
                .FirstOrDefaultAsync(c => c.Address == address);
            if (cache != null && cache.CachedAt.AddDays(Services.AppConfig.GeocodingCacheDays) > DateTime.UtcNow)
            {
                return (cache.Latitude, cache.Longitude);
            }
            if (cache != null)
            {
                await _database.DeleteAsync(cache);
            }
            return null;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка получения кэша геокодирования: {ex.Message}");
            return null;
        }
    }
    public async Task SaveGeocodingCacheAsync(string address, double latitude, double longitude)
    {
        try
        {
            var existing = await _database.Table<GeocodingCache>()
                .FirstOrDefaultAsync(c => c.Address == address);
            if (existing != null)
            {
                existing.Latitude = latitude;
                existing.Longitude = longitude;
                existing.CachedAt = DateTime.UtcNow;
                await _database.UpdateAsync(existing);
            }
            else
            {
                var cache = new GeocodingCache
                {
                    Address = address,
                    Latitude = latitude,
                    Longitude = longitude,
                    CachedAt = DateTime.UtcNow
                };
                await _database.InsertAsync(cache);
            }
            await CleanupOldGeocodingCacheAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка сохранения кэша геокодирования: {ex.Message}");
        }
    }
    private async Task CleanupOldGeocodingCacheAsync()
    {
        try
        {
            var count = await _database.Table<GeocodingCache>().CountAsync();
            if (count > Services.AppConfig.MaxCacheSize)
            {
                var oldCache = await _database.Table<GeocodingCache>()
                    .OrderBy(c => c.CachedAt)
                    .Take(count - Services.AppConfig.MaxCacheSize + 100)
                    .ToListAsync();
                foreach (var item in oldCache)
                {
                    await _database.DeleteAsync(item);
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка очистки кэша: {ex.Message}");
        }
    }
    public async Task<List<ReviewEntity>> GetReviewsAsync(string locationId)
    {
        try
        {
            return await _database.Table<ReviewEntity>()
                .Where(r => r.LocationId == locationId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка получения отзывов: {ex.Message}");
            return new List<ReviewEntity>();
        }
    }
    public async Task<bool> AddReviewAsync(ReviewEntity review)
    {
        try
        {
            review.CreatedAt = DateTime.UtcNow;
            await _database.InsertAsync(review);
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка добавления отзыва: {ex.Message}");
            return false;
        }
    }
    public async Task<bool> UpdateReviewAsync(ReviewEntity review)
    {
        try
        {
            await _database.UpdateAsync(review);
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка обновления отзыва: {ex.Message}");
            return false;
        }
    }
    public async Task<bool> DeleteReviewAsync(int reviewId)
    {
        try
        {
            await _database.DeleteAsync<ReviewEntity>(reviewId);
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка удаления отзыва: {ex.Message}");
            return false;
        }
    }
    public async Task<List<ReviewEntity>> GetUserReviewsAsync(string userId)
    {
        try
        {
            return await _database.Table<ReviewEntity>()
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка получения отзывов пользователя: {ex.Message}");
            return new List<ReviewEntity>();
        }
    }
    public async Task SaveFilterStateAsync(FilterState state)
    {
        try
        {
            var existing = await _database.Table<FilterState>()
                .FirstOrDefaultAsync(f => f.UserId == state.UserId);
            if (existing != null)
            {
                existing.SelectedActivities = state.SelectedActivities;
                existing.MaxDistance = state.MaxDistance;
                existing.Amenities = state.Amenities;
                existing.UpdatedAt = DateTime.UtcNow;
                await _database.UpdateAsync(existing);
            }
            else
            {
                state.UpdatedAt = DateTime.UtcNow;
                await _database.InsertAsync(state);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка сохранения состояния фильтров: {ex.Message}");
        }
    }
    public async Task<FilterState?> GetFilterStateAsync(string? userId = null)
    {
        try
        {
            if (string.IsNullOrEmpty(userId))
            {
                return await _database.Table<FilterState>().FirstOrDefaultAsync();
            }
            return await _database.Table<FilterState>()
                .FirstOrDefaultAsync(f => f.UserId == userId);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка получения состояния фильтров: {ex.Message}");
            return null;
        }
    }
}