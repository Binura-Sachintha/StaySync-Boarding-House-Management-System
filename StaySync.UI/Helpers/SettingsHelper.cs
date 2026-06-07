using System.Text.Json;
using StaySync.Common;
using StaySync.Models;

namespace StaySync.UI.Helpers;

public static class SettingsHelper
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public static AppSettings Load()
    {
        var path = AppPaths.GetSettingsFilePath();
        if (!File.Exists(path))
        {
            return new AppSettings { Theme = AppTheme.Light };
        }

        try
        {
            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<AppSettings>(json, JsonOptions) ?? new AppSettings { Theme = AppTheme.Light };
        }
        catch (JsonException)
        {
            return new AppSettings { Theme = AppTheme.Light };
        }
    }

    public static void Save(AppSettings settings)
    {
        var json = JsonSerializer.Serialize(settings, JsonOptions);
        File.WriteAllText(AppPaths.GetSettingsFilePath(), json);
    }
}

public class AppSettings
{
    public AppTheme Theme { get; set; } = AppTheme.Light;
}
