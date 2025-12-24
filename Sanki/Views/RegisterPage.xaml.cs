using Microsoft.Maui.Controls;
using Sanki.ViewModels;
namespace Sanki.Views;
public partial class RegisterPage : ContentPage
{
    public RegisterPage()
    {
        InitializeComponent();
        BindingContext = new RegisterViewModel();
        var viewModel = (RegisterViewModel)BindingContext;
        viewModel.RegisterSuccess += OnRegisterSuccess;
        viewModel.NavigateToLogin += OnNavigateToLogin;
    }
    private void OnRegisterSuccess(object? sender, EventArgs e)
    {
        if (Application.Current?.Windows.Count > 0)
        {
            Application.Current.Windows[0].Page = new NavigationPage(new MainPage());
        }
    }
    private async void OnNavigateToLogin(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
    private async void OnBack(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}