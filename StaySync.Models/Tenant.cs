namespace StaySync.Models;

public class Tenant
{
    public int TenantID { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string NICPassport { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public int RoomID { get; set; }
    public DateTime RegistrationDate { get; set; }
    public string? RoomNumber { get; set; }
}
