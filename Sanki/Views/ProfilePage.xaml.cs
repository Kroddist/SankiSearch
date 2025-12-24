using Microsoft.Maui.Controls;
using Sanki.ViewModels;
namespace Sanki.Views;
public partial class ProfilePage : ContentPage
{
    private ProfileViewModel Vm => (ProfileViewModel)BindingContext;
    public ProfilePage()
    {
        InitializeComponent();
        BindingContext = new ProfileViewModel();
        var viewModel = (ProfileViewModel)BindingContext;
        viewModel.EditProfileRequested += OnEditProfile;
        viewModel.ReviewHistoryRequested += OnReviewHistory;
        viewModel.PrivacyRequested += OnPrivacy;
    }
    private async void OnBack(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
    private void OnThemeToggle(object sender, EventArgs e)
    {
        if (sender is Button button)
        {
            bool isDark = button == DarkThemeButton;
            Vm.IsDarkTheme = isDark;
            Application.Current!.UserAppTheme = isDark ? AppTheme.Dark : AppTheme.Light;
            if (isDark)
            {
                LightThemeButton.BackgroundColor = Colors.Transparent;
                LightThemeButton.TextColor = Color.FromArgb("#4b5563");
                DarkThemeButton.BackgroundColor = Colors.White;
                DarkThemeButton.TextColor = Color.FromArgb("#0f172a");
            }
            else
            {
                LightThemeButton.BackgroundColor = Colors.White;
                LightThemeButton.TextColor = Color.FromArgb("#0f172a");
                DarkThemeButton.BackgroundColor = Colors.Transparent;
                DarkThemeButton.TextColor = Color.FromArgb("#4b5563");
            }
        }
    }
    private async void OnEditProfile(object? sender, EventArgs e)
    {
        var editPage = new EditProfilePage();
        await Navigation.PushAsync(editPage);
        editPage.Disappearing += (s, args) =>
        {
            Vm.RefreshUserData();
        };
    }
    private async void OnReviewHistory(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new ReviewHistoryPage());
    }
    private async void OnPrivacy(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new PrivacyPage());
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        Vm?.LoadStatistics();
        Vm?.RefreshUserData();
        if (Vm != null)
        {
            if (Vm.IsDarkTheme)
            {
                LightThemeButton.BackgroundColor = Colors.Transparent;
                LightThemeButton.TextColor = Color.FromArgb("#4b5563");
                DarkThemeButton.BackgroundColor = Colors.White;
                DarkThemeButton.TextColor = Color.FromArgb("#0f172a");
            }
            else
            {
                LightThemeButton.BackgroundColor = Colors.White;
                LightThemeButton.TextColor = Color.FromArgb("#0f172a");
                DarkThemeButton.BackgroundColor = Colors.Transparent;
                DarkThemeButton.TextColor = Color.FromArgb("#4b5563");
            }
        }
    }
}