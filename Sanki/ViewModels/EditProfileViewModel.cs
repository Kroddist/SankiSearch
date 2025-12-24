using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using Sanki.Models;
using Sanki.Services;
namespace Sanki.ViewModels;
public class EditProfileViewModel : INotifyPropertyChanged
{
    private string _name = string.Empty;
    private string _email = string.Empty;
    private string? _phone;
    private bool _isLoading;
    private string? _errorMessage;
    public string Name
    {
        get => _name;
        set
        {
            if (_name == value) return;
            _name = value;
            OnPropertyChanged();
        }
    }
    public string Email
    {
        get => _email;
        set
        {
            if (_email == value) return;
            _email = value;
            OnPropertyChanged();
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
    public string? UserAvatar => AuthService.Instance.CurrentUser?.AvatarUrl;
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
    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }
    public event EventHandler? SaveSuccess;
    public event EventHandler? Cancel;
    public EditProfileViewModel()
    {
        LoadUserData();
        SaveCommand = new Command(async () => await SaveAsync(), () => !IsLoading);
        CancelCommand = new Command(() => Cancel?.Invoke(this, EventArgs.Empty));
    }
    private void LoadUserData()
    {
        var user = AuthService.Instance.CurrentUser;
        if (user != null)
        {
            Name = user.Name;
            Email = user.Email;
            Phone = user.Phone;
        }
    }
    private async Task SaveAsync()
    {
        if (IsLoading) return;
        ErrorMessage = null;
        if (string.IsNullOrWhiteSpace(Name))
        {
            ErrorMessage = "Имя не может быть пустым";
            return;
        }
        if (Name.Length < 2)
        {
            ErrorMessage = "Имя должно содержать минимум 2 символа";
            return;
        }
        if (!string.IsNullOrWhiteSpace(Email) && !IsValidEmail(Email))
        {
            ErrorMessage = "Некорректный формат email";
            return;
        }
        if (!string.IsNullOrWhiteSpace(Phone) && !IsValidPhone(Phone))
        {
            ErrorMessage = "Некорректный формат телефона";
            return;
        }
        IsLoading = true;
        try
        {
            await Task.Delay(500);
            var user = AuthService.Instance.CurrentUser;
            if (user != null)
            {
                user.Name = Name;
                user.Email = Email;
                user.Phone = Phone;
            }
            SaveSuccess?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка сохранения: {ex.Message}";
            System.Diagnostics.Debug.WriteLine($"Error saving profile: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }
    private bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }
    private bool IsValidPhone(string phone)
    {
        return phone.StartsWith("+") && phone.Length >= 10 && phone.Substring(1).All(char.IsDigit);
    }
    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}