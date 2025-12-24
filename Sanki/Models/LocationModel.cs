using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
namespace Sanki.Models;
public class LocationModel : INotifyPropertyChanged
{
    private double _rating;
    private bool _isFavorite;
    public string Name { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public double Rating
    {
        get => _rating;
        set
        {
            if (_rating != value)
            {
                _rating = value;
                OnPropertyChanged();
            }
        }
    }
    public string Category { get; set; } = string.Empty;
    public string Distance { get; set; } = string.Empty;
    public string WorkTime { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Status { get; set; } = "Открыто";
    public string? Phone { get; set; }
    public string? Website { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public string? Description { get; set; }
    public string? TrailsDescription { get; set; }
    public bool HasLift { get; set; }
    public bool HasLighting { get; set; }
    public bool IsPaid { get; set; }
    public double? DistanceKm { get; set; }
    public bool IsFavorite
    {
        get => _isFavorite;
        set
        {
            if (_isFavorite != value)
            {
                _isFavorite = value;
                OnPropertyChanged();
            }
        }
    }
    public List<string> Tags { get; set; } = new();
    public List<RentalItem> Rentals { get; set; } = new();
    public List<ReviewModel> Reviews { get; set; } = new();
    public string FirstTag => Tags?.FirstOrDefault() ?? string.Empty;
    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}