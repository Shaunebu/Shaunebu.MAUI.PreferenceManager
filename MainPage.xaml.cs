using Shaunebu.MAUI.PreferenceManager.Abstractions;
using Shaunebu.MAUI.PreferenceManager.Client.Models;
using Shaunebu.MAUI.PreferenceManager.Client.Services;
using System.Text.Json;

namespace Shaunebu.MAUI.PreferenceManager.Client
{
    public partial class MainPage : ContentPage
    {
        private readonly DemoService _demoService;
        private readonly IPreferenceManager _preferenceManager;
        private IDisposable _changeSubscription;

        public MainPage(DemoService demoService, IPreferenceManager preferenceManager)
        {
            InitializeComponent();
            _demoService = demoService;
            _preferenceManager = preferenceManager;

            // Subscribe to preference changes
            SubscribeToChanges();
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            _changeSubscription?.Dispose();
        }

        private void SubscribeToChanges()
        {
            _changeSubscription = _demoService.SubscribeToChanges((key, oldValue, newValue) =>
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    var oldValStr = oldValue != null ? JsonSerializer.Serialize(oldValue) : "null";
                    var newValStr = newValue != null ? JsonSerializer.Serialize(newValue) : "null";

                    var logEntry = $"[{DateTime.Now:HH:mm:ss}] {key}: {oldValStr} → {newValStr}\n";
                    ChangeLogLabel.Text += logEntry;

                    UpdateStatus($"Preference changed: {key}");
                });
            });
        }

        private void UpdateStatus(string message)
        {
            StatusLabel.Text = $"{DateTime.Now:HH:mm:ss} - {message}";
        }

        private void UpdateResults(string results)
        {
            ResultsLabel.Text = results;
        }

        // Basic Operations
        private void OnBasicOpsClicked(object sender, EventArgs e)
        {
            try
            {
                _demoService.DemonstrateBasicOperations();
                UpdateStatus("Basic operations completed successfully!");
                UpdateResults("Saved: StringValue, IntValue, BoolValue, DoubleValue, DateTimeValue");
            }
            catch (Exception ex)
            {
                UpdateStatus($"Error: {ex.Message}");
            }
        }

        private void OnGetAllClicked(object sender, EventArgs e)
        {
            try
            {
                var prefs = _demoService.GetAllPreferences();
                var result = "Current Preferences:\n\n";

                foreach (var pref in prefs)
                {
                    var valueStr = pref.Value != null ? JsonSerializer.Serialize(pref.Value) : "null";
                    result += $"{pref.Key}: {valueStr}\n";
                }

                UpdateResults(result);
                UpdateStatus("Retrieved all preferences");
            }
            catch (Exception ex)
            {
                UpdateStatus($"Error: {ex.Message}");
            }
        }

        // Secure Storage
        private void OnSecureStorageClicked(object sender, EventArgs e)
        {
            try
            {
                _demoService.DemonstrateSecureStorage();
                UpdateStatus("Secure data saved successfully!");
                UpdateResults("Encrypted sensitive data stored securely");
            }
            catch (Exception ex)
            {
                UpdateStatus($"Error: {ex.Message}");
            }
        }

        private void OnGetSecureClicked(object sender, EventArgs e)
        {
            try
            {
                var secureData = _demoService.GetSecureData();
                var result = $"Secure Data:\n{JsonSerializer.Serialize(secureData, new JsonSerializerOptions { WriteIndented = true })}";
                UpdateResults(result);
                UpdateStatus("Retrieved secure data");
            }
            catch (Exception ex)
            {
                UpdateStatus($"Error: {ex.Message}");
            }
        }

        // Complex Objects
        private void OnComplexObjClicked(object sender, EventArgs e)
        {
            try
            {
                _demoService.DemonstrateComplexObjects();
                UpdateStatus("Complex object saved successfully!");
                UpdateResults("UserProfile object saved with JSON serialization");
            }
            catch (Exception ex)
            {
                UpdateStatus($"Error: {ex.Message}");
            }
        }

        private void OnGetComplexClicked(object sender, EventArgs e)
        {
            try
            {
                if (_preferenceManager.ContainsKey("UserProfile"))
                {
                    var userProfile = _preferenceManager.Get<UserCredentials>("UserProfile");
                    var result = $"User Profile:\n{JsonSerializer.Serialize(userProfile, new JsonSerializerOptions { WriteIndented = true })}";
                    UpdateResults(result);
                    UpdateStatus("Retrieved complex object");
                }
                else
                {
                    UpdateResults("No UserProfile found. Save it first.");
                    UpdateStatus("UserProfile not found");
                }
            }
            catch (Exception ex)
            {
                UpdateStatus($"Error: {ex.Message}");
            }
        }

        // Typed Settings
        private void OnTypedSettingsClicked(object sender, EventArgs e)
        {
            try
            {
                _demoService.DemonstrateTypedSettings();
                UpdateStatus("Typed settings saved successfully!");
                UpdateResults("AppSettings saved using TypedPreferenceManager");
            }
            catch (Exception ex)
            {
                UpdateStatus($"Error: {ex.Message}");
            }
        }

        private void OnGetTypedClicked(object sender, EventArgs e)
        {
            try
            {
                var settings = _demoService.GetTypedSettings();
                var result = $"App Settings:\n{JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true })}";
                UpdateResults(result);
                UpdateStatus("Loaded typed settings");
            }
            catch (Exception ex)
            {
                UpdateStatus($"Error: {ex.Message}");
            }
        }

        // Migration
        private void OnMigrationClicked(object sender, EventArgs e)
        {
            try
            {
                _demoService.DemonstrateMigration();
                UpdateStatus("Migration demo completed!");
                UpdateResults("old_theme_setting migrated to new_theme_setting");
            }
            catch (Exception ex)
            {
                UpdateStatus($"Error: {ex.Message}");
            }
        }

        // Data Management
        private void OnRemoveKeyClicked(object sender, EventArgs e)
        {
            try
            {
                var removed = _preferenceManager.Remove("StringValue");
                if (removed)
                {
                    UpdateStatus("StringValue key removed successfully!");
                    UpdateResults("Removed key: StringValue");
                }
                else
                {
                    UpdateStatus("StringValue key not found");
                    UpdateResults("Key 'StringValue' was not found to remove");
                }
            }
            catch (Exception ex)
            {
                UpdateStatus($"Error: {ex.Message}");
            }
        }

        private void OnClearAllClicked(object sender, EventArgs e)
        {
            try
            {
                _preferenceManager.Clear();
                UpdateStatus("All preferences cleared!");
                UpdateResults("All data has been removed from preferences");
                ChangeLogLabel.Text = "";
            }
            catch (Exception ex)
            {
                UpdateStatus($"Error: {ex.Message}");
            }
        }

        private void OnClearLogClicked(object sender, EventArgs e)
        {
            ChangeLogLabel.Text = "";
            UpdateStatus("Change log cleared");
        }
    }
}
