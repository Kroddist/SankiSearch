using Microsoft.Maui.Controls;
namespace Sanki.Views;
public partial class ActiveSessionsPage : ContentPage
{
    public ActiveSessionsPage()
    {
        InitializeComponent();
    }
    private async void OnBack(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
    private async void OnLogoutDevice(object? sender, EventArgs e)
    {
        var confirmed = await DisplayAlert(
            "Завершить сессию",
            "Вы уверены, что хотите завершить сессию на этом устройстве?",
            "Завершить",
            "Отмена");
        if (confirmed)
        {
            await DisplayAlert("Успешно", "Сессия завершена", "OK");
        }
    }
    private async void OnLogoutAll(object? sender, EventArgs e)
    {
        var confirmed = await DisplayAlert(
            "Завершить все сессии",
            "Вы уверены, что хотите завершить все активные сессии на всех устройствах?",
            "Завершить все",
            "Отмена");
        if (confirmed)
        {
            await DisplayAlert("Успешно", "Все сессии завершены", "OK");
        }
    }
}