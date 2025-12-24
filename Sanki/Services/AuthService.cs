using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Sanki.Models;
namespace Sanki.Services;
public class AuthService
{
    private static AuthService? _instance;
    public static AuthService Instance => _instance ??= new AuthService();
    private User? _currentUser;
    private readonly List<User> _users = new();
    private readonly Dictionary<string, string> _passwords = new();
    public User? CurrentUser => _currentUser;
    public bool IsAuthenticated => _currentUser != null;
    private AuthService()
    {
        var testUser = new User
        {
            Email = "test@example.com",
            Phone = "+79001234567",
            Name = "Alexei Volkov",
            AvatarUrl = "https://i.pravatar.cc/150?img=12",
            IsEmailVerified = true,
            IsPhoneVerified = true
        };
        _users.Add(testUser);
        _passwords[testUser.Email] = "test123";
    }
    public async Task<(bool Success, string? Error)> RegisterAsync(string email, string? phone, string password, string name)
    {
        await Task.Delay(500);
        if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(phone))
        {
            return (false, "Укажите email или телефон");
        }
        if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
        {
            return (false, "Пароль должен содержать минимум 6 символов");
        }
        if (string.IsNullOrWhiteSpace(name))
        {
            return (false, "Укажите имя");
        }
        if (!string.IsNullOrWhiteSpace(email) && _users.Any(u => u.Email == email))
        {
            return (false, "Пользователь с таким email уже существует");
        }
        if (!string.IsNullOrWhiteSpace(phone) && _users.Any(u => u.Phone == phone))
        {
            return (false, "Пользователь с таким телефоном уже существует");
        }
        var user = new User
        {
            Email = email ?? string.Empty,
            Phone = phone,
            Name = name,
            IsEmailVerified = false,
            IsPhoneVerified = false
        };
        _users.Add(user);
        _passwords[user.Email] = password;
        return (true, null);
    }
    public async Task<(bool Success, string? Error)> LoginAsync(string emailOrPhone, string password)
    {
        await Task.Delay(500);
        if (string.IsNullOrWhiteSpace(emailOrPhone))
        {
            return (false, "Укажите email или телефон");
        }
        if (string.IsNullOrWhiteSpace(password))
        {
            return (false, "Укажите пароль");
        }
        var user = _users.FirstOrDefault(u => 
            u.Email == emailOrPhone || u.Phone == emailOrPhone);
        if (user == null)
        {
            return (false, "Пользователь не найден");
        }
        var storedPassword = _passwords.GetValueOrDefault(user.Email);
        if (storedPassword != password)
        {
            return (false, "Неверный пароль");
        }
        _currentUser = user;
        return (true, null);
    }
    public void Logout()
    {
        _currentUser = null;
    }
    public async Task<bool> SendVerificationCodeAsync(string emailOrPhone)
    {
        await Task.Delay(1000);
        return true;
    }
    public async Task<(bool Success, string? Error)> VerifyCodeAsync(string emailOrPhone, string code)
    {
        await Task.Delay(500);
        if (code == "123456")
        {
            var user = _users.FirstOrDefault(u => 
                u.Email == emailOrPhone || u.Phone == emailOrPhone);
            if (user != null)
            {
                if (user.Email == emailOrPhone)
                    user.IsEmailVerified = true;
                if (user.Phone == emailOrPhone)
                    user.IsPhoneVerified = true;
            }
            return (true, null);
        }
        return (false, "Неверный код");
    }
}