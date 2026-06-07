namespace StaySync.Models;

public class DashboardStats
{
    public int TotalTenants { get; set; }
    public int TotalRooms { get; set; }
    public int OccupiedRooms { get; set; }
    public int AvailableRooms { get; set; }
    public decimal MonthlyIncome { get; set; }
    public int PendingComplaints { get; set; }
}
