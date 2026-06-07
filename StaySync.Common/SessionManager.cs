using System.Text.Json;
using StaySync.Models;

namespace StaySync.Common;

public static class SessionManager
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    public static User? CurrentUser { get; set; }

    public static void RememberSession(string username)
    {
        var session = new SessionData
        {
            RememberUsername = true,
            Username = username
        };

        string json = JsonSerializer.Serialize(session, JsonOptions);
        File.WriteAllText(AppPaths.GetSessionFilePath(), json);
    }

    public static string? GetRememberedUsername()
    {
        string path = AppPaths.GetSessionFilePath();
        if (!File.Exists(path))
        {
            return null;
        }

        try
        {
            string json = File.ReadAllText(path);
            SessionData? session = JsonSerializer.Deserialize<SessionData>(json, JsonOptions);
            return session is { RememberUsername: true } ? session.Username : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    public static void ClearSession()
    {
        CurrentUser = null;

        string path = AppPaths.GetSessionFilePath();
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }

    private sealed class SessionData
    {
        public bool RememberUsername { get; set; }
        public string Username { get; set; } = string.Empty;
    }
}
