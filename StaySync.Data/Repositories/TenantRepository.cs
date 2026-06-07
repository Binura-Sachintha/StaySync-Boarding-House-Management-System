using Microsoft.Data.Sqlite;
using StaySync.Models;

namespace StaySync.Data.Repositories;

public class TenantRepository : ITenantRepository
{
    private const string SelectColumns = """
        SELECT t.TenantID,
               t.FullName,
               t.NICPassport,
               t.Phone,
               t.Address,
               t.RoomID,
               t.RegistrationDate,
               r.RoomNumber
        FROM Tenants t
        INNER JOIN Rooms r ON t.RoomID = r.RoomID
        """;

    public Tenant? GetById(int tenantId)
    {
        using var connection = DatabaseContext.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = SelectColumns + " WHERE t.TenantID = @TenantID;";
        command.Parameters.AddWithValue("@TenantID", tenantId);

        using var reader = command.ExecuteReader();
        return reader.Read() ? MapTenant(reader) : null;
    }

    public List<Tenant> GetAll()
    {
        using var connection = DatabaseContext.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = SelectColumns + " ORDER BY t.FullName;";

        return ReadTenants(command);
    }

    public List<Tenant> Search(string searchTerm)
    {
        using var connection = DatabaseContext.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = SelectColumns + """
             WHERE t.FullName LIKE @SearchTerm
                OR t.NICPassport LIKE @SearchTerm
                OR t.Phone LIKE @SearchTerm
                OR t.Address LIKE @SearchTerm
                OR r.RoomNumber LIKE @SearchTerm
             ORDER BY t.FullName;
            """;
        command.Parameters.AddWithValue("@SearchTerm", $"%{searchTerm}%");

        return ReadTenants(command);
    }

    public int Create(Tenant tenant)
    {
        using var connection = DatabaseContext.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO Tenants (FullName, NICPassport, Phone, Address, RoomID, RegistrationDate)
            VALUES (@FullName, @NICPassport, @Phone, @Address, @RoomID, @RegistrationDate);
            SELECT last_insert_rowid();
            """;
        command.Parameters.AddWithValue("@FullName", tenant.FullName);
        command.Parameters.AddWithValue("@NICPassport", tenant.NICPassport);
        command.Parameters.AddWithValue("@Phone", tenant.Phone);
        command.Parameters.AddWithValue("@Address", tenant.Address);
        command.Parameters.AddWithValue("@RoomID", tenant.RoomID);
        command.Parameters.AddWithValue("@RegistrationDate", tenant.RegistrationDate.ToString("yyyy-MM-dd"));

        return Convert.ToInt32(command.ExecuteScalar());
    }

    public void Update(Tenant tenant)
    {
        using var connection = DatabaseContext.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE Tenants
            SET FullName = @FullName,
                NICPassport = @NICPassport,
                Phone = @Phone,
                Address = @Address,
                RoomID = @RoomID,
                RegistrationDate = @RegistrationDate
            WHERE TenantID = @TenantID;
            """;
        command.Parameters.AddWithValue("@TenantID", tenant.TenantID);
        command.Parameters.AddWithValue("@FullName", tenant.FullName);
        command.Parameters.AddWithValue("@NICPassport", tenant.NICPassport);
        command.Parameters.AddWithValue("@Phone", tenant.Phone);
        command.Parameters.AddWithValue("@Address", tenant.Address);
        command.Parameters.AddWithValue("@RoomID", tenant.RoomID);
        command.Parameters.AddWithValue("@RegistrationDate", tenant.RegistrationDate.ToString("yyyy-MM-dd"));
        command.ExecuteNonQuery();
    }

    public void Delete(int tenantId)
    {
        using var connection = DatabaseContext.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Tenants WHERE TenantID = @TenantID;";
        command.Parameters.AddWithValue("@TenantID", tenantId);
        command.ExecuteNonQuery();
    }

    public bool NicExists(string nicPassport, int? excludeTenantId = null)
    {
        using var connection = DatabaseContext.CreateConnection();
        using var command = connection.CreateCommand();

        if (excludeTenantId.HasValue)
        {
            command.CommandText = """
                SELECT COUNT(1)
                FROM Tenants
                WHERE NICPassport = @NICPassport AND TenantID <> @ExcludeTenantID;
                """;
            command.Parameters.AddWithValue("@ExcludeTenantID", excludeTenantId.Value);
        }
        else
        {
            command.CommandText = """
                SELECT COUNT(1)
                FROM Tenants
                WHERE NICPassport = @NICPassport;
                """;
        }

        command.Parameters.AddWithValue("@NICPassport", nicPassport);
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    private static List<Tenant> ReadTenants(SqliteCommand command)
    {
        var tenants = new List<Tenant>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            tenants.Add(MapTenant(reader));
        }

        return tenants;
    }

    private static Tenant MapTenant(SqliteDataReader reader)
    {
        return new Tenant
        {
            TenantID = reader.GetInt32(0),
            FullName = reader.GetString(1),
            NICPassport = reader.GetString(2),
            Phone = reader.GetString(3),
            Address = reader.GetString(4),
            RoomID = reader.GetInt32(5),
            RegistrationDate = DateTime.Parse(reader.GetString(6)),
            RoomNumber = reader.GetString(7)
        };
    }
}
