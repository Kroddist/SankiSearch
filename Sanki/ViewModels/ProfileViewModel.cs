using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using Sanki.Models;
using Sanki.Services;
using Sanki.Views;
namespace Sanki.ViewModels;
public class ProfileViewModel : INotifyPropertyChanged
{
    private bool _notificationsEnabled;
    public bool NotificationsEnabled
    {
        get => _notificationsEnabled;
        set
        {
            if (_notificationsEnabled == value) return;
            _notificationsEnabled = value;
            PreferencesService.Instance.NotificationsEnabled = value;
            OnPropertyChanged();
        }
    }
    private bool _isDarkTheme;
    public bool IsDarkTheme
    {
        get => _isDarkTheme;
        set
        {
            if (_isDarkTheme == value) return;
            _isDarkTheme = value;
            PreferencesService.Instance.IsDarkTheme = value;
            OnPropertyChanged();
        }
    }
    public int VisitedLocationsCount { get; private set; }
    public int ReviewsCount { get; private set; }
    public int PhotosCount { get; private set; }
    public User? CurrentUser => AuthService.Instance.CurrentUser;
    public string UserName => CurrentUser?.Name ?? "Гость";
    public string UserEmail => CurrentUser?.Email ?? string.Empty;
    public string? UserAvatar => CurrentUser?.AvatarUrl;
    public string UserPhone => CurrentUser?.Phone ?? string.Empty;
    public string MemberSince => CurrentUser != null 
        ? $"Участник с {CurrentUser.CreatedAt.Year}" 
        : string.Empty;
    public void RefreshUserData()
    {
        OnPropertyChanged(nameof(CurrentUser));
        OnPropertyChanged(nameof(UserName));
        OnPropertyChanged(nameof(UserEmail));
        OnPropertyChanged(nameof(UserAvatar));
        OnPropertyChanged(nameof(UserPhone));
        OnPropertyChanged(nameof(MemberSince));
    }
    public ICommand LogoutCommand { get; }
    public ICommand ToggleThemeCommand { get; }
    public ICommand EditProfileCommand { get; }
    public ICommand ReviewHistoryCommand { get; }
    public ICommand PrivacyCommand { get; }
    public ProfileViewModel()
    {
        _notificationsEnabled = PreferencesService.Instance.NotificationsEnabled;
        _isDarkTheme = PreferencesService.Instance.IsDarkTheme;
        if (Application.Current != null)
        {
            Application.Current.UserAppTheme = _isDarkTheme ? AppTheme.Dark : AppTheme.Light;
        }
        LogoutCommand = new Command(OnLogout);
        ToggleThemeCommand = new Command<bool>(OnToggleTheme);
        EditProfileCommand = new Command(OnEditProfile);
        ReviewHistoryCommand = new Command(OnReviewHistory);
        PrivacyCommand = new Command(OnPrivacy);
        LoadStatistics();
    }
    public void LoadStatistics()
    {
        var user = AuthService.Instance.CurrentUser;
        if (user == null) return;
        var mainViewModel = new MainViewModel();
        mainViewModel.InitializeData();
        VisitedLocationsCount = mainViewModel.Locations.Count(l => l.IsFavorite);
        ReviewsCount = mainViewModel.Locations
            .Where(l => l.Reviews != null)
            .SelectMany(l => l.Reviews!)
            .Count(r => r.Author == user.Name);
        PhotosCount = 0;
        OnPropertyChanged(nameof(VisitedLocationsCount));
        OnPropertyChanged(nameof(ReviewsCount));
        OnPropertyChanged(nameof(PhotosCount));
    }
    private void OnEditProfile()
    {
        EditProfileRequested?.Invoke(this, EventArgs.Empty);
    }
    private void OnReviewHistory()
    {
        ReviewHistoryRequested?.Invoke(this, EventArgs.Empty);
    }
    private void OnPrivacy()
    {
        PrivacyRequested?.Invoke(this, EventArgs.Empty);
    }
    public event EventHandler? EditProfileRequested;
    public event EventHandler? ReviewHistoryRequested;
    public event EventHandler? PrivacyRequested;
    private void OnLogout()
    {
        AuthService.Instance.Logout();
        if (Application.Current?.Windows.Count > 0)
        {
            Application.Current.Windows[0].Page = new NavigationPage(new LoginPage());
        }
    }
    private void OnToggleTheme(bool isDark)
    {
        IsDarkTheme = isDark;
        if (Application.Current != null)
        {
            Application.Current.UserAppTheme = isDark ? AppTheme.Dark : AppTheme.Light;
        }
    }
    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}