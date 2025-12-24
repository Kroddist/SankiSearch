using Microsoft.Maui.Controls;
using Sanki.Services;
using Sanki.ViewModels;
namespace Sanki.Views;
public partial class EditProfilePage : ContentPage
{
    public EditProfilePage()
    {
        InitializeComponent();
        BindingContext = new EditProfileViewModel();
        var viewModel = (EditProfileViewModel)BindingContext;
        viewModel.SaveSuccess += OnSaveSuccess;
        viewModel.Cancel += OnCancel;
    }
    private async void OnBack(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
    private async void OnSaveSuccess(object? sender, EventArgs e)
    {
        await DisplayAlert("Успешно", "Профиль обновлен", "OK");
        await Navigation.PopAsync();
    }
    private async void OnCancel(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}