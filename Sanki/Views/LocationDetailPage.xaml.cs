using System.Linq;
using Microsoft.Maui.Controls;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Devices.Sensors;
using Sanki.Models;
using Sanki.Services;
namespace Sanki.Views;
public partial class LocationDetailPage : ContentPage
{
    private readonly LocationModel _location;
    private readonly ReviewService _reviewService;
    private readonly FavoriteService _favoriteService;
    public LocationDetailPage(LocationModel location)
    {
        InitializeComponent();
        _location = location;
        BindingContext = location;
        _reviewService = new ReviewService();
        _favoriteService = new FavoriteService();
        _ = LoadDataAsync();
    }
    private async Task LoadDataAsync()
    {
        var locationId = GetLocationId(_location);
        _location.IsFavorite = await _favoriteService.IsFavoriteAsync(_location);
        var reviews = await _reviewService.GetReviewsAsync(locationId);
        _location.Reviews = reviews;
        OnPropertyChanged(nameof(_location));
    }
    private string GetLocationId(LocationModel location)
    {
        if (location.Latitude.HasValue && location.Longitude.HasValue)
        {
            return $"{location.Latitude.Value:F6}_{location.Longitude.Value:F6}";
        }
        return location.Address ?? location.Name;
    }
    private async void OnBack(object sender, EventArgs e)
    {
        if (sender is VisualElement element)
        {
            await element.ScaleTo(0.95, 100);
            await element.FadeTo(0.7, 100);
        }
        await Navigation.PopAsync();
    }
    private async void OnRouteTapped(object? sender, EventArgs e)
    {
        if (sender is VisualElement element)
        {
            await element.ScaleTo(0.9, 100);
            await element.ScaleTo(1.0, 100);
        }
        if (_location.Latitude.HasValue && _location.Longitude.HasValue)
        {
            try
            {
                Location? userLocation = null;
                try
                {
                    var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
                    userLocation = await Geolocation.Default.GetLocationAsync(request);
                }
                catch
                {
                    userLocation = new Location(55.7558, 37.6173);
                }
                var destinationLat = _location.Latitude.Value;
                var destinationLon = _location.Longitude.Value;
                var startLat = userLocation?.Latitude ?? 55.7558;
                var startLon = userLocation?.Longitude ?? 37.6173;
                var action = await DisplayActionSheet(
                    "Построить маршрут",
                    "Отмена",
                    null,
                    "На карте в приложении",
                    "В Яндекс.Картах");
                if (action == "На карте в приложении")
                {
                    await Navigation.PopAsync();
                    if (Application.Current?.Windows.Count > 0 && Application.Current.Windows[0].Page is NavigationPage navPage)
                    {
                        if (navPage.CurrentPage is MainPage mainPage)
                        {
                            if (mainPage.BindingContext is ViewModels.MainViewModel vm)
                            {
                                vm.IsMapView = true;
                            }
                            await mainPage.BuildRoute(startLat, startLon, destinationLat, destinationLon, _location.Name);
                        }
                    }
                }
                else if (action == "В Яндекс.Картах")
                {
                    var yandexMapsUrl = $"https://yandex.ru/maps/?rtext={startLat},{startLon}~{destinationLat},{destinationLon}&rtt=auto";
                    await Launcher.OpenAsync(new Uri(yandexMapsUrl));
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка", $"Не удалось открыть карту: {ex.Message}", "OK");
            }
        }
        else if (!string.IsNullOrEmpty(_location.Address))
        {
            try
            {
                var encodedAddress = Uri.EscapeDataString(_location.Address);
                var yandexMapsUrl = $"https://yandex.ru/maps/?text={encodedAddress}";
                await Launcher.OpenAsync(new Uri(yandexMapsUrl));
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка", $"Не удалось открыть карту: {ex.Message}", "OK");
            }
        }
        else
        {
            await DisplayAlert("Информация", "Адрес не указан", "OK");
        }
    }
    private async void OnCallTapped(object? sender, EventArgs e)
    {
        if (sender is VisualElement element)
        {
            await element.ScaleTo(0.9, 100);
            await element.ScaleTo(1.0, 100);
        }
        if (string.IsNullOrEmpty(_location.Phone))
        {
            await DisplayAlert("Информация", "Телефон не указан", "OK");
            return;
        }
        try
        {
            PhoneDialer.Default.Open(_location.Phone);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Не удалось открыть телефон: {ex.Message}", "OK");
        }
    }
    private async void OnWebsiteTapped(object? sender, EventArgs e)
    {
        if (sender is VisualElement element)
        {
            await element.ScaleTo(0.9, 100);
            await element.ScaleTo(1.0, 100);
        }
        if (string.IsNullOrEmpty(_location.Website))
        {
            await DisplayAlert("Информация", "Сайт не указан", "OK");
            return;
        }
        try
        {
            var uri = _location.Website.StartsWith("http") 
                ? _location.Website 
                : $"https://{_location.Website}";
            await Launcher.OpenAsync(new Uri(uri));
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Не удалось открыть сайт: {ex.Message}", "OK");
        }
    }
    private async void OnShareTapped(object? sender, EventArgs e)
    {
        if (sender is VisualElement element)
        {
            await element.ScaleTo(0.9, 100);
            await element.ScaleTo(1.0, 100);
        }
        try
        {
            var text = $"{_location.Name}\n{_location.Address}\n⭐ {_location.Rating}";
            await Share.RequestAsync(new ShareTextRequest
            {
                Text = text,
                Title = "Поделиться локацией"
            });
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Не удалось поделиться: {ex.Message}", "OK");
        }
    }
    private async void OnAddReview(object? sender, EventArgs e)
    {
        if (!AuthService.Instance.IsAuthenticated)
        {
            var result = await DisplayAlert("Требуется авторизация", 
                "Для добавления отзыва необходимо войти в аккаунт", 
                "Войти", "Отмена");
            if (result && Application.Current?.Windows.Count > 0)
            {
                Application.Current.Windows[0].Page = new NavigationPage(new LoginPage());
            }
            return;
        }
        var rating = await DisplayActionSheet(
            "Оцените место",
            "Отмена",
            null,
            "5 - Отлично",
            "4 - Хорошо",
            "3 - Нормально",
            "2 - Плохо",
            "1 - Ужасно");
        if (rating == null || rating == "Отмена") return;
        var ratingValue = double.Parse(rating.Split(' ')[0]);
        var ratingText = await DisplayPromptAsync(
            "Ваш отзыв",
            "Напишите отзыв о месте",
            "Отправить",
            "Отмена",
            "Ваш отзыв...",
            -1,
            Keyboard.Default);
        if (!string.IsNullOrWhiteSpace(ratingText))
        {
            var locationId = GetLocationId(_location);
            var success = await _reviewService.AddReviewAsync(locationId, ratingValue, ratingText);
            if (success)
            {
                await LoadDataAsync();
                await DisplayAlert("Спасибо!", "Ваш отзыв добавлен", "OK");
            }
            else
            {
                await DisplayAlert("Ошибка", "Не удалось добавить отзыв", "OK");
            }
        }
    }
}