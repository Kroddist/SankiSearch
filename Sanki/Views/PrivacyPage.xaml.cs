using Microsoft.Maui.Controls;
namespace Sanki.Views;
public partial class PrivacyPage : ContentPage
{
    public PrivacyPage()
    {
        InitializeComponent();
    }
    private async void OnBack(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
    private async void OnPersonalData(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new EditProfilePage());
    }
    private async void OnChangePassword(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new ChangePasswordPage());
    }
    private async void OnActiveSessions(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new ActiveSessionsPage());
    }
    private async void OnLogoutAllDevices(object? sender, EventArgs e)
    {
        var confirmed = await DisplayAlert(
            "Выйти из всех устройств",
            "Вы уверены, что хотите завершить все активные сессии на всех устройствах?",
            "Завершить все",
            "Отмена");
        if (confirmed)
        {
            await DisplayAlert("Успешно", "Все сессии завершены", "OK");
        }
    }
    private async void OnDeleteAccount(object? sender, EventArgs e)
    {
        var confirmed = await DisplayAlert(
            "Удаление аккаунта",
            "Вы уверены, что хотите удалить свой аккаунт? Это действие нельзя отменить.",
            "Удалить",
            "Отмена");
        if (confirmed)
        {
            var doubleConfirm = await DisplayAlert(
                "Подтверждение удаления",
                "Это действие необратимо. Ваш аккаунт будет удален в течение 30 дней.",
                "Да, удалить",
                "Отмена");
            if (doubleConfirm)
            {
                await DisplayAlert(
                    "Аккаунт удален",
                    "Ваш аккаунт будет удален в течение 30 дней. Вы можете восстановить его, войдя в систему до истечения этого срока.",
                    "OK");
            }
        }
    }
}