using Microsoft.Data.Sqlite;
using StaySync.Common;

namespace StaySync.Data;

public static class DatabaseContext
{
    public static SqliteConnection CreateConnection()
    {
        var connectionString = $"Data Source={AppPaths.GetDatabasePath()}";
        var connection = new SqliteConnection(connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA foreign_keys = ON;";
        command.ExecuteNonQuery();

        return connection;
    }
}
