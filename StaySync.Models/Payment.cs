namespace StaySync.Models;

public class Payment
{
    public int PaymentID { get; set; }
    public int TenantID { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public PaymentStatus Status { get; set; }
    public string? TenantName { get; set; }
}
