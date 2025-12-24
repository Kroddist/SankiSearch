using Microsoft.Maui.Controls;
using Sanki.ViewModels;
namespace Sanki.Views;
public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
        BindingContext = new LoginViewModel();
        var viewModel = (LoginViewModel)BindingContext;
        viewModel.LoginSuccess += OnLoginSuccess;
        viewModel.NavigateToRegister += OnNavigateToRegister;
    }
    private void OnLoginSuccess(object? sender, EventArgs e)
    {
        if (Application.Current?.Windows.Count > 0)
        {
            Application.Current.Windows[0].Page = new NavigationPage(new MainPage());
        }
    }
    private async void OnNavigateToRegister(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new RegisterPage());
    }
}