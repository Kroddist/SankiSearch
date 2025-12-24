using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Devices.Sensors;
using Sanki.Models;
namespace Sanki.ViewModels;
public class MainViewModel : INotifyPropertyChanged
{
    private readonly ObservableCollection<LocationModel> _allLocations = new();
    public ObservableCollection<LocationModel> Locations { get; } = new();
    private LocationModel? _selected;
    public LocationModel? Selected
    {
        get => _selected;
        set
        {
            if (_selected == value) return;
            _selected = value;
            OnPropertyChanged();
        }
    }
    private string _searchText = string.Empty;
    public string SearchText
    {
        get => _searchText;
        set
        {
            if (_searchText == value) return;
            _searchText = value;
            OnPropertyChanged();
            FilterLocations();
        }
    }
    private bool _isMapView = false;
    public bool IsMapView
    {
        get => _isMapView;
        set
        {
            if (_isMapView == value) return;
            _isMapView = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(IsListView));
        }
    }
    public bool IsListView => !_isMapView;
    public ICommand ToggleViewCommand { get; }
    public ICommand ApplyFiltersCommand { get; }
    public ICommand ToggleFavoriteCommand { get; }
    private FilterViewModel? _currentFilters;
    public MainViewModel()
    {
        ToggleViewCommand = new Command(() => IsMapView = !IsMapView);
        ApplyFiltersCommand = new Command<FilterViewModel>(ApplyFilters);
        ToggleFavoriteCommand = new Command<LocationModel>(ToggleFavorite);
        InitializeData();
    }
    public void InitializeData()
    {
    }
    private async Task UpdateDistancesAsync()
    {
        try
        {
            var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
            var location = await Geolocation.GetLocationAsync(request);
            if (location != null)
            {
                foreach (var loc in _allLocations)
                {
                    if (loc.Latitude.HasValue && loc.Longitude.HasValue)
                    {
                        var distance = Location.CalculateDistance(
                            location.Latitude, location.Longitude,
                            loc.Latitude.Value, loc.Longitude.Value,
                            DistanceUnits.Kilometers);
                        loc.Distance = $"{distance:F1} km";
                        loc.DistanceKm = distance;
                    }
                }
                FilterLocations();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error getting location: {ex.Message}");
        }
    }
    private async void ToggleFavorite(LocationModel? location)
    {
        if (location == null) return;
        var favoriteService = new Services.FavoriteService();
        if (location.IsFavorite)
        {
            await favoriteService.RemoveFromFavoritesAsync(location);
            location.IsFavorite = false;
        }
        else
        {
            await favoriteService.AddToFavoritesAsync(location);
            location.IsFavorite = true;
        }
        OnPropertyChanged(nameof(Locations));
    }
    private void Seed()
    {
        _allLocations.Clear();
        Locations.Clear();
        _allLocations.Add(new LocationModel
        {
            Name = "Rosa Khutor",
            ImageUrl = "https://lh3.googleusercontent.com/aida-public/AB6AXuDSNXG5eRxIB7ixXm6gG5__gLY3Hfz2ooXxzweQCEOns5y0oPOIDER2WUEsnfl_F8UMyAPti5Sb94dRAD_Nytcp0catlCF9r56wFAtyvbN-Gu6HhI7Dt5sZB6J4tc229T6cT2-8VFf0JqzjsBPTU16LvrDQvOXlU5d_22sirAo3FOBwnAmbkkHSmjPeMFKgkcBrOLJreGhJczdujjA3QF9tqnrBTyigAi2cQYsEQsQRdgXPHcOz_3Z7JPboLJHvxZpk8BM3bgL72BU",
            Rating = 4.8,
            Category = "Skiing, Snowboard",
            Distance = "12 km",
            DistanceKm = 12.0,
            WorkTime = "08:00 - 22:00",
            Address = "Московская область, Красногорск",
            Phone = "+7 (495) 241-00-00",
            Website = "rosakhutor.com",
            Latitude = 55.8200,
            Longitude = 37.3300,
            Description = "Крупнейший горнолыжный курорт России с современной инфраструктурой и трассами мирового уровня.",
            TrailsDescription = "• 20 трасс различной сложности\n• Синие трассы: 8 (для начинающих)\n• Красные трассы: 7 (средний уровень)\n• Черные трассы: 5 (для профессионалов)\n• Максимальная длина трассы: 3500 м\n• Перепад высот: 1534 м",
            HasLift = true,
            HasLighting = true,
            IsPaid = true,
            Tags = new() { "Skiing", "Snowboard" },
            Status = "Открыто",
            Rentals = new()
            {
                new RentalItem { Title = "Лыжный комплект", Subtitle = "Лыжи, палки, ботинки", Price = "500 ₽", Unit = "/ час", Icon = "🎿" },
                new RentalItem { Title = "Сноуборд комплект", Subtitle = "Доска, ботинки", Price = "600 ₽", Unit = "/ час", Icon = "🏂" },
                new RentalItem { Title = "Шлем", Subtitle = "Защитный", Price = "150 ₽", Unit = "/ час", Icon = "🪖" },
            },
            Reviews = new()
            {
                new ReviewModel { Author = "Алексей М.", RatingText = "5.0", Text = "Отличный курорт! Трассы подготовлены идеально, подъемники работают без сбоев.", TimeAgo = "2 дня назад", Avatar = "https://lh3.googleusercontent.com/aida-public/AB6AXuBlft_aoBRKo4EGKO_mOk_-_hP04vIlgkM-g7D8x3xmd_p-8-hq131ND-2yJTIZq7yucdaXCZ0ra2u6TDgQObuOY_5bcWgPmLc1725AGyevxuGHvNDDVNZgFayki2E_5MsmPF1TiWdc_Z2grET0V4ShaqDFos4GH4JobgiRCkmHsatUH4h1eF1ZPEOHorsWp5da3b5CZxbtXbi6AhD4Ua4dxCEUqgktwXJhKWxzo8d00gaMzFrMyJk6tLjsfD8HFkwxFcq4tnlSAoQ" },
                new ReviewModel { Author = "Мария К.", RatingText = "4.0", Text = "Очереди в выходные, кафе уютное.", TimeAgo = "1 неделю назад", Avatar = "https://lh3.googleusercontent.com/aida-public/AB6AXuCgdQHKt8sVcHxCxTTN_IGowIZeZGDhkHef639ubGyZ4xcNl76F8GP3XtowGlepDMVrt72KTlAX_sac_uWeaMgha38scHPx43wCH7QGuZzoXIf1RggDro9MxrFh8iQCM49Tf4JHWBmF01dHeK4Ztb41Dt0JTToMzQaijZjRnlk_xjg-17Eh_POjvvj3Sez5YroCJTt7LKuGsUnu03m7je2wb060SawgyUgFVuHuEijOqx42K9wfvMd7E1VZbi9mNBWj3BI2RLYEBqo" },
            }
        });
        _allLocations.Add(new LocationModel
        {
            Name = "Family Snow Park",
            ImageUrl = "https://lh3.googleusercontent.com/aida-public/AB6AXuAB-hFfMDgT6M0c3NFkAFReLoT8W1LNbWg00B2Ebxno6pfHfhiSZX3YZazyrI6Ftn70XNzJdLed18ivdQxvp-Wwb6iSURUfdfra4rYCG35E2JeJeYJH40PN2Oft3vvbExg2J606YZl1gpF1GtxQmbJnEA-SGmqW6J2T88rKxPo9hYZpdXiOun_EfXPoMYu08DxSoGkUwoxLcCXR3Rr9QO8Wef4dYsyA2sjjkQnZbHaYbe-9xFJgXY9bZLdO99iSUAQZFcGcvdbHF-8",
            Rating = 4.5,
            Category = "Tubing",
            Distance = "5.4 km",
            DistanceKm = 5.4,
            WorkTime = "10:00 - 18:00",
            Address = "Московская область, Дмитровский район",
            Phone = "+7 (495) 123-45-67",
            Website = "familysnowpark.ru",
            Latitude = 55.7558,
            Longitude = 37.6173,
            Description = "Идеальное место для семейного отдыха с детьми. Безопасные трассы для тюбинга и отличная инфраструктура.",
            TrailsDescription = "• 3 трассы для тюбинга\n• Длина трасс: 150-200 м\n• Подъемник для тюбинга\n• Детская зона\n• Безопасные ограждения",
            HasLift = true,
            HasLighting = false,
            IsPaid = true,
            Tags = new() { "Tubing" },
            Status = "Открыто",
            Rentals = new()
            {
                new RentalItem { Title = "Тюбинг", Subtitle = "1 час", Price = "400 ₽", Unit = "/ час", Icon = "🛟" },
                new RentalItem { Title = "Шлем", Subtitle = "Защитный", Price = "150 ₽", Unit = "/ час", Icon = "🪖" },
            },
            Reviews = new()
            {
                new ReviewModel { Author = "Ольга П.", RatingText = "4.5", Text = "Классно для семьи, очереди умеренные.", TimeAgo = "3 дня назад", Avatar = "https://lh3.googleusercontent.com/aida-public/AB6AXuCfE2Gf8ocGcClyFWCo_egSkiSGspxlVyTQ8jjepIvCLSt2KVI4QUpupK4UxYVarlx5ng7SjwqiPQFoT4fFIzhZVWd3eNJWc25MLCYYN9Iv6-peHs5OBCbEfgcnO-Ea_w1TgSqnO2A53NiSh3ZyKGT9s4mlx5ZTD7uO7uAhkeHWsmAECjs7Zn--joUWHFsF9Gz-Rd2TG47v4yspgRikuMPwmTDoSj2Q9wEih1cuJChO4ePI_ZTUjSXnHbRo6PjwW9xrmaeNoXYS8rM" },
            }
        });
        _allLocations.Add(new LocationModel
        {
            Name = "Silver Forest",
            ImageUrl = "https://lh3.googleusercontent.com/aida-public/AB6AXuBYNU8OAfBArR3g_C1a3miFXiS_fLwinWqfh2WntRw96Mi467itRK9E2AYVbwDgOFCGqoX-s64EyJjWZto3BLR89l_yA9QqxboaepjgU2AYhprgly-xEBI4Kzu57YhQ0MCRjYwal4qAXkMq4fj1N8gpKksfQZ4SCwvVFbKpgfZShnSl5n68vSPOLSvGkWGvQrxXJRmeD1-6HBp7mXkFd0m8K203XKXFn7UzZZPgOp1hdykCITLwQOYGw9IquexgoRNI-Ne3IEirVUc",
            Rating = 4.9,
            Category = "Cross Country",
            Distance = "22 km",
            DistanceKm = 22.0,
            WorkTime = "06:00 - 20:00",
            Address = "Московская область, Пушкино",
            Phone = "+7 (495) 234-56-78",
            Website = "silverforest.ru",
            Latitude = 56.0100,
            Longitude = 37.8500,
            Description = "Живописные лыжные трассы для беговых лыж среди соснового леса. Идеально для любителей природы и спокойного отдыха.",
            TrailsDescription = "• 15 км лыжных трасс\n• Синие трассы: 8 км\n• Красные трассы: 5 км\n• Черные трассы: 2 км\n• Подготовка трасс ежедневно\n• Лыжня для классического хода",
            HasLift = false,
            HasLighting = false,
            IsPaid = false,
            Tags = new() { "Cross Country" },
            Status = "Открыто",
        });
        _allLocations.Add(new LocationModel
        {
            Name = "Снежная Долина",
            ImageUrl = "https://lh3.googleusercontent.com/aida-public/AB6AXuDSNXG5eRxIB7ixXm6gG5__gLY3Hfz2ooXxzweQCEOns5y0oPOIDER2WUEsnfl_F8UMyAPti5Sb94dRAD_Nytcp0catlCF9r56wFAtyvbN-Gu6HhI7Dt5sZB6J4tc229T6cT2-8VFf0JqzjsBPTU16LvrDQvOXlU5d_22sirAo3FOBwnAmbkkHSmjPeMFKgkcBrOLJreGhJczdujjA3QF9tqnrBTyigAi2cQYsEQsQRdgXPHcOz_3Z7JPboLJHvxZpk8BM3bgL72BU",
            Rating = 4.6,
            Category = "Skiing, Snowboard, Tubing",
            Distance = "8.2 km",
            DistanceKm = 8.2,
            WorkTime = "09:00 - 20:00",
            Address = "Московская область, Истра",
            Phone = "+7 (495) 234-56-78",
            Website = "snowvalley.ru",
            Latitude = 55.9225,
            Longitude = 36.8603,
            Description = "Современный горнолыжный комплекс с разнообразными трассами для всех уровней подготовки. Отличная инфраструктура и сервис.",
            TrailsDescription = "• 12 трасс различной сложности\n• Синие трассы: 5 (для начинающих)\n• Красные трассы: 4 (средний уровень)\n• Черные трассы: 3 (для профессионалов)\n• Трассы для тюбинга: 3\n• Максимальная длина: 1200 м",
            HasLift = true,
            HasLighting = true,
            IsPaid = true,
            Tags = new() { "Skiing", "Snowboard", "Tubing" },
            Status = "Открыто",
            Rentals = new()
            {
                new RentalItem { Title = "Лыжный комплект", Subtitle = "Лыжи, палки, ботинки", Price = "450 ₽", Unit = "/ час", Icon = "🎿" },
                new RentalItem { Title = "Сноуборд", Subtitle = "Доска, ботинки", Price = "550 ₽", Unit = "/ час", Icon = "🏂" },
                new RentalItem { Title = "Тюбинг", Subtitle = "1 час", Price = "350 ₽", Unit = "/ час", Icon = "🛟" },
            },
        });
        _allLocations.Add(new LocationModel
        {
            Name = "Ледовый Дворец",
            ImageUrl = "https://lh3.googleusercontent.com/aida-public/AB6AXuAB-hFfMDgT6M0c3NFkAFReLoT8W1LNbWg00B2Ebxno6pfHfhiSZX3YZazyrI6Ftn70XNzJdLed18ivdQxvp-Wwb6iSURUfdfra4rYCG35E2JeJeYJH40PN2Oft3vvbExg2J606YZl1gpF1GtxQmbJnEA-SGmqW6J2T88rKxPo9hYZpdXiOun_EfXPoMYu08DxSoGkUwoxLcCXR3Rr9QO8Wef4dYsyA2sjjkQnZbHaYbe-9xFJgXY9bZLdO99iSUAQZFcGcvdbHF-8",
            Rating = 4.3,
            Category = "Ice Skating",
            Distance = "3.5 km",
            DistanceKm = 3.5,
            WorkTime = "10:00 - 23:00",
            Address = "Москва, центр",
            Phone = "+7 (495) 123-45-67",
            Website = "icepalace.ru",
            Latitude = 55.7558,
            Longitude = 37.6173,
            Description = "Крытый каток с искусственным льдом. Идеальное место для катания на коньках в любое время года.",
            TrailsDescription = "• Площадь катка: 1800 м²\n• Олимпийский размер\n• Каток для фигурного катания\n• Зона для начинающих\n• Раздевалки и прокат",
            HasLift = false,
            HasLighting = true,
            IsPaid = true,
            Tags = new() { "Ice Skating" },
            Status = "Открыто",
            Rentals = new()
            {
                new RentalItem { Title = "Коньки", Subtitle = "Прокат", Price = "200 ₽", Unit = "/ час", Icon = "⛸" },
            },
        });
        _allLocations.Add(new LocationModel
        {
            Name = "Горнолыжный Комплекс",
            ImageUrl = "https://lh3.googleusercontent.com/aida-public/AB6AXuBYNU8OAfBArR3g_C1a3miFXiS_fLwinWqfh2WntRw96Mi467itRK9E2AYVbwDgOFCGqoX-s64EyJjWZto3BLR89l_yA9QqxboaepjgU2AYhprgly-xEBI4Kzu57YhQ0MCRjYwal4qAXkMq4fj1N8gpKksfQZ4SCwvVFbKpgfZShnSl5n68vSPOLSvGkWGvQrxXJRmeD1-6HBp7mXkFd0m8K203XKXFn7UzZZPgOp1hdykCITLwQOYGw9IquexgoRNI-Ne3IEirVUc",
            Rating = 4.7,
            Category = "Skiing, Snowboard",
            Distance = "15 km",
            DistanceKm = 15.0,
            WorkTime = "09:00 - 21:00",
            Address = "Московская область, Дмитров",
            Phone = "+7 (495) 987-65-43",
            Website = "ski-complex.ru",
            Latitude = 56.3400,
            Longitude = 37.5100,
            Description = "Крупный горнолыжный комплекс с разнообразными трассами для всех уровней подготовки, сноупарком и школой инструкторов.",
            TrailsDescription = "• 12 трасс различной сложности\n• Сноупарк\n• Учебные склоны\n• Подъемники\n• Рестораны и кафе",
            HasLift = true,
            HasLighting = true,
            IsPaid = true,
            Tags = new() { "Skiing", "Snowboard" },
            Status = "Открыто",
            Rentals = new()
            {
                new RentalItem { Title = "Лыжный комплект", Subtitle = "Лыжи, палки, ботинки", Price = "500 ₽", Unit = "/ час", Icon = "🎿" },
                new RentalItem { Title = "Сноуборд", Subtitle = "Доска, ботинки", Price = "600 ₽", Unit = "/ час", Icon = "🏂" },
                new RentalItem { Title = "Шлем", Subtitle = "Защитный", Price = "150 ₽", Unit = "/ час", Icon = "🪖" },
            },
        });
        foreach (var location in _allLocations)
        {
            Locations.Add(location);
        }
        Selected = Locations.FirstOrDefault();
    }
    public void ApplyFilters(FilterViewModel? filters)
    {
        _currentFilters = filters;
        FilterLocations();
    }
    private void FilterLocations()
    {
        Locations.Clear();
        var query = _allLocations.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var searchLower = SearchText.ToLowerInvariant();
            query = query.Where(loc =>
                loc.Name.ToLowerInvariant().Contains(searchLower) ||
                loc.Address.ToLowerInvariant().Contains(searchLower) ||
                loc.Category.ToLowerInvariant().Contains(searchLower) ||
                loc.Tags.Any(tag => tag.ToLowerInvariant().Contains(searchLower)));
        }
        if (_currentFilters != null)
        {
            var selectedActivities = _currentFilters.ActivityOptions
                .Where(a => a.IsSelected)
                .Select(a => a.Name)
                .ToList();
            if (selectedActivities.Any())
            {
                query = query.Where(loc =>
                    selectedActivities.Any(activity =>
                        loc.Category.Contains(activity, StringComparison.OrdinalIgnoreCase) ||
                        loc.Tags.Any(tag => tag.Contains(activity, StringComparison.OrdinalIgnoreCase))));
            }
            var needsRental = _currentFilters.AmenityOptions
                .FirstOrDefault(a => a.Name.Contains("Прокат") && a.IsEnabled);
            if (needsRental != null && needsRental.IsEnabled)
            {
                query = query.Where(loc => loc.Rentals != null && loc.Rentals.Any());
            }
            var needsLift = _currentFilters.AmenityOptions
                .FirstOrDefault(a => a.Name.Contains("Подъемник") && a.IsEnabled);
            if (needsLift != null && needsLift.IsEnabled)
            {
                query = query.Where(loc => loc.HasLift);
            }
            var needsLighting = _currentFilters.AmenityOptions
                .FirstOrDefault(a => a.Name.Contains("Освещение") && a.IsEnabled);
            if (needsLighting != null && needsLighting.IsEnabled)
            {
                query = query.Where(loc => loc.HasLighting);
            }
            if (_currentFilters.MaxDistance.HasValue && _currentFilters.MaxDistance.Value > 0)
            {
                var maxDist = _currentFilters.MaxDistance.Value;
                query = query.Where(loc => 
                    !loc.DistanceKm.HasValue || loc.DistanceKm.Value <= maxDist);
            }
        }
        var sortedQuery = query.OrderByDescending(loc =>
        {
            if (string.IsNullOrWhiteSpace(SearchText)) return 0;
            var searchLower = SearchText.ToLowerInvariant();
            var score = 0;
            if (loc.Name.ToLowerInvariant().Contains(searchLower)) score += 10;
            if (loc.Category.ToLowerInvariant().Contains(searchLower)) score += 5;
            if (loc.Tags.Any(tag => tag.ToLowerInvariant().Contains(searchLower))) score += 3;
            if (loc.Address.ToLowerInvariant().Contains(searchLower)) score += 1;
            return score;
        })
        .ThenByDescending(loc => loc.Rating)
        .ThenBy(loc =>
        {
            if (loc.Distance != null && loc.Distance.Contains("km"))
            {
                var distanceStr = loc.Distance.Replace(" km", "").Trim();
                if (double.TryParse(distanceStr, out var distance))
                {
                    return distance;
                }
            }
            return double.MaxValue;
        });
        foreach (var location in sortedQuery)
        {
            Locations.Add(location);
        }
        Selected = Locations.FirstOrDefault();
        OnPropertyChanged(nameof(Locations));
    }
    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}