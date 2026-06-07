using Microsoft.Data.Sqlite;
using StaySync.Models;

namespace StaySync.Data.Repositories;

public class RoomRepository : IRoomRepository
{
    public Room? GetById(int roomId)
    {
        using var connection = DatabaseContext.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT RoomID, RoomNumber, Capacity, MonthlyRent, Status
            FROM Rooms
            WHERE RoomID = @RoomID;
            """;
        command.Parameters.AddWithValue("@RoomID", roomId);

        using var reader = command.ExecuteReader();
        return reader.Read() ? MapRoom(reader) : null;
    }

    public Room? GetByRoomNumber(string roomNumber)
    {
        using var connection = DatabaseContext.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT RoomID, RoomNumber, Capacity, MonthlyRent, Status
            FROM Rooms
            WHERE RoomNumber = @RoomNumber;
            """;
        command.Parameters.AddWithValue("@RoomNumber", roomNumber);

        using var reader = command.ExecuteReader();
        return reader.Read() ? MapRoom(reader) : null;
    }

    public List<Room> GetAll()
    {
        using var connection = DatabaseContext.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT RoomID, RoomNumber, Capacity, MonthlyRent, Status
            FROM Rooms
            ORDER BY RoomNumber;
            """;

        return ReadRooms(command);
    }

    public List<Room> Search(string searchTerm)
    {
        using var connection = DatabaseContext.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT RoomID, RoomNumber, Capacity, MonthlyRent, Status
            FROM Rooms
            WHERE RoomNumber LIKE @SearchTerm
               OR Status LIKE @SearchTerm
               OR CAST(Capacity AS TEXT) LIKE @SearchTerm
               OR CAST(MonthlyRent AS TEXT) LIKE @SearchTerm
            ORDER BY RoomNumber;
            """;
        command.Parameters.AddWithValue("@SearchTerm", $"%{searchTerm}%");

        return ReadRooms(command);
    }

    public int Create(Room room)
    {
        using var connection = DatabaseContext.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO Rooms (RoomNumber, Capacity, MonthlyRent, Status)
            VALUES (@RoomNumber, @Capacity, @MonthlyRent, @Status);
            SELECT last_insert_rowid();
            """;
        command.Parameters.AddWithValue("@RoomNumber", room.RoomNumber);
        command.Parameters.AddWithValue("@Capacity", room.Capacity);
        command.Parameters.AddWithValue("@MonthlyRent", room.MonthlyRent);
        command.Parameters.AddWithValue("@Status", room.Status.ToString());

        return Convert.ToInt32(command.ExecuteScalar());
    }

    public void Update(Room room)
    {
        using var connection = DatabaseContext.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE Rooms
            SET RoomNumber = @RoomNumber,
                Capacity = @Capacity,
                MonthlyRent = @MonthlyRent,
                Status = @Status
            WHERE RoomID = @RoomID;
            """;
        command.Parameters.AddWithValue("@RoomID", room.RoomID);
        command.Parameters.AddWithValue("@RoomNumber", room.RoomNumber);
        command.Parameters.AddWithValue("@Capacity", room.Capacity);
        command.Parameters.AddWithValue("@MonthlyRent", room.MonthlyRent);
        command.Parameters.AddWithValue("@Status", room.Status.ToString());
        command.ExecuteNonQuery();
    }

    public void Delete(int roomId)
    {
        using var connection = DatabaseContext.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Rooms WHERE RoomID = @RoomID;";
        command.Parameters.AddWithValue("@RoomID", roomId);
        command.ExecuteNonQuery();
    }

    private static List<Room> ReadRooms(SqliteCommand command)
    {
        var rooms = new List<Room>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            rooms.Add(MapRoom(reader));
        }

        return rooms;
    }

    private static Room MapRoom(SqliteDataReader reader)
    {
        return new Room
        {
            RoomID = reader.GetInt32(0),
            RoomNumber = reader.GetString(1),
            Capacity = reader.GetInt32(2),
            MonthlyRent = reader.GetDecimal(3),
            Status = Enum.Parse<RoomStatus>(reader.GetString(4))
        };
    }
}
