using System.Linq;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices.Sensors;
using Sanki.Models;
using Sanki.Services;
using Sanki.ViewModels;
namespace Sanki.Views;
public partial class MainPage : ContentPage
{
    private MainViewModel? Vm => BindingContext as MainViewModel;
    private bool _isNavigatingHandlerSubscribed = false;
    private readonly YandexMapsService _mapsService = new();
    private readonly FavoriteService _favoriteService = new();
    private Location? _userLocation;
    private bool _isUpdatingMarkers = false;
    private bool _markersInitialized = false;
    public WebView? GetLocationMap() => this.FindByName<WebView>("LocationMap");
    public MainPage()
    {
        try
        {
            BindingContext = new MainViewModel();
            InitializeComponent();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error in MainPage constructor: {ex}");
            System.Diagnostics.Debug.WriteLine($"Inner exception: {ex.InnerException?.Message}");
            System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
            throw;
        }
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        Vm?.InitializeData();
        if (Vm != null)
        {
            Vm.Locations.CollectionChanged -= OnLocationsChanged;
            Vm.Locations.CollectionChanged += OnLocationsChanged;
            await GetAndSetUserLocation();
            if (Vm.IsMapView && LocationMap != null && !_markersInitialized)
            {
                await Task.Delay(300);
                await UpdateMapMarkers();
                _markersInitialized = true;
            }
        }
    }
    private async Task GetAndSetUserLocation()
    {
        try
        {
            var status = await Microsoft.Maui.ApplicationModel.Permissions.RequestAsync<Microsoft.Maui.ApplicationModel.Permissions.LocationWhenInUse>();
            if (status != Microsoft.Maui.ApplicationModel.PermissionStatus.Granted)
            {
                System.Diagnostics.Debug.WriteLine("Разрешение на геолокацию не предоставлено");
                var moscowCenter = new Location(55.7558, 37.6173);
                _userLocation = moscowCenter;
                await LoadNearbyPlaces(moscowCenter.Latitude, moscowCenter.Longitude);
                return;
            }
            var lastKnownLocation = await Geolocation.Default.GetLastKnownLocationAsync();
            Location? location = null;
            if (lastKnownLocation != null)
            {
                var timeDiff = DateTime.UtcNow - lastKnownLocation.Timestamp.DateTime;
                if (timeDiff.TotalMinutes < 5)
                {
                    location = lastKnownLocation;
                }
            }
            if (location == null)
            {
                var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
                location = await Geolocation.Default.GetLocationAsync(request);
            }
            if (location != null)
            {
                System.Diagnostics.Debug.WriteLine($"Местоположение получено: Lat={location.Latitude}, Lon={location.Longitude}");
                if (location.Latitude < 50 || location.Latitude > 60 || 
                    location.Longitude < 30 || location.Longitude > 40)
                {
                    System.Diagnostics.Debug.WriteLine($"Координаты выглядят неправильными. Используем центр Москвы.");
                    var moscowCenter = new Location(55.7558, 37.6173);
                    _userLocation = moscowCenter;
                    await LoadNearbyPlaces(moscowCenter.Latitude, moscowCenter.Longitude);
                    return;
                }
                _userLocation = location;
                if (Vm?.IsMapView == true && LocationMap != null)
                {
                    await SetUserLocation(location.Latitude, location.Longitude);
                }
                await LoadNearbyPlaces(location.Latitude, location.Longitude);
            }
            else
            {
                var moscowCenter = new Location(55.7558, 37.6173);
                _userLocation = moscowCenter;
                await LoadNearbyPlaces(moscowCenter.Latitude, moscowCenter.Longitude);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error getting user location: {ex.Message}");
            var moscowCenter = new Location(55.7558, 37.6173);
            _userLocation = moscowCenter;
            await LoadNearbyPlaces(moscowCenter.Latitude, moscowCenter.Longitude);
        }
    }
    private async Task LoadNearbyPlaces(double latitude, double longitude)
    {
        try
        {
            if (Vm == null) return;
            var nearbyPlaces = await _mapsService.SearchNearbyPlacesAsync(latitude, longitude, 50);
            await _favoriteService.LoadFavoritesStatusAsync(nearbyPlaces);
            foreach (var place in nearbyPlaces)
            {
                if (!Vm.Locations.Any(l => 
                    Math.Abs(l.Latitude ?? 0 - (place.Latitude ?? 0)) < 0.0001 &&
                    Math.Abs(l.Longitude ?? 0 - (place.Longitude ?? 0)) < 0.0001))
                {
                    Vm.Locations.Add(place);
                }
            }
            if (Vm.IsMapView)
            {
                await UpdateMapMarkers();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading nearby places: {ex.Message}");
        }
    }
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        if (Vm != null)
        {
            Vm.Locations.CollectionChanged -= OnLocationsChanged;
        }
    }
    private void OnLocationsChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
    {
        if (Vm?.IsMapView == true && LocationMap != null && _markersInitialized)
        {
            _ = UpdateMapMarkers();
        }
    }
    private async Task UpdateMapMarkers()
    {
        if (LocationMap == null || Vm == null) return;
        if (_isUpdatingMarkers)
        {
            System.Diagnostics.Debug.WriteLine("Обновление маркеров уже выполняется, пропускаем...");
            return;
        }
        try
        {
            _isUpdatingMarkers = true;
            if (!LocationMap.IsVisible)
            {
                _isUpdatingMarkers = false;
                return;
            }
            await Task.Delay(300);
            if (_userLocation != null)
            {
                await SetUserLocation(_userLocation.Latitude, _userLocation.Longitude);
                var latStr = _userLocation.Latitude.ToString(System.Globalization.CultureInfo.InvariantCulture);
                var lonStr = _userLocation.Longitude.ToString(System.Globalization.CultureInfo.InvariantCulture);
                var centerScript = $"setCenter({latStr}, {lonStr}, 12);";
                await LocationMap.EvaluateJavaScriptAsync(centerScript);
            }
            else
            {
                var centerScript = $"setCenter(55.7558, 37.6173, 11);";
                await LocationMap.EvaluateJavaScriptAsync(centerScript);
            }
            await LocationMap.EvaluateJavaScriptAsync("clearMarkers();");
            await Task.Delay(100);
            int markerIndex = 0;
            var locationsList = Vm.Locations
                .Where(l => l.Latitude.HasValue && l.Longitude.HasValue)
                .OrderBy(l => l.DistanceKm ?? double.MaxValue)
                .Take(100)
                .ToList();
            System.Diagnostics.Debug.WriteLine($"Обновление маркеров: найдено {locationsList.Count} мест для отображения");
            const int batchSize = 10;
            for (int i = 0; i < locationsList.Count; i += batchSize)
            {
                var batch = locationsList.Skip(i).Take(batchSize);
                var batchScript = string.Join(";\n", batch.Select(location =>
                {
                    var name = EscapeJavaScript(location.Name);
                    var address = EscapeJavaScript(location.Address ?? "");
                    var category = EscapeJavaScript(location.Category ?? "");
                    var rating = location.Rating;
                    var distance = EscapeJavaScript(location.Distance ?? "");
                    var lat = location.Latitude!.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
                    var lon = location.Longitude!.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
                    System.Diagnostics.Debug.WriteLine($"Добавление маркера: {location.Name} - Lat={lat}, Lon={lon}");
                    return $"addMarker({lat}, {lon}, '{name}', '{address}', {markerIndex++}, '{category}', {rating}, '{distance}')";
                }));
                await LocationMap.EvaluateJavaScriptAsync(batchScript);
                if (i + batchSize < locationsList.Count)
                {
                    await Task.Delay(50);
                }
            }
            var handlersScript = @"
                window.markerClickedCallback = function(markerId) {
                    window.location.href = 'markerclicked:' + markerId;
                };
            ";
            await LocationMap.EvaluateJavaScriptAsync(handlersScript);
            if (!_isNavigatingHandlerSubscribed)
            {
                LocationMap.Navigating += OnWebViewNavigating;
                _isNavigatingHandlerSubscribed = true;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error updating map markers: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
        }
        finally
        {
            _isUpdatingMarkers = false;
        }
    }
    private string EscapeJavaScript(string input)
    {
        if (string.IsNullOrEmpty(input)) return "";
        return input
            .Replace("\\", "\\\\")
            .Replace("'", "\\'")
            .Replace("\"", "\\\"")
            .Replace("\r", "\\r")
            .Replace("\n", "\\n");
    }
    public async Task SearchOnMap(string query)
    {
        if (LocationMap == null || string.IsNullOrWhiteSpace(query)) return;
        try
        {
            var escapedQuery = EscapeJavaScript(query);
            var searchScript = $"searchOnMap('{escapedQuery}');";
            await LocationMap.EvaluateJavaScriptAsync(searchScript);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error searching on map: {ex.Message}");
        }
    }
    public async Task SetUserLocation(double lat, double lon)
    {
        if (LocationMap == null) return;
        try
        {
            System.Diagnostics.Debug.WriteLine($"Устанавливаем местоположение пользователя на карте: {lat}, {lon}");
            var latStr = lat.ToString(System.Globalization.CultureInfo.InvariantCulture);
            var lonStr = lon.ToString(System.Globalization.CultureInfo.InvariantCulture);
            var script = $"setUserLocation({latStr}, {lonStr});";
            await LocationMap.EvaluateJavaScriptAsync(script);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка установки местоположения: {ex.Message}");
        }
    }
    public async Task BuildRoute(double fromLat, double fromLon, double toLat, double toLon, string? routeName = null)
    {
        if (LocationMap == null) return;
        try
        {
            var name = routeName != null ? EscapeJavaScript(routeName) : "Маршрут";
            var script = $"buildRoute({fromLat}, {fromLon}, {toLat}, {toLon}, '{name}');";
            await LocationMap.EvaluateJavaScriptAsync(script);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error building route: {ex.Message}");
        }
    }
    public async Task SetMapType(string type)
    {
        if (LocationMap == null) return;
        try
        {
            var script = $"setMapType('{type}');";
            await LocationMap.EvaluateJavaScriptAsync(script);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error setting map type: {ex.Message}");
        }
    }
    public async Task FilterMarkersByCategory(string? category)
    {
        if (LocationMap == null) return;
        try
        {
            if (string.IsNullOrWhiteSpace(category))
            {
                await UpdateMapMarkers();
            }
            else
            {
                var escapedCategory = EscapeJavaScript(category);
                var script = $"filterMarkersByCategory('{escapedCategory}');";
                await LocationMap.EvaluateJavaScriptAsync(script);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error filtering markers: {ex.Message}");
        }
    }
    private async void OnWebViewNavigating(object? sender, WebNavigatingEventArgs e)
    {
        if (e.Url.StartsWith("markerclicked:") || e.Url.StartsWith("openlocation:"))
        {
            e.Cancel = true;
            var url = e.Url;
            int markerIndex = -1;
            if (url.StartsWith("markerclicked:"))
            {
                int.TryParse(url.Replace("markerclicked:", ""), out markerIndex);
            }
            else if (url.StartsWith("openlocation:"))
            {
                int.TryParse(url.Replace("openlocation:", ""), out markerIndex);
            }
            if (markerIndex >= 0 && Vm != null)
            {
                var locations = Vm.Locations.Where(l => l.Latitude.HasValue && l.Longitude.HasValue).ToList();
                if (markerIndex < locations.Count)
                {
                    var location = locations[markerIndex];
                    System.Diagnostics.Debug.WriteLine($"Открываем карточку места: {location.Name}");
                    await Navigation.PushAsync(new LocationDetailPage(location));
                }
            }
        }
    }
    private async void OnFilterClicked(object sender, EventArgs e)
    {
        var filterPage = new FilterPage();
        await Navigation.PushAsync(filterPage);
        filterPage.FiltersApplied += async (s, filters) =>
        {
            Vm?.ApplyFilters(filters);
            if (Vm?.IsMapView == true)
            {
                await Task.Delay(300);
                await UpdateMapMarkers();
            }
        };
    }
    private async void OnToggleView(object sender, EventArgs e)
    {
        if (Vm == null) return;
        Vm.IsMapView = !Vm.IsMapView;
        if (MapButton != null && ListButton != null)
        {
            if (Vm.IsMapView)
            {
                MapButton.TextColor = Colors.White;
                MapButton.BackgroundColor = Color.FromArgb("#135bec");
                MapButton.FontAttributes = FontAttributes.Bold;
                ListButton.TextColor = Color.FromArgb("#4b5563");
                ListButton.BackgroundColor = Colors.Transparent;
                ListButton.FontAttributes = FontAttributes.None;
                await Task.Delay(300);
                if (_userLocation != null)
                {
                    await SetUserLocation(_userLocation.Latitude, _userLocation.Longitude);
                }
                else
                {
                    await GetAndSetUserLocation();
                }
                if (!_markersInitialized)
                {
                    await UpdateMapMarkers();
                    _markersInitialized = true;
                }
            }
            else
            {
                MapButton.TextColor = Color.FromArgb("#4b5563");
                MapButton.BackgroundColor = Colors.Transparent;
                MapButton.FontAttributes = FontAttributes.None;
                ListButton.TextColor = Colors.White;
                ListButton.BackgroundColor = Color.FromArgb("#135bec");
                ListButton.FontAttributes = FontAttributes.Bold;
            }
        }
    }
    private async void OnOpenLocation(object sender, EventArgs e)
    {
        if ((sender as VisualElement)?.BindingContext is LocationModel location)
        {
            if (sender is VisualElement element)
            {
                await element.ScaleTo(0.92, 80);
                await element.ScaleTo(1.0, 80);
            }
            await Navigation.PushAsync(new LocationDetailPage(location));
        }
    }
    private async void OnShowOnMap(object sender, EventArgs e)
    {
        if ((sender as VisualElement)?.BindingContext is LocationModel location && Vm != null)
        {
            Vm.IsMapView = true;
            if (MapButton != null && ListButton != null)
            {
                MapButton.TextColor = Colors.White;
                MapButton.BackgroundColor = Color.FromArgb("#135bec");
                MapButton.FontAttributes = FontAttributes.Bold;
                ListButton.TextColor = Color.FromArgb("#4b5563");
                ListButton.BackgroundColor = Colors.Transparent;
                ListButton.FontAttributes = FontAttributes.None;
            }
            await Task.Delay(300);
            if (location.Latitude.HasValue && location.Longitude.HasValue && LocationMap != null)
            {
                var centerScript = $"setCenter({location.Latitude!.Value}, {location.Longitude!.Value}, 14);";
                await LocationMap.EvaluateJavaScriptAsync(centerScript);
                await Task.Delay(200);
                var openBalloonScript = $@"
                    var marker = markers.find(m => m.id === {Vm.Locations.IndexOf(location)});
                    if (marker) {{
                        map.balloon.open(marker.geometry.getCoordinates(), {{
                            contentHeader: '{EscapeJavaScript(location.Name)}',
                            contentBody: '{EscapeJavaScript(location.Address ?? "")}'
                        }});
                    }}
                ";
                await LocationMap.EvaluateJavaScriptAsync(openBalloonScript);
            }
        }
    }
    private async void OnProfileClicked(object sender, EventArgs e)
    {
        if (sender is VisualElement element)
        {
            await element.ScaleTo(0.95, 100);
            await element.ScaleTo(1.0, 100);
        }
        await Navigation.PushAsync(new ProfilePage());
    }
    private void OnToggleFavorite(object sender, EventArgs e)
    {
        if (sender is Button button && button.BindingContext is LocationModel location && Vm != null)
        {
            Vm.ToggleFavoriteCommand.Execute(location);
            var targetColor = location.IsFavorite ? Color.FromArgb("#ef4444") : Color.FromArgb("#9ca3af");
            button.TextColor = targetColor;
            button.ScaleTo(1.2, 100).ContinueWith(_ => button.ScaleTo(1.0, 100));
        }
    }
    private void OnHomeClicked(object sender, EventArgs e)
    {
    }
    private async void OnFavoritesClicked(object sender, EventArgs e)
    {
        if (sender is VisualElement element)
        {
            await element.ScaleTo(0.95, 100);
            await element.ScaleTo(1.0, 100);
        }
        await Navigation.PushAsync(new FavoritesPage());
    }
    private string _currentMapType = "map";
    private async void OnMapTypeClicked(object sender, EventArgs e)
    {
        _currentMapType = _currentMapType switch
        {
            "map" => "satellite",
            "satellite" => "hybrid",
            "hybrid" => "map",
            _ => "map"
        };
        await SetMapType(_currentMapType);
        if (MapTypeButton != null)
        {
            var button = MapTypeButton.Content as Button;
            if (button != null)
            {
                button.Text = _currentMapType switch
                {
                    "satellite" => "🛰️",
                    "hybrid" => "🌍",
                    _ => "🗺️"
                };
            }
        }
    }
    private void OnFitBoundsClicked(object sender, EventArgs e)
    {
        if (LocationMap != null && Vm != null)
        {
            _ = LocationMap.EvaluateJavaScriptAsync("fitMarkersBounds();");
        }
    }
    private System.Threading.Timer? _searchTimer;
    private async void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        _searchTimer?.Dispose();
        _searchTimer = new System.Threading.Timer(async _ =>
        {
            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                if (!string.IsNullOrWhiteSpace(e.NewTextValue) && Vm?.IsMapView == true)
                {
                    await SearchOnMap(e.NewTextValue);
                }
            });
        }, null, 500, Timeout.Infinite);
    }
    private async void OnSearchCompleted(object? sender, EventArgs e)
    {
        if (SearchEntry != null && !string.IsNullOrWhiteSpace(SearchEntry.Text) && Vm?.IsMapView == true)
        {
            await SearchOnMap(SearchEntry.Text);
        }
    }
}