namespace StaySync.Models;

public class Complaint
{
    public int ComplaintID { get; set; }
    public int TenantID { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime DateSubmitted { get; set; }
    public ComplaintStatus Status { get; set; }
    public string? TenantName { get; set; }
}
