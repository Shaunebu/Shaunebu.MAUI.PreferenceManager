using Microsoft.Extensions.Logging;
using Shaunebu.MAUI.PreferenceManager.Client.Services;
using Shaunebu.MAUI.PreferenceManager.Extensions;

namespace Shaunebu.MAUI.PreferenceManager.Client
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif

            // Register Preference Manager with options
            builder.Services.AddPreferenceManager(options =>
            {
                options.SharedName = "PreferenceManagerDemo";
                options.EnableEncryption = true;
                options.EnableCaching = true;
                options.CacheDuration = TimeSpan.FromMinutes(10);
                options.EncryptionKey = "demo-secure-key-12345"; // In production, use secure storage
            });

            // Register DemoService
            builder.Services.AddSingleton<DemoService>();
            builder.Services.AddSingleton<MainPage>();

            return builder.Build();
        }
    }
}
