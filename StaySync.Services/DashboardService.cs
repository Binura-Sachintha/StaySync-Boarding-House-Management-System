using StaySync.Data.Repositories;
using StaySync.Models;

namespace StaySync.Services;

public class DashboardService
{
    private const int MonthlyIncomeMonths = 6;

    private readonly ITenantRepository _tenantRepository;
    private readonly IRoomRepository _roomRepository;
    private readonly IPaymentRepository _paymentRepository;
    private readonly IComplaintRepository _complaintRepository;

    public DashboardService(
        ITenantRepository tenantRepository,
        IRoomRepository roomRepository,
        IPaymentRepository paymentRepository,
        IComplaintRepository complaintRepository)
    {
        _tenantRepository = tenantRepository;
        _roomRepository = roomRepository;
        _paymentRepository = paymentRepository;
        _complaintRepository = complaintRepository;
    }

    public DashboardStats GetDashboardStats()
    {
        var monthlyIncomeData = GetMonthlyIncomeData();
        var currentMonthLabel = GetCurrentMonthLabel();
        var monthlyIncome = monthlyIncomeData
            .FirstOrDefault(point => point.MonthLabel == currentMonthLabel)?.Amount ?? 0m;

        var rooms = _roomRepository.GetAll();

        return new DashboardStats
        {
            TotalTenants = _tenantRepository.GetAll().Count,
            TotalRooms = rooms.Count,
            OccupiedRooms = rooms.Count(room => room.Status == RoomStatus.Occupied),
            AvailableRooms = rooms.Count(room => room.Status == RoomStatus.Available),
            MonthlyIncome = monthlyIncome,
            PendingComplaints = _complaintRepository.GetAll()
                .Count(complaint => complaint.Status == ComplaintStatus.Pending)
        };
    }

    public List<MonthlyIncomePoint> GetMonthlyIncomeData()
    {
        var paidPayments = _paymentRepository.GetAll()
            .Where(payment => payment.Status == PaymentStatus.Paid)
            .ToList();

        var firstMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1)
            .AddMonths(-(MonthlyIncomeMonths - 1));

        var amountsByMonth = paidPayments
            .Where(payment => payment.PaymentDate >= firstMonth)
            .GroupBy(payment => new DateTime(payment.PaymentDate.Year, payment.PaymentDate.Month, 1))
            .ToDictionary(group => group.Key, group => group.Sum(payment => payment.Amount));

        var monthlyIncomeData = new List<MonthlyIncomePoint>();

        for (var monthOffset = 0; monthOffset < MonthlyIncomeMonths; monthOffset++)
        {
            var month = firstMonth.AddMonths(monthOffset);
            amountsByMonth.TryGetValue(month, out var amount);

            monthlyIncomeData.Add(new MonthlyIncomePoint
            {
                MonthLabel = FormatMonthLabel(month),
                Amount = amount
            });
        }

        return monthlyIncomeData;
    }

    public List<OccupancyPoint> GetOccupancyData()
    {
        var rooms = _roomRepository.GetAll();

        return
        [
            new OccupancyPoint
            {
                Label = "Available",
                Value = rooms.Count(room => room.Status == RoomStatus.Available)
            },
            new OccupancyPoint
            {
                Label = "Occupied",
                Value = rooms.Count(room => room.Status == RoomStatus.Occupied)
            }
        ];
    }

    private static string GetCurrentMonthLabel()
    {
        return FormatMonthLabel(new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1));
    }

    private static string FormatMonthLabel(DateTime month)
    {
        return month.ToString("MMM yyyy");
    }
}
