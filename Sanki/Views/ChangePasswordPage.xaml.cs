using Microsoft.Maui.Controls;
using Sanki.ViewModels;
namespace Sanki.Views;
public partial class ChangePasswordPage : ContentPage
{
    public ChangePasswordPage()
    {
        InitializeComponent();
        BindingContext = new ChangePasswordViewModel();
        var viewModel = (ChangePasswordViewModel)BindingContext;
        viewModel.PasswordChanged += OnPasswordChanged;
    }
    private async void OnBack(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
    private async void OnPasswordChanged(object? sender, EventArgs e)
    {
        await DisplayAlert("Успешно", "Пароль изменен", "OK");
        await Navigation.PopAsync();
    }
}