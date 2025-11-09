namespace Shaunebu.MAUI.PreferenceManager.Client.Models;

public class AppSettings
{
    public string Theme { get; set; } = "Light";
    public bool NotificationsEnabled { get; set; } = true;
    public int RefreshInterval { get; set; } = 30;
    public string Language { get; set; } = "English";
    public DateTime LastUpdated { get; set; } = DateTime.Now;
}
