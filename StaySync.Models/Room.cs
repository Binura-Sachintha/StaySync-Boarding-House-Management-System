namespace StaySync.Models;

public class Room
{
    public int RoomID { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public decimal MonthlyRent { get; set; }
    public RoomStatus Status { get; set; }
}
