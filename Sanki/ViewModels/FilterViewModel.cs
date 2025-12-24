using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Sanki.Models;
using Sanki.Data;
using Sanki.Services;

namespace Sanki.ViewModels;

public class FilterViewModel : INotifyPropertyChanged
{
    private readonly DatabaseContext _database;
    private readonly AuthService _authService;

    public ObservableCollection<FilterOption> ActivityOptions { get; } = new();
    public ObservableCollection<AmenityOption> AmenityOptions { get; } = new();

    private int _resultCount = 42;
    public int ResultCount
    {
        get => _resultCount;
        set
        {
            if (_resultCount == value) return;
            _resultCount = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(ResultText));
        }
    }

    private double? _maxDistance;
    public double? MaxDistance
    {
        get => _maxDistance;
        set
        {
            if (_maxDistance == value) return;
            _maxDistance = value;
            OnPropertyChanged();
            UpdateResultCount();
            SaveFilterState(); // Сохраняем состояние при изменении
        }
    }

    public string ResultText => $"Показать {ResultCount} вариантов";

    public ICommand ResetCommand { get; }
    public ICommand ToggleActivityCommand { get; }

    public FilterViewModel()
    {
        _database = new DatabaseContext();
        _authService = AuthService.Instance;
        
        try
        {
            Seed();
            LoadFilterState(); // Загружаем сохраненное состояние
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error in FilterViewModel.Seed(): {ex.Message}");
        }
        
        ResetCommand = new Command(ResetSelections);
        ToggleActivityCommand = new Command<FilterOption>(ToggleActivity);
    }
    
    private async void LoadFilterState()
    {
        try
        {
            var userId = _authService.CurrentUser?.Email;
            var state = await _database.GetFilterStateAsync(userId).ConfigureAwait(false);
            
            if (state != null)
            {
                var selectedActivities = state.GetSelectedActivitiesList();
                foreach (var activity in ActivityOptions)
                {
                    activity.IsSelected = selectedActivities.Contains(activity.Name);
                }
                
                MaxDistance = state.MaxDistance;
                
                var amenities = state.GetAmenitiesDict();
                foreach (var amenity in AmenityOptions)
                {
                    if (amenities.ContainsKey(amenity.Name))
                    {
                        amenity.IsEnabled = amenities[amenity.Name];
                    }
                }
                
                UpdateResultCount();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка загрузки состояния фильтров: {ex.Message}");
        }
    }
    
    private async void SaveFilterState()
    {
        try
        {
            var userId = _authService.CurrentUser?.Email;
            var state = new FilterState
            {
                UserId = userId,
                MaxDistance = MaxDistance
            };
            
            var selectedActivities = ActivityOptions
                .Where(a => a.IsSelected)
                .Select(a => a.Name)
                .ToList();
            state.SetSelectedActivitiesList(selectedActivities);
            
            var amenities = AmenityOptions
                .ToDictionary(a => a.Name, a => a.IsEnabled);
            state.SetAmenitiesDict(amenities);
            
            await _database.SaveFilterStateAsync(state);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка сохранения состояния фильтров: {ex.Message}");
        }
    }

    private void Seed()
    {
        ActivityOptions.Clear();
        ActivityOptions.Add(new FilterOption { Name = "Лыжи", Icon = "🎿", IsSelected = true });
        ActivityOptions.Add(new FilterOption { Name = "Сноуборд", Icon = "🏂" });
        ActivityOptions.Add(new FilterOption { Name = "Санки", Icon = "🛷" });
        ActivityOptions.Add(new FilterOption { Name = "Коньки", Icon = "⛸" });
        ActivityOptions.Add(new FilterOption { Name = "Тюбинг", Icon = "🛟" });

        AmenityOptions.Clear();
        AmenityOptions.Add(new AmenityOption { Name = "Прокат инвентаря", Icon = "🔑", IsEnabled = true });
        AmenityOptions.Add(new AmenityOption { Name = "Подъемник", Icon = "🛗" });
        AmenityOptions.Add(new AmenityOption { Name = "Освещение трасс", Icon = "💡" });
        AmenityOptions.Add(new AmenityOption { Name = "Теплое кафе", Icon = "☕", IsEnabled = true });
        AmenityOptions.Add(new AmenityOption { Name = "Инструктор", Icon = "🎯" });

        UpdateResultCount();
    }

    private void ResetSelections()
    {
        foreach (var opt in ActivityOptions)
            opt.IsSelected = false;
        foreach (var amenity in AmenityOptions)
            amenity.IsEnabled = false;

        var firstActivity = ActivityOptions.FirstOrDefault();
        if (firstActivity != null)
            firstActivity.IsSelected = true;
        
        var firstAmenity = AmenityOptions.FirstOrDefault();
        if (firstAmenity != null)
            firstAmenity.IsEnabled = true;

        MaxDistance = null;

        OnCollectionChanged();
        UpdateResultCount();
        SaveFilterState(); // Сохраняем состояние
    }

    private void ToggleActivity(FilterOption? option)
    {
        if (option is null) return;
        option.IsSelected = !option.IsSelected;
        OnCollectionChanged();
        UpdateResultCount();
        SaveFilterState(); // Сохраняем состояние
    }

    public void SetAmenityState(AmenityOption option, bool isEnabled)
    {
        option.IsEnabled = isEnabled;
        OnCollectionChanged();
        UpdateResultCount();
        SaveFilterState(); // Сохраняем состояние
    }

    private void UpdateResultCount()
    {
        var activityFactor = Math.Max(1, ActivityOptions.Count(o => o.IsSelected));
        var amenityFactor = Math.Max(1, AmenityOptions.Count(a => a.IsEnabled));
        ResultCount = 5 * activityFactor + amenityFactor * 2 + 30;
    }

    private void OnCollectionChanged()
    {
        OnPropertyChanged(nameof(ActivityOptions));
        OnPropertyChanged(nameof(AmenityOptions));
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}


