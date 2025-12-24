namespace Sanki.Models;
public class ReviewModel
{
    public int Id { get; set; }
    public string Author { get; set; } = string.Empty;
    public string RatingText { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public string TimeAgo { get; set; } = string.Empty;
    public string Avatar { get; set; } = string.Empty;
}