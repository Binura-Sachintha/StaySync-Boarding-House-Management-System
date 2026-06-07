using Microsoft.Data.Sqlite;
using StaySync.Common;
using StaySync.Models;

namespace StaySync.Data;

public static class DatabaseInitializer
{
    public static void Initialize()
    {
        AppPaths.GetAppDataFolder();

        var databasePath = AppPaths.GetDatabasePath();
        var isNewDatabase = !File.Exists(databasePath);

        using var connection = DatabaseContext.CreateConnection();
        CreateTables(connection);

        if (isNewDatabase || !HasSeedData(connection))
        {
            SeedData(connection);
        }
    }

    private static void CreateTables(SqliteConnection connection)
    {
        using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS Users (
                UserID INTEGER PRIMARY KEY AUTOINCREMENT,
                Username TEXT NOT NULL UNIQUE,
                PasswordHash TEXT NOT NULL,
                Role TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS Rooms (
                RoomID INTEGER PRIMARY KEY AUTOINCREMENT,
                RoomNumber TEXT NOT NULL UNIQUE,
                Capacity INTEGER NOT NULL CHECK (Capacity > 0),
                MonthlyRent REAL NOT NULL CHECK (MonthlyRent >= 0),
                Status TEXT NOT NULL CHECK (Status IN ('Available', 'Occupied'))
            );

            CREATE TABLE IF NOT EXISTS Tenants (
                TenantID INTEGER PRIMARY KEY AUTOINCREMENT,
                FullName TEXT NOT NULL,
                NICPassport TEXT NOT NULL UNIQUE,
                Phone TEXT NOT NULL,
                Address TEXT NOT NULL,
                RoomID INTEGER NOT NULL,
                RegistrationDate TEXT NOT NULL,
                FOREIGN KEY (RoomID) REFERENCES Rooms (RoomID) ON DELETE RESTRICT
            );

            CREATE TABLE IF NOT EXISTS Payments (
                PaymentID INTEGER PRIMARY KEY AUTOINCREMENT,
                TenantID INTEGER NOT NULL,
                Amount REAL NOT NULL CHECK (Amount > 0),
                PaymentDate TEXT NOT NULL,
                Status TEXT NOT NULL CHECK (Status IN ('Paid', 'Pending')),
                FOREIGN KEY (TenantID) REFERENCES Tenants (TenantID) ON DELETE CASCADE
            );

            CREATE TABLE IF NOT EXISTS Complaints (
                ComplaintID INTEGER PRIMARY KEY AUTOINCREMENT,
                TenantID INTEGER NOT NULL,
                Description TEXT NOT NULL,
                DateSubmitted TEXT NOT NULL,
                Status TEXT NOT NULL CHECK (Status IN ('Pending', 'InProgress', 'Resolved')),
                FOREIGN KEY (TenantID) REFERENCES Tenants (TenantID) ON DELETE CASCADE
            );
            """;
        command.ExecuteNonQuery();
    }

    private static bool HasSeedData(SqliteConnection connection)
    {
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(1) FROM Users;";
        var count = Convert.ToInt32(command.ExecuteScalar());
        return count > 0;
    }

    private static void SeedData(SqliteConnection connection)
    {
        using var transaction = connection.BeginTransaction();

        try
        {
            SeedAdminUser(connection, transaction);
            SeedRooms(connection, transaction);
            SeedTenants(connection, transaction);
            SeedPayments(connection, transaction);
            SeedComplaints(connection, transaction);
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    private static void SeedAdminUser(SqliteConnection connection, SqliteTransaction transaction)
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            INSERT INTO Users (Username, PasswordHash, Role)
            VALUES (@Username, @PasswordHash, @Role);
            """;
        command.Parameters.AddWithValue("@Username", AppConstants.DefaultAdminUsername);
        command.Parameters.AddWithValue("@PasswordHash", PasswordHasher.HashPassword(AppConstants.DefaultAdminPassword));
        command.Parameters.AddWithValue("@Role", "Admin");
        command.ExecuteNonQuery();
    }

    private static void SeedRooms(SqliteConnection connection, SqliteTransaction transaction)
    {
        var rooms = new[]
        {
            new { RoomNumber = "101", Capacity = 2, MonthlyRent = 15000m, Status = RoomStatus.Available },
            new { RoomNumber = "102", Capacity = 1, MonthlyRent = 12000m, Status = RoomStatus.Occupied },
            new { RoomNumber = "103", Capacity = 2, MonthlyRent = 14000m, Status = RoomStatus.Occupied },
            new { RoomNumber = "104", Capacity = 1, MonthlyRent = 11000m, Status = RoomStatus.Occupied },
            new { RoomNumber = "105", Capacity = 2, MonthlyRent = 16000m, Status = RoomStatus.Occupied },
            new { RoomNumber = "106", Capacity = 1, MonthlyRent = 10000m, Status = RoomStatus.Available }
        };

        foreach (var room in rooms)
        {
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = """
                INSERT INTO Rooms (RoomNumber, Capacity, MonthlyRent, Status)
                VALUES (@RoomNumber, @Capacity, @MonthlyRent, @Status);
                """;
            command.Parameters.AddWithValue("@RoomNumber", room.RoomNumber);
            command.Parameters.AddWithValue("@Capacity", room.Capacity);
            command.Parameters.AddWithValue("@MonthlyRent", room.MonthlyRent);
            command.Parameters.AddWithValue("@Status", room.Status.ToString());
            command.ExecuteNonQuery();
        }
    }

    private static void SeedTenants(SqliteConnection connection, SqliteTransaction transaction)
    {
        var tenants = new[]
        {
            new { FullName = "John Doe", NICPassport = "730393121V", Phone = "0701769077", Address = "123 Main Street, Colombo", RoomNumber = "102", RegistrationDate = new DateTime(2025, 1, 15) },
            new { FullName = "Jane Smith", NICPassport = "200421204538", Phone = "0712345678", Address = "456 Oak Avenue, Kandy", RoomNumber = "103", RegistrationDate = new DateTime(2025, 2, 10) },
            new { FullName = "Kamal Perera", NICPassport = "850123456V", Phone = "0771234567", Address = "789 Galle Road, Galle", RoomNumber = "104", RegistrationDate = new DateTime(2025, 3, 5) },
            new { FullName = "Nimal Silva", NICPassport = "920987654X", Phone = "0765432189", Address = "321 Kandy Road, Matale", RoomNumber = "105", RegistrationDate = new DateTime(2025, 4, 20) }
        };

        foreach (var tenant in tenants)
        {
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = """
                INSERT INTO Tenants (FullName, NICPassport, Phone, Address, RoomID, RegistrationDate)
                SELECT @FullName, @NICPassport, @Phone, @Address, RoomID, @RegistrationDate
                FROM Rooms
                WHERE RoomNumber = @RoomNumber;
                """;
            command.Parameters.AddWithValue("@FullName", tenant.FullName);
            command.Parameters.AddWithValue("@NICPassport", tenant.NICPassport);
            command.Parameters.AddWithValue("@Phone", tenant.Phone);
            command.Parameters.AddWithValue("@Address", tenant.Address);
            command.Parameters.AddWithValue("@RoomNumber", tenant.RoomNumber);
            command.Parameters.AddWithValue("@RegistrationDate", tenant.RegistrationDate.ToString("yyyy-MM-dd"));
            command.ExecuteNonQuery();
        }
    }

    private static void SeedPayments(SqliteConnection connection, SqliteTransaction transaction)
    {
        var currentMonth = DateTime.Today;
        var previousMonth = currentMonth.AddMonths(-1);

        var payments = new[]
        {
            new { TenantName = "John Doe", Amount = 12000m, PaymentDate = new DateTime(currentMonth.Year, currentMonth.Month, 5), Status = PaymentStatus.Paid },
            new { TenantName = "Jane Smith", Amount = 14000m, PaymentDate = new DateTime(currentMonth.Year, currentMonth.Month, 8), Status = PaymentStatus.Paid },
            new { TenantName = "Kamal Perera", Amount = 11000m, PaymentDate = new DateTime(previousMonth.Year, previousMonth.Month, 12), Status = PaymentStatus.Paid },
            new { TenantName = "Nimal Silva", Amount = 16000m, PaymentDate = new DateTime(currentMonth.Year, currentMonth.Month, 1), Status = PaymentStatus.Pending },
            new { TenantName = "John Doe", Amount = 12000m, PaymentDate = new DateTime(previousMonth.Year, previousMonth.Month, 5), Status = PaymentStatus.Paid },
            new { TenantName = "Jane Smith", Amount = 14000m, PaymentDate = new DateTime(previousMonth.Year, previousMonth.Month, 10), Status = PaymentStatus.Pending }
        };

        foreach (var payment in payments)
        {
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = """
                INSERT INTO Payments (TenantID, Amount, PaymentDate, Status)
                SELECT TenantID, @Amount, @PaymentDate, @Status
                FROM Tenants
                WHERE FullName = @TenantName;
                """;
            command.Parameters.AddWithValue("@TenantName", payment.TenantName);
            command.Parameters.AddWithValue("@Amount", payment.Amount);
            command.Parameters.AddWithValue("@PaymentDate", payment.PaymentDate.ToString("yyyy-MM-dd"));
            command.Parameters.AddWithValue("@Status", payment.Status.ToString());
            command.ExecuteNonQuery();
        }
    }

    private static void SeedComplaints(SqliteConnection connection, SqliteTransaction transaction)
    {
        var complaints = new[]
        {
            new { TenantName = "John Doe", Description = "Leaky faucet in the bathroom.", DateSubmitted = new DateTime(2025, 5, 2), Status = ComplaintStatus.Pending },
            new { TenantName = "Jane Smith", Description = "Broken window latch needs repair.", DateSubmitted = new DateTime(2025, 5, 18), Status = ComplaintStatus.InProgress },
            new { TenantName = "Kamal Perera", Description = "No hot water in the morning.", DateSubmitted = new DateTime(2025, 4, 25), Status = ComplaintStatus.Resolved },
            new { TenantName = "Nimal Silva", Description = "Excessive noise from adjacent room at night.", DateSubmitted = new DateTime(2025, 6, 1), Status = ComplaintStatus.Pending }
        };

        foreach (var complaint in complaints)
        {
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = """
                INSERT INTO Complaints (TenantID, Description, DateSubmitted, Status)
                SELECT TenantID, @Description, @DateSubmitted, @Status
                FROM Tenants
                WHERE FullName = @TenantName;
                """;
            command.Parameters.AddWithValue("@TenantName", complaint.TenantName);
            command.Parameters.AddWithValue("@Description", complaint.Description);
            command.Parameters.AddWithValue("@DateSubmitted", complaint.DateSubmitted.ToString("yyyy-MM-dd"));
            command.Parameters.AddWithValue("@Status", complaint.Status.ToString());
            command.ExecuteNonQuery();
        }
    }
}
