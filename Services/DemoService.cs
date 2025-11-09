using Shaunebu.MAUI.PreferenceManager.Abstractions;
using Shaunebu.MAUI.PreferenceManager.Client.Models;
using Shaunebu.MAUI.PreferenceManager.Services;

namespace Shaunebu.MAUI.PreferenceManager.Client.Services;

public class DemoService
{
    private readonly IPreferenceManager _preferenceManager;
    private readonly TypedPreferenceManager<AppSettings> _typedManager;

    public DemoService(IPreferenceManager preferenceManager)
    {
        _preferenceManager = preferenceManager;
        _typedManager = new TypedPreferenceManager<AppSettings>(preferenceManager, "AppSettings");
    }

    // Basic preference operations
    public void DemonstrateBasicOperations()
    {
        // Set various data types
        _preferenceManager.Set("StringValue", "Hello, World!");
        _preferenceManager.Set("IntValue", 42);
        _preferenceManager.Set("BoolValue", true);
        _preferenceManager.Set("DoubleValue", 3.14159);
        _preferenceManager.Set("DateTimeValue", DateTime.Now);
    }

    // Secure storage demonstration
    public void DemonstrateSecureStorage()
    {
        var sensitiveData = new
        {
            ApiKey = "sk-1234567890abcdef",
            Token = "jwt-token-here",
            UserId = "user-123",
            Password = "secret123"
        };

        _preferenceManager.SetSecure("SensitiveData", sensitiveData);
    }

    // Complex object storage
    public void DemonstrateComplexObjects()
    {
        var userProfile = new UserCredentials
        {
            Username = "john_doe",
            Email = "john@example.com",
            CreatedAt = DateTime.Now
        };

        _preferenceManager.Set("UserProfile", userProfile);
    }

    // Typed settings demonstration
    public void DemonstrateTypedSettings()
    {
        var settings = new AppSettings
        {
            Theme = "Dark",
            NotificationsEnabled = false,
            RefreshInterval = 60,
            Language = "Spanish",
            LastUpdated = DateTime.Now
        };

        _typedManager.Save(settings);
    }

    // Migration demonstration
    public void DemonstrateMigration()
    {
        // Set an old key
        _preferenceManager.Set("old_theme_setting", "Blue");

        // Migrate to new key
        _preferenceManager.MigratePreference("old_theme_setting", "new_theme_setting");
    }

    // Observable demonstration
    public IDisposable SubscribeToChanges(Action<string, object, object> onChange)
    {
        return _preferenceManager.PreferenceChanged.Subscribe(args =>
        {
            onChange?.Invoke(args.Key, args.OldValue, args.NewValue);
        });
    }

    // Get all stored preferences for display
    public Dictionary<string, object> GetAllPreferences()
    {
        var allPreferences = new Dictionary<string, object>();

        // Get known keys (in a real app, you'd track your keys)
        var knownKeys = new[] {
        "StringValue", "IntValue", "BoolValue", "DoubleValue",
        "DateTimeValue", "UserProfile", "old_theme_setting", "new_theme_setting"
    };

        foreach (var key in knownKeys)
        {
            if (_preferenceManager.ContainsKey(key))
            {
                try
                {
                    allPreferences[key] = _preferenceManager.Get<object>(key);
                }
                catch (Exception ex)
                {
                    allPreferences[key] = $"Error: {ex.Message}";
                }
            }
        }

        return allPreferences;
    }

    // Get secure data
    public object GetSecureData()
    {
        try
        {
            return _preferenceManager.GetSecure<object>("SensitiveData");
        }
        catch (Exception ex)
        {
            return $"Error: {ex.Message}";
        }
    }

    // Get typed settings
    public AppSettings GetTypedSettings()
    {
        return _typedManager.Load();
    }

    // Check if key exists
    public bool HasKey(string key)
    {
        return _preferenceManager.ContainsKey(key);
    }

    // Remove specific key
    public bool RemoveKey(string key)
    {
        return _preferenceManager.Remove(key);
    }

    // Clear all data
    public void ClearAll()
    {
        _preferenceManager.Clear();
    }
}