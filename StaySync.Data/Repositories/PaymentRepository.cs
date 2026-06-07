using Microsoft.Data.Sqlite;
using StaySync.Models;

namespace StaySync.Data.Repositories;

public class PaymentRepository : IPaymentRepository
{
    private const string SelectColumns = """
        SELECT p.PaymentID,
               p.TenantID,
               p.Amount,
               p.PaymentDate,
               p.Status,
               t.FullName
        FROM Payments p
        INNER JOIN Tenants t ON p.TenantID = t.TenantID
        """;

    public Payment? GetById(int paymentId)
    {
        using var connection = DatabaseContext.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = SelectColumns + " WHERE p.PaymentID = @PaymentID;";
        command.Parameters.AddWithValue("@PaymentID", paymentId);

        using var reader = command.ExecuteReader();
        return reader.Read() ? MapPayment(reader) : null;
    }

    public List<Payment> GetAll()
    {
        using var connection = DatabaseContext.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = SelectColumns + " ORDER BY p.PaymentDate DESC, p.PaymentID DESC;";

        return ReadPayments(command);
    }

    public List<Payment> Search(string searchTerm)
    {
        using var connection = DatabaseContext.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = SelectColumns + """
             WHERE t.FullName LIKE @SearchTerm
                OR p.Status LIKE @SearchTerm
                OR CAST(p.Amount AS TEXT) LIKE @SearchTerm
                OR p.PaymentDate LIKE @SearchTerm
             ORDER BY p.PaymentDate DESC, p.PaymentID DESC;
            """;
        command.Parameters.AddWithValue("@SearchTerm", $"%{searchTerm}%");

        return ReadPayments(command);
    }

    public int Create(Payment payment)
    {
        using var connection = DatabaseContext.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO Payments (TenantID, Amount, PaymentDate, Status)
            VALUES (@TenantID, @Amount, @PaymentDate, @Status);
            SELECT last_insert_rowid();
            """;
        command.Parameters.AddWithValue("@TenantID", payment.TenantID);
        command.Parameters.AddWithValue("@Amount", payment.Amount);
        command.Parameters.AddWithValue("@PaymentDate", payment.PaymentDate.ToString("yyyy-MM-dd"));
        command.Parameters.AddWithValue("@Status", payment.Status.ToString());

        return Convert.ToInt32(command.ExecuteScalar());
    }

    public void Update(Payment payment)
    {
        using var connection = DatabaseContext.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE Payments
            SET TenantID = @TenantID,
                Amount = @Amount,
                PaymentDate = @PaymentDate,
                Status = @Status
            WHERE PaymentID = @PaymentID;
            """;
        command.Parameters.AddWithValue("@PaymentID", payment.PaymentID);
        command.Parameters.AddWithValue("@TenantID", payment.TenantID);
        command.Parameters.AddWithValue("@Amount", payment.Amount);
        command.Parameters.AddWithValue("@PaymentDate", payment.PaymentDate.ToString("yyyy-MM-dd"));
        command.Parameters.AddWithValue("@Status", payment.Status.ToString());
        command.ExecuteNonQuery();
    }

    public void Delete(int paymentId)
    {
        using var connection = DatabaseContext.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Payments WHERE PaymentID = @PaymentID;";
        command.Parameters.AddWithValue("@PaymentID", paymentId);
        command.ExecuteNonQuery();
    }

    private static List<Payment> ReadPayments(SqliteCommand command)
    {
        var payments = new List<Payment>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            payments.Add(MapPayment(reader));
        }

        return payments;
    }

    private static Payment MapPayment(SqliteDataReader reader)
    {
        return new Payment
        {
            PaymentID = reader.GetInt32(0),
            TenantID = reader.GetInt32(1),
            Amount = reader.GetDecimal(2),
            PaymentDate = DateTime.Parse(reader.GetString(3)),
            Status = Enum.Parse<PaymentStatus>(reader.GetString(4)),
            TenantName = reader.GetString(5)
        };
    }
}
