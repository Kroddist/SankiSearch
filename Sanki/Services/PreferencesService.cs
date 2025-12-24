using System;
using System.IO;
using System.Text.Json;
namespace Sanki.Services;
public class PreferencesService
{
    private static PreferencesService? _instance;
    public static PreferencesService Instance => _instance ??= new PreferencesService();
    private const string PreferencesFileName = "user_preferences.json";
    public bool NotificationsEnabled
    {
        get => Preferences.Get("NotificationsEnabled", true);
        set => Preferences.Set("NotificationsEnabled", value);
    }
    public bool IsDarkTheme
    {
        get => Preferences.Get("IsDarkTheme", false);
        set => Preferences.Set("IsDarkTheme", value);
    }
    private PreferencesService()
    {
    }
}