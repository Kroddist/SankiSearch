using Sanki.Data;
using Sanki.Models;
using Sanki.Services;
namespace Sanki.Services;
public class ReviewService
{
    private readonly DatabaseContext _database;
    private readonly AuthService _authService;
    public ReviewService()
    {
        _database = new DatabaseContext();
        _authService = AuthService.Instance;
    }
    public async Task<List<ReviewModel>> GetReviewsAsync(string locationId)
    {
        try
        {
            var reviews = await _database.GetReviewsAsync(locationId);
            return reviews.Select(r => new ReviewModel
            {
                Id = r.Id,
                Author = r.UserName,
                RatingText = r.Rating.ToString("F1"),
                Text = r.Text,
                TimeAgo = GetTimeAgo(r.CreatedAt),
                Avatar = r.UserAvatar
            }).ToList();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка получения отзывов: {ex.Message}");
            return new List<ReviewModel>();
        }
    }
    public async Task<bool> AddReviewAsync(string locationId, double rating, string text)
    {
        try
        {
            if (!_authService.IsAuthenticated || _authService.CurrentUser == null)
            {
                return false;
            }
            var review = new ReviewEntity
            {
                LocationId = locationId,
                UserId = _authService.CurrentUser.Email ?? string.Empty,
                UserName = _authService.CurrentUser.Name ?? "Пользователь",
                UserAvatar = _authService.CurrentUser.AvatarUrl,
                Rating = rating,
                Text = text,
                CreatedAt = DateTime.UtcNow
            };
            return await _database.AddReviewAsync(review);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка добавления отзыва: {ex.Message}");
            return false;
        }
    }
    public async Task<bool> UpdateReviewAsync(int reviewId, double rating, string text)
    {
        try
        {
            if (!_authService.IsAuthenticated)
            {
                return false;
            }
            var userEmail = _authService.CurrentUser?.Email ?? string.Empty;
            var reviews = await _database.GetUserReviewsAsync(userEmail);
            var review = reviews.FirstOrDefault(r => r.Id == reviewId);
            if (review == null)
            {
                return false;
            }
            review.Rating = rating;
            review.Text = text;
            review.UpdatedAt = DateTime.UtcNow;
            return await _database.UpdateReviewAsync(review);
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
            if (!_authService.IsAuthenticated)
            {
                return false;
            }
            var userEmail = _authService.CurrentUser?.Email ?? string.Empty;
            var reviews = await _database.GetUserReviewsAsync(userEmail);
            var review = reviews.FirstOrDefault(r => r.Id == reviewId);
            if (review == null)
            {
                return false;
            }
            return await _database.DeleteReviewAsync(reviewId);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка удаления отзыва: {ex.Message}");
            return false;
        }
    }
    public async Task<List<ReviewModel>> GetUserReviewsAsync()
    {
        try
        {
            if (!_authService.IsAuthenticated)
            {
                return new List<ReviewModel>();
            }
            var reviews = await _database.GetUserReviewsAsync(_authService.CurrentUser?.Email ?? string.Empty);
            return reviews.Select(r => new ReviewModel
            {
                Id = r.Id,
                Author = r.UserName,
                RatingText = r.Rating.ToString("F1"),
                Text = r.Text,
                TimeAgo = GetTimeAgo(r.CreatedAt),
                Avatar = r.UserAvatar
            }).ToList();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка получения отзывов пользователя: {ex.Message}");
            return new List<ReviewModel>();
        }
    }
    private string GetTimeAgo(DateTime dateTime)
    {
        var timeSpan = DateTime.UtcNow - dateTime;
        if (timeSpan.TotalDays >= 30)
        {
            var months = (int)(timeSpan.TotalDays / 30);
            return $"{months} {GetMonthWord(months)} назад";
        }
        else if (timeSpan.TotalDays >= 1)
        {
            var days = (int)timeSpan.TotalDays;
            return $"{days} {GetDayWord(days)} назад";
        }
        else if (timeSpan.TotalHours >= 1)
        {
            var hours = (int)timeSpan.TotalHours;
            return $"{hours} {GetHourWord(hours)} назад";
        }
        else if (timeSpan.TotalMinutes >= 1)
        {
            var minutes = (int)timeSpan.TotalMinutes;
            return $"{minutes} {GetMinuteWord(minutes)} назад";
        }
        else
        {
            return "только что";
        }
    }
    private string GetMonthWord(int count)
    {
        if (count % 10 == 1 && count % 100 != 11) return "месяц";
        if (count % 10 >= 2 && count % 10 <= 4 && (count % 100 < 10 || count % 100 >= 20)) return "месяца";
        return "месяцев";
    }
    private string GetDayWord(int count)
    {
        if (count % 10 == 1 && count % 100 != 11) return "день";
        if (count % 10 >= 2 && count % 10 <= 4 && (count % 100 < 10 || count % 100 >= 20)) return "дня";
        return "дней";
    }
    private string GetHourWord(int count)
    {
        if (count % 10 == 1 && count % 100 != 11) return "час";
        if (count % 10 >= 2 && count % 10 <= 4 && (count % 100 < 10 || count % 100 >= 20)) return "часа";
        return "часов";
    }
    private string GetMinuteWord(int count)
    {
        if (count % 10 == 1 && count % 100 != 11) return "минуту";
        if (count % 10 >= 2 && count % 10 <= 4 && (count % 100 < 10 || count % 100 >= 20)) return "минуты";
        return "минут";
    }
}