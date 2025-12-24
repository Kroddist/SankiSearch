using System;
using Microsoft.Maui.Controls;
using Microsoft.Maui.ApplicationModel;
using Sanki.Services;
using Sanki.Views;
namespace Sanki;
public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }
    protected override async void OnStart()
    {
        base.OnStart();
        await RequestLocationPermission();
    }
    private async Task RequestLocationPermission()
    {
        try
        {
            var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
            if (status != PermissionStatus.Granted)
            {
                status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
                if (status != PermissionStatus.Granted)
                {
                    System.Diagnostics.Debug.WriteLine("Разрешение на местоположение не предоставлено");
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error requesting location permission: {ex.Message}");
        }
    }
    protected override Window CreateWindow(IActivationState? activationState)
    {
        try
        {
            ContentPage startPage;
            if (AuthService.Instance.IsAuthenticated)
            {
                startPage = new MainPage();
            }
            else
            {
                startPage = new LoginPage();
            }
            return new Window(new NavigationPage(startPage));
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error creating window: {ex}");
            var errorPage = new ContentPage
            {
                Content = new Label 
                { 
                    Text = $"Ошибка: {ex.Message}\n\n{ex.StackTrace}",
                    Margin = new Thickness(20)
                }
            };
            return new Window(new NavigationPage(errorPage));
        }
    }
}