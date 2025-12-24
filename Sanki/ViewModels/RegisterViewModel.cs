using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using Sanki.Services;
namespace Sanki.ViewModels;
public class RegisterViewModel : INotifyPropertyChanged
{
    private string _email = string.Empty;
    private string? _phone;
    private string _password = string.Empty;
    private string _confirmPassword = string.Empty;
    private string _name = string.Empty;
    private bool _isLoading;
    private string? _errorMessage;
    public string Email
    {
        get => _email;
        set
        {
            if (_email == value) return;
            _email = value;
            OnPropertyChanged();
            ClearError();
        }
    }
    public string? Phone
    {
        get => _phone;
        set
        {
            if (_phone == value) return;
            _phone = value;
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
    public string ConfirmPassword
    {
        get => _confirmPassword;
        set
        {
            if (_confirmPassword == value) return;
            _confirmPassword = value;
            OnPropertyChanged();
            ClearError();
        }
    }
    public string Name
    {
        get => _name;
        set
        {
            if (_name == value) return;
            _name = value;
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
    public ICommand RegisterCommand { get; }
    public ICommand BackToLoginCommand { get; }
    public event EventHandler? RegisterSuccess;
    public event EventHandler? NavigateToLogin;
    public RegisterViewModel()
    {
        RegisterCommand = new Command(async () => await RegisterAsync(), () => !IsLoading);
        BackToLoginCommand = new Command(() => NavigateToLogin?.Invoke(this, EventArgs.Empty));
    }
    private async Task RegisterAsync()
    {
        if (IsLoading) return;
        ClearError();
        if (string.IsNullOrWhiteSpace(Email) && string.IsNullOrWhiteSpace(Phone))
        {
            ErrorMessage = "Укажите email или телефон";
            return;
        }
        if (string.IsNullOrWhiteSpace(Name))
        {
            ErrorMessage = "Укажите имя";
            return;
        }
        if (string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Укажите пароль";
            return;
        }
        if (Password != ConfirmPassword)
        {
            ErrorMessage = "Пароли не совпадают";
            return;
        }
        if (Password.Length < 6)
        {
            ErrorMessage = "Пароль должен содержать минимум 6 символов";
            return;
        }
        IsLoading = true;
        try
        {
            var (success, error) = await AuthService.Instance.RegisterAsync(Email, Phone, Password, Name);
            if (success)
            {
                var (loginSuccess, loginError) = await AuthService.Instance.LoginAsync(
                    !string.IsNullOrWhiteSpace(Email) ? Email : Phone!, 
                    Password);
                if (loginSuccess)
                {
                    RegisterSuccess?.Invoke(this, EventArgs.Empty);
                }
                else
                {
                    ErrorMessage = loginError ?? "Ошибка входа после регистрации";
                }
            }
            else
            {
                ErrorMessage = error ?? "Ошибка регистрации";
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