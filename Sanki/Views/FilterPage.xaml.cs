using Microsoft.Maui.Controls;
using Sanki.Models;
using Sanki.ViewModels;
namespace Sanki.Views;
public partial class FilterPage : ContentPage
{
    private FilterViewModel Vm => (FilterViewModel)BindingContext;
    public event EventHandler<FilterViewModel>? FiltersApplied;
    public FilterPage()
    {
        InitializeComponent();
        BindingContext = new FilterViewModel();
    }
    private void OnAmenityToggled(object sender, ToggledEventArgs e)
    {
        if (sender is not Switch toggle || toggle.BindingContext is not AmenityOption amenity) return;
        Vm.SetAmenityState(amenity, e.Value);
    }
    private async void OnCloseClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
    private async void OnApplyFilters(object sender, EventArgs e)
    {
        if (sender is Button button)
        {
            await button.ScaleTo(0.95, 100);
            await button.ScaleTo(1.0, 100);
        }
        FiltersApplied?.Invoke(this, Vm);
        await Navigation.PopAsync();
    }
    private async void OnActivityTapped(object sender, EventArgs e)
    {
        if (sender is Border border && border.BindingContext is FilterOption option)
        {
            await border.ScaleTo(0.95, 100);
            await border.ScaleTo(1.0, 100);
            Vm.ToggleActivityCommand.Execute(option);
        }
    }
    private void OnDistanceChanged(object? sender, ValueChangedEventArgs e)
    {
        var value = e.NewValue;
        Vm.MaxDistance = value >= 50 ? null : value;
        if (DistanceLabel != null)
        {
            if (value >= 50)
            {
                DistanceLabel.Text = "Без ограничений";
            }
            else
            {
                DistanceLabel.Text = $"До {value:F0} км";
            }
        }
    }
    private void OnResetDistance(object? sender, EventArgs e)
    {
        if (DistanceSlider != null)
        {
            DistanceSlider.Value = 50;
            Vm.MaxDistance = null;
            if (DistanceLabel != null)
            {
                DistanceLabel.Text = "Без ограничений";
            }
        }
    }
    private void OnDistanceQuickSelect(object? sender, EventArgs e)
    {
        if (sender is Button button && DistanceSlider != null)
        {
            var text = button.Text;
            double value = text switch
            {
                "5 км" => 5,
                "10 км" => 10,
                "25 км" => 25,
                "50+ км" => 50,
                _ => 50
            };
            DistanceSlider.Value = value;
            button.ScaleTo(0.95, 100).ContinueWith(_ => button.ScaleTo(1.0, 100));
        }
    }
    private async void OnDifficultySelected(object? sender, EventArgs e)
    {
        if (sender is Button button)
        {
            await button.ScaleTo(0.95, 100);
            await button.ScaleTo(1.0, 100);
            if (BeginnerButton != null) 
            {
                BeginnerButton.BackgroundColor = Colors.Transparent;
                BeginnerButton.TextColor = Color.FromArgb("#6b7280");
                BeginnerButton.FontAttributes = FontAttributes.None;
            }
            if (IntermediateButton != null)
            {
                IntermediateButton.BackgroundColor = Colors.Transparent;
                IntermediateButton.TextColor = Color.FromArgb("#6b7280");
                IntermediateButton.FontAttributes = FontAttributes.None;
            }
            if (ExpertButton != null)
            {
                ExpertButton.BackgroundColor = Colors.Transparent;
                ExpertButton.TextColor = Color.FromArgb("#6b7280");
                ExpertButton.FontAttributes = FontAttributes.None;
            }
            button.BackgroundColor = Colors.White;
            button.TextColor = Color.FromArgb("#135bec");
            button.FontAttributes = FontAttributes.Bold;
        }
    }
}