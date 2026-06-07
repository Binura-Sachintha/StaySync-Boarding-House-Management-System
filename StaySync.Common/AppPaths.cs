namespace StaySync.Common;

public static class AppPaths
{
    private const string AppFolderName = "StaySync";
    private const string DatabaseFileName = "StaySync.db";
    private const string SessionFileName = "session.json";
    private const string SettingsFileName = "settings.json";

    public static string GetAppDataFolder()
    {
        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            AppFolderName);

        if (!Directory.Exists(folder))
        {
            Directory.CreateDirectory(folder);
        }

        return folder;
    }

    public static string GetDatabasePath()
    {
        return Path.Combine(GetAppDataFolder(), DatabaseFileName);
    }

    public static string GetSessionFilePath()
    {
        return Path.Combine(GetAppDataFolder(), SessionFileName);
    }

    public static string GetSettingsFilePath()
    {
        return Path.Combine(GetAppDataFolder(), SettingsFileName);
    }
}
