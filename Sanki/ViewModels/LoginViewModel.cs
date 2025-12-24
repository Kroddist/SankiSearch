using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using Sanki.Services;
namespace Sanki.ViewModels;
public class LoginViewModel : INotifyPropertyChanged
{
    private string _emailOrPhone = string.Empty;
    private string _password = string.Empty;
    private bool _isLoading;
    private string? _errorMessage;
    public string EmailOrPhone
    {
        get => _emailOrPhone;
        set
        {
            if (_emailOrPhone == value) return;
            _emailOrPhone = value;
            OnPropertyChanged();
            ClearError();
        }
    }
    public string Password
    {
        get => _password;
        set
        {
            if (_password == value) return;
            _password = value;
            OnPropertyChanged();
            ClearError();
        }
    }
    public bool IsLoading
    {
        get => _isLoading;
        set
        {
            if (_isLoading == value) return;
            _isLoading = value;
            OnPropertyChanged();
        }
    }
    public string? ErrorMessage
    {
        get => _errorMessage;
        set
        {
            if (_errorMessage == value) return;
            _errorMessage = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(HasError));
        }
    }
    public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);
    public ICommand LoginCommand { get; }
    public ICommand RegisterCommand { get; }
    public event EventHandler? LoginSuccess;
    public event EventHandler? NavigateToRegister;
    public LoginViewModel()
    {
        LoginCommand = new Command(async () => await LoginAsync(), () => !IsLoading);
        RegisterCommand = new Command(() => NavigateToRegister?.Invoke(this, EventArgs.Empty));
    }
    private async Task LoginAsync()
    {
        if (IsLoading) return;
        ClearError();
        if (string.IsNullOrWhiteSpace(EmailOrPhone))
        {
            ErrorMessage = "Укажите email или телефон";
            return;
        }
        if (string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Укажите пароль";
            return;
        }
        IsLoading = true;
        try
        {
            var (success, error) = await AuthService.Instance.LoginAsync(EmailOrPhone, Password);
            if (success)
            {
                LoginSuccess?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                ErrorMessage = error ?? "Ошибка входа";
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }
    private void ClearError()
    {
        if (!string.IsNullOrWhiteSpace(ErrorMessage))
        {
            ErrorMessage = null;
        }
    }
    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}