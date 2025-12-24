using Sanki.Models;
using Sanki.Data;
namespace Sanki.Services;
public class YandexMapsService
{
    private readonly HttpClient _httpClient;
    private readonly DatabaseContext _database;
    public YandexMapsService()
    {
        _httpClient = new HttpClient();
        _database = new DatabaseContext();
    }
    public async Task<List<LocationModel>> SearchNearbyPlacesAsync(double latitude, double longitude, double radiusKm = 25, string? category = null)
    {
        try
        {
            System.Diagnostics.Debug.WriteLine($"Поиск мест около: Lat={latitude}, Lon={longitude}, радиус={radiusKm} км");
            var knownPlaces = await GetKnownMoscowPlacesWithGeocodingAsync();
            System.Diagnostics.Debug.WriteLine($"Найдено мест: {knownPlaces.Count}");
            var nearbyPlaces = knownPlaces
                .Where(p => p.Latitude.HasValue && p.Longitude.HasValue)
                .Select(p =>
                {
                    var distance = CalculateDistance(latitude, longitude, p.Latitude!.Value, p.Longitude!.Value);
                    p.DistanceKm = distance;
                    if (distance > 1000)
                    {
                        p.Distance = "Далеко";
                    }
                    else if (distance < 1)
                    {
                        p.Distance = $"{(distance * 1000):F0} м";
                    }
                    else
                    {
                        p.Distance = $"{distance:F1} км";
                    }
                    return p;
                })
                .Where(p => p.DistanceKm <= radiusKm || p.DistanceKm <= 100)
                .OrderBy(p => p.DistanceKm)
                .Take(50)
                .ToList();
            System.Diagnostics.Debug.WriteLine($"Мест в радиусе {radiusKm} км: {nearbyPlaces.Count}");
            if (nearbyPlaces.Count < 5)
            {
                    nearbyPlaces = knownPlaces
                    .Select(p =>
                    {
                        if (p.Latitude.HasValue && p.Longitude.HasValue)
                        {
                            var distance = CalculateDistance(latitude, longitude, p.Latitude.Value, p.Longitude.Value);
                            p.DistanceKm = distance;
                            if (distance > 1000)
                            {
                                p.Distance = "Далеко";
                            }
                            else if (distance < 1)
                            {
                                p.Distance = $"{(distance * 1000):F0} м";
                            }
                            else
                            {
                                p.Distance = $"{distance:F1} км";
                            }
                        }
                        return p;
                    })
                    .OrderBy(p => p.DistanceKm ?? double.MaxValue)
                    .ToList();
                System.Diagnostics.Debug.WriteLine($"Расширен поиск: найдено {nearbyPlaces.Count} мест");
            }
            return nearbyPlaces;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка поиска мест: {ex.Message}");
            return new List<LocationModel>();
        }
    }
    private async Task<List<LocationModel>> GetKnownMoscowPlacesWithGeocodingAsync()
    {
        var places = GetKnownMoscowPlaces();
        foreach (var place in places)
        {
            if (!string.IsNullOrEmpty(place.Address))
            {
                try
                {
                    var (lat, lon) = await GeocodeAddressAsync(place.Address);
                    if (lat.HasValue && lon.HasValue)
                    {
                        place.Latitude = lat.Value;
                        place.Longitude = lon.Value;
                        System.Diagnostics.Debug.WriteLine($"Геокодирование для {place.Name} ({place.Address}): Lat={lat}, Lon={lon}");
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"Не удалось получить координаты для {place.Name} ({place.Address})");
                    }
                    await Task.Delay(200);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Ошибка геокодирования для {place.Name}: {ex.Message}");
                }
            }
        }
        return places;
    }
    public async Task<(double? Latitude, double? Longitude)> GeocodeAddressAsync(string address)
    {
        try
        {
            var cached = await _database.GetGeocodingCacheAsync(address);
            if (cached.HasValue)
            {
                System.Diagnostics.Debug.WriteLine($"Использован кэш для адреса: {address}");
                return cached.Value;
            }
            var encodedAddress = Uri.EscapeDataString(address);
            var url = $"{AppConfig.YandexGeocoderUrl}?apikey={AppConfig.YandexMapsApiKey}&geocode={encodedAddress}&format=json&results=1";
            var response = await _httpClient.GetStringAsync(url);
            using var doc = System.Text.Json.JsonDocument.Parse(response);
            var responseNode = doc.RootElement.GetProperty("response");
            var geoObjectCollection = responseNode.GetProperty("GeoObjectCollection");
            var featureMember = geoObjectCollection.GetProperty("featureMember");
            if (featureMember.GetArrayLength() > 0)
            {
                var firstResult = featureMember[0].GetProperty("GeoObject");
                var point = firstResult.GetProperty("Point");
                var pos = point.GetProperty("pos").GetString();
                var coords = pos?.Split(' ');
                if (coords != null && coords.Length == 2)
                {
                    var longitude = double.Parse(coords[0], System.Globalization.CultureInfo.InvariantCulture);
                    var latitude = double.Parse(coords[1], System.Globalization.CultureInfo.InvariantCulture);
                    await _database.SaveGeocodingCacheAsync(address, latitude, longitude);
                    System.Diagnostics.Debug.WriteLine($"Геокодирование успешно: {address} -> Lat={latitude}, Lon={longitude}");
                    return (latitude, longitude);
                }
            }
            System.Diagnostics.Debug.WriteLine($"Геокодирование не удалось для адреса: {address}");
            return (null, null);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка геокодирования адреса {address}: {ex.Message}");
            return (null, null);
        }
    }
    public async Task<LocationModel?> AddLocationByAddressAsync(string name, string address, string category, 
        double rating = 0, string? description = null, string? workTime = null)
    {
        var (latitude, longitude) = await GeocodeAddressAsync(address);
        if (latitude.HasValue && longitude.HasValue)
        {
            return new LocationModel
            {
                Name = name,
                Address = address,
                Latitude = latitude.Value,
                Longitude = longitude.Value,
                Category = category,
                Rating = rating,
                Description = description ?? string.Empty,
                WorkTime = workTime ?? "Не указано",
                Status = "Открыто",
                Tags = category.Split(',').Select(t => t.Trim()).ToList()
            };
        }
        return null;
    }
    private List<LocationModel> GetKnownMoscowPlaces()
    {
        var allPlaces = new List<LocationModel>
        {
            new LocationModel
            {
                Name = "Красная площадь",
                Address = "Москва, Красная площадь",
                Latitude = 55.7539,
                Longitude = 37.6208,
                Category = "Ice Skating, Sledding",
                Status = "Открыто",
                Rating = 4.8,
                Tags = new List<string> { "Ice Skating", "Sledding" },
                HasLift = false,
                HasLighting = true,
                IsPaid = false,
                Description = "Главная площадь Москвы. Зимой здесь заливают каток и устанавливают горки для катания на санках.",
                WorkTime = "Круглосуточно",
                ImageUrl = "https://images.unsplash.com/photo-1579952363873-27f3bade9f55?w=800"
            },
            new LocationModel
            {
                Name = "Нагатинская, 24",
                Address = "Москва, ул. Нагатинская, 24",
                Latitude = 55.6828,
                Longitude = 37.6214,
                Category = "Skiing, Snowboard",
                Status = "Открыто",
                Rating = 4.5,
                Tags = new List<string> { "Skiing", "Snowboard" },
                HasLift = true,
                HasLighting = true,
                IsPaid = true,
                Description = "Горнолыжный склон на Нагатинской улице. Оборудованные трассы для лыж и сноуборда. Современное оснащение и качественное обслуживание.",
                WorkTime = "10:00 - 22:00",
                ImageUrl = "https://images.unsplash.com/photo-1551524164-6cf77f7e7368?w=800"
            },
            new LocationModel
            {
                Name = "Спортивный комплекс «Кант»",
                Address = "Москва, Электролитный проезд, вл. 7Б",
                Latitude = 55.6500,
                Longitude = 37.6000,
                Category = "Skiing, Snowboard",
                Status = "Открыто",
                Rating = 4.6,
                Tags = new List<string> { "Skiing", "Snowboard" },
                HasLift = true,
                HasLighting = true,
                IsPaid = true,
                Description = "Спортивный комплекс с 20 трассами различной сложности. Есть учебные трассы для начинающих. Современное оборудование и профессиональные инструкторы. Метро: Нагорная",
                WorkTime = "09:00 - 22:00",
                ImageUrl = "https://images.unsplash.com/photo-1551524559-8af4e6624178?w=800",
                TrailsDescription = "• 20 трасс различной сложности\n• Учебные трассы для начинающих\n• Трассы для среднего уровня\n• Профессиональные трассы",
                Rentals = new List<RentalItem>
                {
                    new RentalItem { Title = "Лыжный комплект", Subtitle = "Лыжи, палки, ботинки", Price = "700 ₽", Unit = "/ час", Icon = "🎿" },
                    new RentalItem { Title = "Сноуборд", Subtitle = "Доска, ботинки", Price = "900 ₽", Unit = "/ час", Icon = "🏂" },
                    new RentalItem { Title = "Шлем", Subtitle = "Защитный", Price = "150 ₽", Unit = "/ час", Icon = "🪖" }
                }
            },
            new LocationModel
            {
                Name = "Лата-Трэк",
                Address = "Москва, ул. Крылатская, д. 1",
                Latitude = 55.7570,
                Longitude = 37.4250,
                Category = "Skiing, Snowboard",
                Status = "Открыто",
                Rating = 4.7,
                Tags = new List<string> { "Skiing", "Snowboard" },
                HasLift = true,
                HasLighting = true,
                IsPaid = true,
                Description = "Горнолыжный комплекс с оборудованными трассами разной сложности. Современное оснащение и качественное обслуживание. Отличное место для семейного отдыха. Метро: Крылатское",
                WorkTime = "10:00 - 23:00",
                ImageUrl = "https://images.unsplash.com/photo-1547036967-23d11aacaee0?w=800",
                TrailsDescription = "• Трассы для начинающих\n• Трассы среднего уровня\n• Профессиональные трассы\n• Оборудованные подъемники",
                Rentals = new List<RentalItem>
                {
                    new RentalItem { Title = "Лыжный комплект", Subtitle = "Лыжи, палки, ботинки", Price = "800 ₽", Unit = "/ час", Icon = "🎿" },
                    new RentalItem { Title = "Сноуборд", Subtitle = "Доска, ботинки", Price = "1000 ₽", Unit = "/ час", Icon = "🏂" },
                    new RentalItem { Title = "Шлем", Subtitle = "Защитный", Price = "150 ₽", Unit = "/ час", Icon = "🪖" }
                }
            },
            new LocationModel
            {
                Name = "Воробьевы горы",
                Address = "Москва, Улица Косыгина, д. 28",
                Latitude = 55.7100,
                Longitude = 37.5500,
                Category = "Skiing, Snowboard",
                Status = "Открыто",
                Rating = 4.5,
                Tags = new List<string> { "Skiing", "Snowboard" },
                HasLift = false,
                HasLighting = true,
                IsPaid = false,
                Description = "Популярное место для катания на лыжах и санках. Профессиональные трассы с живописным видом на Москву. Бесплатный вход. Идеально для активного отдыха. Метро: Воробьевы горы",
                WorkTime = "Круглосуточно",
                ImageUrl = "https://images.unsplash.com/photo-1547036967-23d11aacaee0?w=800",
                TrailsDescription = "• Профессиональные трассы\n• Трассы для среднего уровня\n• Бесплатный вход\n• Круглосуточный доступ"
            },
            new LocationModel
            {
                Name = "Горнолыжный склон «Узкое»",
                Address = "Москва, Севастопольский проспект, вл. 101",
                Latitude = 55.6100,
                Longitude = 37.5500,
                Category = "Skiing, Snowboard",
                Status = "Открыто",
                Rating = 4.4,
                Tags = new List<string> { "Skiing", "Snowboard" },
                HasLift = true,
                HasLighting = true,
                IsPaid = true,
                Description = "Горнолыжный склон в районе Коньково. Оборудованные трассы и подъемники. Удобное расположение с хорошей транспортной доступностью. Метро: Коньково/Ясенево",
                WorkTime = "09:00 - 21:00",
                ImageUrl = "https://images.unsplash.com/photo-1551524559-8af4e6624178?w=800",
                TrailsDescription = "• Трассы различной сложности\n• Подъемники\n• Освещение трасс\n• Прокат инвентаря",
                Rentals = new List<RentalItem>
                {
                    new RentalItem { Title = "Лыжный комплект", Subtitle = "Лыжи, палки, ботинки", Price = "600 ₽", Unit = "/ час", Icon = "🎿" },
                    new RentalItem { Title = "Сноуборд", Subtitle = "Доска, ботинки", Price = "750 ₽", Unit = "/ час", Icon = "🏂" }
                }
            },
            new LocationModel
            {
                Name = "Северное Бутово",
                Address = "Москва, Севастопольский проспект, 35-й км МКАД",
                Latitude = 55.5500,
                Longitude = 37.5500,
                Category = "Skiing, Snowboard",
                Status = "Открыто",
                Rating = 4.3,
                Tags = new List<string> { "Skiing", "Snowboard" },
                HasLift = true,
                HasLighting = true,
                IsPaid = true,
                Description = "Горнолыжный склон на 35-м км МКАД. Удобное расположение с хорошей транспортной доступностью. Просторные трассы и современное оборудование.",
                WorkTime = "09:00 - 21:00",
                ImageUrl = "https://images.unsplash.com/photo-1547036967-23d11aacaee0?w=800",
                TrailsDescription = "• Трассы для всех уровней\n• Подъемники\n• Освещение\n• Парковка",
                Rentals = new List<RentalItem>
                {
                    new RentalItem { Title = "Лыжный комплект", Subtitle = "Лыжи, палки, ботинки", Price = "650 ₽", Unit = "/ час", Icon = "🎿" },
                    new RentalItem { Title = "Сноуборд", Subtitle = "Доска, ботинки", Price = "800 ₽", Unit = "/ час", Icon = "🏂" }
                }
            },
            new LocationModel
            {
                Name = "Ново-Переделкино",
                Address = "Москва, Проектируемый пр-д № 635, д. 9, стр. 1",
                Latitude = 55.6500,
                Longitude = 37.3500,
                Category = "Skiing, Snowboard",
                Status = "Открыто",
                Rating = 4.4,
                Tags = new List<string> { "Skiing", "Snowboard" },
                HasLift = true,
                HasLighting = true,
                IsPaid = true,
                Description = "Горнолыжный склон в Ново-Переделкино. Современное оборудование и качественные трассы. Отличная инфраструктура для активного отдыха.",
                WorkTime = "09:00 - 21:00",
                ImageUrl = "https://images.unsplash.com/photo-1551524559-8af4e6624178?w=800",
                TrailsDescription = "• Трассы различной сложности\n• Подъемники\n• Освещение трасс\n• Кафе и раздевалки",
                Rentals = new List<RentalItem>
                {
                    new RentalItem { Title = "Лыжный комплект", Subtitle = "Лыжи, палки, ботинки", Price = "700 ₽", Unit = "/ час", Icon = "🎿" },
                    new RentalItem { Title = "Сноуборд", Subtitle = "Доска, ботинки", Price = "850 ₽", Unit = "/ час", Icon = "🏂" },
                    new RentalItem { Title = "Шлем", Subtitle = "Защитный", Price = "150 ₽", Unit = "/ час", Icon = "🪖" }
                }
            }
        };
        foreach (var place in allPlaces)
        {
            System.Diagnostics.Debug.WriteLine($"Место: {place.Name}, Адрес: {place.Address}, Координаты: Lat={place.Latitude}, Lon={place.Longitude}");
        }
        System.Diagnostics.Debug.WriteLine($"Всего мест: {allPlaces.Count}");
        return allPlaces;
    }
    private double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371;
        var dLat = ToRadians(lat2 - lat1);
        var dLon = ToRadians(lon2 - lon1);
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return R * c;
    }
    private double ToRadians(double degrees) => degrees * Math.PI / 180;
}