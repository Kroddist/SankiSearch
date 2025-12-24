using System.Linq;
using Microsoft.Maui.Controls;
using Sanki.Models;
using Sanki.ViewModels;

namespace Sanki.Views;

public partial class FavoritesPage : ContentPage
{
    public FavoritesPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadFavoriteLocations();
    }

    private async void LoadFavoriteLocations()
    {
        try
        {
            var favoriteService = new Services.FavoriteService();
            var favorites = await favoriteService.GetFavoriteLocationsAsync();
            
            var mapsService = new Services.YandexMapsService();
            var allPlaces = await mapsService.SearchNearbyPlacesAsync(55.7558, 37.6173, 100);
            
            var fullFavorites = new List<Models.LocationModel>();
            foreach (var fav in favorites)
            {
                var fullLocation = allPlaces.FirstOrDefault(p => 
                    Math.Abs((p.Latitude ?? 0) - (fav.Latitude ?? 0)) < 0.0001 &&
                    Math.Abs((p.Longitude ?? 0) - (fav.Longitude ?? 0)) < 0.0001);
                
                if (fullLocation != null)
                {
                    fullLocation.IsFavorite = true;
                    fullFavorites.Add(fullLocation);
                }
                else
                {
                    fav.IsFavorite = true;
                    fullFavorites.Add(fav);
                }
            }
            
            if (fullFavorites.Any())
            {
                EmptyLabel.IsVisible = false;
                FavoritesCollection.IsVisible = true;
                BindingContext = fullFavorites;
            }
            else
            {
                EmptyLabel.IsVisible = true;
                FavoritesCollection.IsVisible = false;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка загрузки избранного: {ex.Message}");
            EmptyLabel.IsVisible = true;
            FavoritesCollection.IsVisible = false;
        }
    }

    private async void OnBack(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private async void OnOpenLocation(object? sender, EventArgs e)
    {
        if ((sender as VisualElement)?.BindingContext is LocationModel location)
        {
            if (sender is VisualElement element)
            {
                await element.ScaleTo(0.95, 50);
                await element.ScaleTo(1.0, 50);
            }
            await Navigation.PushAsync(new LocationDetailPage(location));
        }
    }

    private async void OnToggleFavorite(object? sender, EventArgs e)
    {
        if (sender is Button button && button.BindingContext is LocationModel location)
        {
            await button.ScaleTo(0.8, 100);
            await button.ScaleTo(1.0, 100);
            
            var favoriteService = new Services.FavoriteService();
            await favoriteService.RemoveFromFavoritesAsync(location);
            location.IsFavorite = false;
            
            LoadFavoriteLocations();
        }
    }
    
    private async void OnShowOnMap(object? sender, EventArgs e)
    {
        if ((sender as VisualElement)?.BindingContext is LocationModel location)
        {
            await Navigation.PopAsync();
            
            if (Application.Current?.Windows.Count > 0 && Application.Current.Windows[0].Page is NavigationPage navPage)
            {
                if (navPage.CurrentPage is MainPage mainPage)
                {
                    if (mainPage.BindingContext is ViewModels.MainViewModel vm)
                    {
                        vm.IsMapView = true;
                        if (location.Latitude.HasValue && location.Longitude.HasValue)
                        {
                            var latStr = location.Latitude!.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
                            var lonStr = location.Longitude!.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
                            var script = $"setCenter({latStr}, {lonStr}, 15);";
                            var locationMap = mainPage.GetLocationMap();
                            if (locationMap != null)
                            {
                                await locationMap.EvaluateJavaScriptAsync(script);
                            }
                        }
                    }
                }
            }
        }
    }
}

