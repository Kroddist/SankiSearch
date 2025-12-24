using System.Collections.Generic;
using System.Linq;
using Microsoft.Maui.Controls;
using Sanki.Models;
using Sanki.Services;
using Sanki.ViewModels;
namespace Sanki.Views;
public partial class ReviewHistoryPage : ContentPage
{
    public ReviewHistoryPage()
    {
        InitializeComponent();
        LoadUserReviews();
    }
    private void LoadUserReviews()
    {
        var user = AuthService.Instance.CurrentUser;
        if (user == null)
        {
            EmptyLabel.IsVisible = true;
            ReviewsCollection.IsVisible = false;
            return;
        }
        var mainViewModel = new MainViewModel();
        mainViewModel.InitializeData();
        var userReviews = new List<UserReviewModel>();
        foreach (var location in mainViewModel.Locations)
        {
            if (location.Reviews != null)
            {
                var locationReviews = location.Reviews
                    .Where(r => r.Author == user.Name)
                    .Select(r => new UserReviewModel
                    {
                        Author = r.Author,
                        RatingText = r.RatingText,
                        Text = r.Text,
                        TimeAgo = r.TimeAgo,
                        Avatar = r.Avatar,
                        LocationName = location.Name
                    });
                userReviews.AddRange(locationReviews);
            }
        }
        if (userReviews.Count == 0)
        {
            EmptyLabel.IsVisible = true;
            ReviewsCollection.IsVisible = false;
        }
        else
        {
            EmptyLabel.IsVisible = false;
            ReviewsCollection.IsVisible = true;
            BindingContext = userReviews;
        }
    }
    private async void OnBack(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
public class UserReviewModel
{
    public string Author { get; set; } = string.Empty;
    public string RatingText { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public string TimeAgo { get; set; } = string.Empty;
    public string Avatar { get; set; } = string.Empty;
    public string LocationName { get; set; } = string.Empty;
}