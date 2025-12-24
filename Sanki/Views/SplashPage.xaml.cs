using Microsoft.Maui.Controls;
namespace Sanki.Views;
public partial class SplashPage : ContentPage
{
    public SplashPage()
    {
        InitializeComponent();
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await Task.Delay(1200);
        var window = Application.Current?.Windows.FirstOrDefault();
        if (window != null)
        {
            window.Page = new NavigationPage(new MainPage());
        }
    }
}