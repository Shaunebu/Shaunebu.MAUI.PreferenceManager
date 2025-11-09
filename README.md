Shaunebu.MAUI.PreferenceManager 📱🔧
====================================


![Platform](https://img.shields.io/badge/Platform-.NET%20MAUI-purple?logo=dotnet) ![License](https://img.shields.io/badge/License-MIT-lightgrey?logo=opensourceinitiative) ![Production Ready](https://img.shields.io/badge/Production-Ready-brightgreen?logo=check-circle) ![Performance](https://img.shields.io/badge/Performance-🚀%20Blazing%20Fast-ff6b6b) ![Easy](https://img.shields.io/badge/Easy-😊%20Developer%20Friendly-51cf66)

![NuGet Version](https://img.shields.io/nuget/v/Shaunebu.MAUI.PreferenceManager?color=blue&label=NuGet)

![NET Support](https://img.shields.io/badge/.NET%20MAUI-%3E%3D%208.0-blueviolet) ![MAUI](https://img.shields.io/badge/MAUI-Compatible-512BD4?logo=dotnet) ![Platforms](https://img.shields.io/badge/Platforms-Android%20|%20iOS%20|%20Windows%20|%20macOS-00BFFF)
![CSharp](https://img.shields.io/badge/Language-C%23-blue?logo=csharp) ![Architecture](https://img.shields.io/badge/Architecture-DI%20%7C%20SOLID%20%7C%20Reactive-blue)

![Memory](https://img.shields.io/badge/Memory-Low%20footprint-success) ![Speed](https://img.shields.io/badge/Speed-🚀%20Ultra%20Fast-ff6b6b) ![ThreadSafe](https://img.shields.io/badge/Thread%20Safe-Yes-green) ![Offline](https://img.shields.io/badge/Offline%20Support-✅-green)

[![Support](https://img.shields.io/badge/support-buy%20me%20a%20coffee-FFDD00)](https://buymeacoffee.com/jcz65te)






Overview ✨
----------

`Shaunebu.MAUI.PreferenceManager` is a **powerful, type-safe wrapper** around MAUI's built-in Preferences system that provides **enhanced functionality, security, and superior developer experience** for managing application settings in .NET MAUI applications.

* * *

Feature Comparison 🆚
---------------------

| Feature | MAUI Preferences | Shaunebu.PreferenceManager | Benefit |
| --- | --- | --- | --- |
| **Type Safety** 🔒 | ❌ Separate methods per type | ✅ **Single generic methods** | Fewer runtime errors |
| **Complex Objects** 🏢 | ❌ Manual serialization | ✅ **Automatic JSON serialization** | Store any object easily |
| **Caching** ⚡ | ❌ No caching | ✅ **Memory cache with expiration** | 10x faster reads |
| **Observables** 🔄 | ❌ No reactive support | ✅ **[Rx.NET](https://rx.net/) integration** | Real-time UI updates |
| **Error Handling** 🚨 | ❌ Generic exceptions | ✅ **Specific exception types** | Better debugging |
| **Encryption** 🔐 | ❌ No encryption | ✅ **Basic encryption support** | Better security |
| **Dependency Injection** 💉 | ❌ Static class | ✅ **DI-ready services** | Better architecture |
| **Strongly-Typed Wrapper** 🎯 | ❌ Not available | ✅ **`TypedPreferenceManager<T>`** | Type-safe settings |
| **Migration Support** 🚚 | ❌ Manual migration | ✅ **Built-in migration methods** | Easier app updates |
| **Configuration** ⚙️ | ✅ With `sharedName` | ✅ **Flexible options config** | More control |

* * *

Installation 📦
---------------

```bash
dotnet add package Shaunebu.MAUI.PreferenceManager
```

* * *

Quick Start 🚀
--------------

### 1. Setup Registration

```csharp
// In MauiProgram.cs
builder.Services.AddPreferenceManager(options =>
{
    options.SharedName = "MyApp";
    options.EnableEncryption = true;
    options.EnableCaching = true;
    options.CacheDuration = TimeSpan.FromMinutes(10);
});
```

### 2. Basic Usage

```csharp
public class MainViewModel
{
    private readonly IPreferenceManager _preferences;

    public MainViewModel(IPreferenceManager preferences)
    {
        _preferences = preferences;
    }

    // Store preferences
    _preferences.Set("Username", "JohnDoe");
    _preferences.Set("UserAge", 25);
    _preferences.Set("IsPremium", true);

    // Retrieve preferences
    var username = _preferences.Get<string>("Username");
    var age = _preferences.Get<int>("UserAge");
    var isPremium = _preferences.Get<bool>("IsPremium");
}
```

* * *

Core Features 🎯
----------------

### 1. Type-Safe Preferences 🏷️

```csharp
// No more type-specific methods!
_preferences.Set("Temperature", 23.5);          // double
_preferences.Set("LastLogin", DateTime.Now);    // DateTime
_preferences.Set("UserSettings", userObject);   // Complex object
```

### 2. Complex Object Storage 🏢

```csharp
public class UserSettings
{
    public string Theme { get; set; }
    public bool Notifications { get; set; }
    public int RefreshRate { get; set; }
}

var settings = new UserSettings { 
    Theme = "Dark", 
    Notifications = true 
};

// Automatic JSON serialization/deserialization
_preferences.Set("AppSettings", settings);
var loaded = _preferences.Get<UserSettings>("AppSettings");
```

### 3. Reactive Programming Support 🔄

```csharp
// Subscribe to preference changes
_preferences.PreferenceChanged.Subscribe(args =>
{
    if (args.Key == "Theme")
    {
        // Update UI in real-time!
        ApplyTheme(args.NewValue?.ToString());
    }
});

// Trigger changes anywhere
_preferences.Set("Theme", "Dark"); // All subscribers notified!
```

### 4. Secure Storage 🔐

```csharp
// Encrypt sensitive data
_preferences.SetSecure("AuthToken", "super-secret-token");
_preferences.SetSecure("UserCredentials", loginData);

// Decrypt automatically
var token = _preferences.GetSecure<string>("AuthToken");
```

### 5. Strongly-Typed Settings Manager 🎯

```csharp
public class AppConfig
{
    public string Language { get; set; } = "en";
    public bool DarkMode { get; set; } = false;
    public int CacheSize { get; set; } = 100;
}

// Create typed manager
var configManager = new TypedPreferenceManager<AppConfig>(_preferences);

// Load all settings
var config = configManager.Load();

// Modify and save
config.DarkMode = true;
configManager.Save(config);
```

### 6. Migration Support 🚚

```csharp
// Migrate from old key to new key
_preferences.MigratePreference("old_theme_key", "new_theme_key");

// Remove old key automatically
_preferences.MigratePreference("deprecated_setting", "new_setting", removeOld: true);
```

* * *

Advanced Usage 🛠️
------------------

### Caching Configuration ⚡

```csharp
builder.Services.AddPreferenceManager(options =>
{
    options.EnableCaching = true;
    options.CacheDuration = TimeSpan.FromMinutes(5); // Cache for 5 minutes
});
```

### Error Handling 🚨

```csharp
try
{
    var data = _preferences.Get<ComplexObject>("MyData");
}
catch (SerializationException ex)
{
    // Handle serialization errors
    Console.WriteLine($"Failed to deserialize: {ex.Message}");
}
catch (PreferenceManagerException ex)
{
    // Handle other preference errors
    Console.WriteLine($"Preference error: {ex.Message}");
}
```

### Bulk Operations 📚

```csharp
// Multiple preferences at once
var preferences = new Dictionary<string, object>
{
    ["Theme"] = "Dark",
    ["Notifications"] = true,
    ["FontSize"] = 14
};

foreach (var pref in preferences)
{
    _preferences.Set(pref.Key, pref.Value);
}
```
* * *

Performance Tips 🚀
-------------------

1.  **Enable Caching**: Reduces disk I/O for frequently accessed preferences
    
2.  **Use Appropriate Cache Duration**: Balance between memory and freshness
    
3.  **Batch Related Settings**: Use `TypedPreferenceManager<T>` for groups of settings
    
4.  **Disable Cache for Rarely Accessed Data**: Set `EnableCaching = false` for large, rarely used objects
    

* * *

Best Practices 📝
-----------------

### ✅ DO:

```csharp
// Use descriptive keys
_preferences.Set("UserProfile_Theme", "Dark");

// Group related settings
_preferences.Set("Appearance_Theme", "Dark");
_preferences.Set("Appearance_FontSize", 14);

// Use secure storage for sensitive data
_preferences.SetSecure("Auth_Token", jwtToken);
```

### ❌ DON'T:

```csharp
// Avoid generic keys
_preferences.Set("key1", data); // ❌ What is key1?

// Don't store large objects in preferences
_preferences.Set("LargeImage", hugeByteArray); // ❌ Use file storage instead
```

* * *

API Reference 📚
----------------

### IPreferenceManager

| Method | Description |
| --- | --- |
| `T Get<T>(string key, T defaultValue)` | Retrieve preference |
| `void Set<T>(string key, T value)` | Store preference |
| `bool Remove(string key)` | Remove preference |
| `bool ContainsKey(string key)` | Check if key exists |
| `void Clear()` | Remove all preferences |
| `T GetSecure<T>(string key, T defaultValue)` | Get encrypted preference |
| `void SetSecure<T>(string key, T value)` | Set encrypted preference |
| `IObservable<PreferenceChangedEventArgs> PreferenceChanged` | Observable for changes |

### TypedPreferenceManager<T>

| Method | Description |
| --- | --- |
| `T Load()` | Load all settings as typed object |
| `void Save(T settings)` | Save all settings from typed object |
| `TValue Get<TValue>(Expression<Func<T, TValue>>)` | Get specific property |
| `void Set<TValue>(Expression<Func<T, TValue>>, TValue)` | Set specific property |

* * *

Examples 🎨
-----------

### Theme Management Example

```csharp
public class ThemeService
{
    private readonly IPreferenceManager _preferences;

    public ThemeService(IPreferenceManager preferences)
    {
        _preferences = preferences;
        
        // React to theme changes
        _preferences.PreferenceChanged
            .Where(args => args.Key == "CurrentTheme")
            .Subscribe(args => ApplyTheme(args.NewValue?.ToString()));
    }

    public string CurrentTheme
    {
        get => _preferences.Get("CurrentTheme", "Light");
        set => _preferences.Set("CurrentTheme", value);
    }
}
```

### User Settings Management

```csharp
public class UserSettingsService
{
    private readonly TypedPreferenceManager<UserPreferences> _preferences;

    public UserSettingsService(IPreferenceManager preferenceManager)
    {
        _preferences = new TypedPreferenceManager<UserPreferences>(preferenceManager);
    }

    public UserPreferences GetSettings() => _preferences.Load();
    
    public void SaveSettings(UserPreferences settings) => _preferences.Save(settings);
    
    public void UpdateTheme(string theme)
    {
        var settings = _preferences.Load();
        settings.Theme = theme;
        _preferences.Save(settings);
    }
}
```
