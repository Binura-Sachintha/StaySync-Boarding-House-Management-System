using Microsoft.Data.Sqlite;
using StaySync.Models;

namespace StaySync.Data.Repositories;

public class ComplaintRepository : IComplaintRepository
{
    private const string SelectColumns = """
        SELECT c.ComplaintID,
               c.TenantID,
               c.Description,
               c.DateSubmitted,
               c.Status,
               t.FullName
        FROM Complaints c
        INNER JOIN Tenants t ON c.TenantID = t.TenantID
        """;

    public Complaint? GetById(int complaintId)
    {
        using var connection = DatabaseContext.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = SelectColumns + " WHERE c.ComplaintID = @ComplaintID;";
        command.Parameters.AddWithValue("@ComplaintID", complaintId);

        using var reader = command.ExecuteReader();
        return reader.Read() ? MapComplaint(reader) : null;
    }

    public List<Complaint> GetAll()
    {
        using var connection = DatabaseContext.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = SelectColumns + " ORDER BY c.DateSubmitted DESC, c.ComplaintID DESC;";

        return ReadComplaints(command);
    }

    public List<Complaint> Search(string searchTerm)
    {
        using var connection = DatabaseContext.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = SelectColumns + """
             WHERE t.FullName LIKE @SearchTerm
                OR c.Description LIKE @SearchTerm
                OR c.Status LIKE @SearchTerm
                OR c.DateSubmitted LIKE @SearchTerm
             ORDER BY c.DateSubmitted DESC, c.ComplaintID DESC;
            """;
        command.Parameters.AddWithValue("@SearchTerm", $"%{searchTerm}%");

        return ReadComplaints(command);
    }

    public int Create(Complaint complaint)
    {
        using var connection = DatabaseContext.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO Complaints (TenantID, Description, DateSubmitted, Status)
            VALUES (@TenantID, @Description, @DateSubmitted, @Status);
            SELECT last_insert_rowid();
            """;
        command.Parameters.AddWithValue("@TenantID", complaint.TenantID);
        command.Parameters.AddWithValue("@Description", complaint.Description);
        command.Parameters.AddWithValue("@DateSubmitted", complaint.DateSubmitted.ToString("yyyy-MM-dd"));
        command.Parameters.AddWithValue("@Status", complaint.Status.ToString());

        return Convert.ToInt32(command.ExecuteScalar());
    }

    public void Update(Complaint complaint)
    {
        using var connection = DatabaseContext.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE Complaints
            SET TenantID = @TenantID,
                Description = @Description,
                DateSubmitted = @DateSubmitted,
                Status = @Status
            WHERE ComplaintID = @ComplaintID;
            """;
        command.Parameters.AddWithValue("@ComplaintID", complaint.ComplaintID);
        command.Parameters.AddWithValue("@TenantID", complaint.TenantID);
        command.Parameters.AddWithValue("@Description", complaint.Description);
        command.Parameters.AddWithValue("@DateSubmitted", complaint.DateSubmitted.ToString("yyyy-MM-dd"));
        command.Parameters.AddWithValue("@Status", complaint.Status.ToString());
        command.ExecuteNonQuery();
    }

    public void Delete(int complaintId)
    {
        using var connection = DatabaseContext.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Complaints WHERE ComplaintID = @ComplaintID;";
        command.Parameters.AddWithValue("@ComplaintID", complaintId);
        command.ExecuteNonQuery();
    }

    private static List<Complaint> ReadComplaints(SqliteCommand command)
    {
        var complaints = new List<Complaint>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            complaints.Add(MapComplaint(reader));
        }

        return complaints;
    }

    private static Complaint MapComplaint(SqliteDataReader reader)
    {
        return new Complaint
        {
            ComplaintID = reader.GetInt32(0),
            TenantID = reader.GetInt32(1),
            Description = reader.GetString(2),
            DateSubmitted = DateTime.Parse(reader.GetString(3)),
            Status = Enum.Parse<ComplaintStatus>(reader.GetString(4)),
            TenantName = reader.GetString(5)
        };
    }
}
