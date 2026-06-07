using Microsoft.Data.Sqlite;
using StaySync.Models;

namespace StaySync.Data.Repositories;

public class UserRepository : IUserRepository
{
    public User? GetById(int userId)
    {
        using var connection = DatabaseContext.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT UserID, Username, PasswordHash, Role
            FROM Users
            WHERE UserID = @UserID;
            """;
        command.Parameters.AddWithValue("@UserID", userId);

        using var reader = command.ExecuteReader();
        return reader.Read() ? MapUser(reader) : null;
    }

    public User? GetByUsername(string username)
    {
        using var connection = DatabaseContext.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT UserID, Username, PasswordHash, Role
            FROM Users
            WHERE Username = @Username;
            """;
        command.Parameters.AddWithValue("@Username", username);

        using var reader = command.ExecuteReader();
        return reader.Read() ? MapUser(reader) : null;
    }

    public List<User> GetAll()
    {
        using var connection = DatabaseContext.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT UserID, Username, PasswordHash, Role
            FROM Users
            ORDER BY Username;
            """;

        return ReadUsers(command);
    }

    public List<User> Search(string searchTerm)
    {
        using var connection = DatabaseContext.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT UserID, Username, PasswordHash, Role
            FROM Users
            WHERE Username LIKE @SearchTerm OR Role LIKE @SearchTerm
            ORDER BY Username;
            """;
        command.Parameters.AddWithValue("@SearchTerm", $"%{searchTerm}%");

        return ReadUsers(command);
    }

    public int Create(User user)
    {
        using var connection = DatabaseContext.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO Users (Username, PasswordHash, Role)
            VALUES (@Username, @PasswordHash, @Role);
            SELECT last_insert_rowid();
            """;
        command.Parameters.AddWithValue("@Username", user.Username);
        command.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
        command.Parameters.AddWithValue("@Role", user.Role);

        return Convert.ToInt32(command.ExecuteScalar());
    }

    public void Update(User user)
    {
        using var connection = DatabaseContext.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE Users
            SET Username = @Username,
                PasswordHash = @PasswordHash,
                Role = @Role
            WHERE UserID = @UserID;
            """;
        command.Parameters.AddWithValue("@UserID", user.UserID);
        command.Parameters.AddWithValue("@Username", user.Username);
        command.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
        command.Parameters.AddWithValue("@Role", user.Role);
        command.ExecuteNonQuery();
    }

    public void Delete(int userId)
    {
        using var connection = DatabaseContext.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Users WHERE UserID = @UserID;";
        command.Parameters.AddWithValue("@UserID", userId);
        command.ExecuteNonQuery();
    }

    public bool UsernameExists(string username, int? excludeUserId = null)
    {
        using var connection = DatabaseContext.CreateConnection();
        using var command = connection.CreateCommand();

        if (excludeUserId.HasValue)
        {
            command.CommandText = """
                SELECT COUNT(1)
                FROM Users
                WHERE Username = @Username AND UserID <> @ExcludeUserID;
                """;
            command.Parameters.AddWithValue("@ExcludeUserID", excludeUserId.Value);
        }
        else
        {
            command.CommandText = """
                SELECT COUNT(1)
                FROM Users
                WHERE Username = @Username;
                """;
        }

        command.Parameters.AddWithValue("@Username", username);
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    private static List<User> ReadUsers(SqliteCommand command)
    {
        var users = new List<User>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            users.Add(MapUser(reader));
        }

        return users;
    }

    private static User MapUser(SqliteDataReader reader)
    {
        return new User
        {
            UserID = reader.GetInt32(0),
            Username = reader.GetString(1),
            PasswordHash = reader.GetString(2),
            Role = reader.GetString(3)
        };
    }
}
