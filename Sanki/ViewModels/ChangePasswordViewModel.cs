using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using Sanki.Services;
namespace Sanki.ViewModels;
public class ChangePasswordViewModel : INotifyPropertyChanged
{
    private string _currentPassword = string.Empty;
    private string _newPassword = string.Empty;
    private string _confirmPassword = string.Empty;
    private bool _isLoading;
    private string? _errorMessage;
    private bool _isSuccess;
    public string CurrentPassword
    {
        get => _currentPassword;
        set
        {
            if (_currentPassword == value) return;
            _currentPassword = value;
            OnPropertyChanged();
            ClearError();
        }
    }
    public string NewPassword
    {
        get => _newPassword;
        set
        {
            if (_newPassword == value) return;
            _newPassword = value;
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
    public bool IsSuccess
    {
        get => _isSuccess;
        set
        {
            if (_isSuccess == value) return;
            _isSuccess = value;
            OnPropertyChanged();
        }
    }
    public ICommand ChangePasswordCommand { get; }
    public event EventHandler? PasswordChanged;
    public ChangePasswordViewModel()
    {
        ChangePasswordCommand = new Command(async () => await ChangePasswordAsync(), () => !IsLoading);
    }
    private async Task ChangePasswordAsync()
    {
        if (IsLoading) return;
        ErrorMessage = null;
        IsSuccess = false;
        if (string.IsNullOrWhiteSpace(CurrentPassword))
        {
            ErrorMessage = "Введите текущий пароль";
            return;
        }
        if (string.IsNullOrWhiteSpace(NewPassword))
        {
            ErrorMessage = "Введите новый пароль";
            return;
        }
        if (NewPassword.Length < 6)
        {
            ErrorMessage = "Новый пароль должен содержать минимум 6 символов";
            return;
        }
        if (NewPassword != ConfirmPassword)
        {
            ErrorMessage = "Пароли не совпадают";
            return;
        }
        IsLoading = true;
        try
        {
            await Task.Delay(800);
            var user = AuthService.Instance.CurrentUser;
            if (user == null)
            {
                ErrorMessage = "Пользователь не найден";
                return;
            }
            if (CurrentPassword == "wrong")
            {
                ErrorMessage = "Неверный текущий пароль";
                return;
            }
            IsSuccess = true;
            PasswordChanged?.Invoke(this, EventArgs.Empty);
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