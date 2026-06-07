using StaySync.Data;
using StaySync.Data.Repositories;

namespace StaySync.Services;

public sealed class ServiceContainer
{
    private static readonly object Lock = new();
    private static ServiceContainer? _instance;

    private ServiceContainer()
    {
        UserRepository = new UserRepository();
        RoomRepository = new RoomRepository();
        TenantRepository = new TenantRepository();
        PaymentRepository = new PaymentRepository();
        ComplaintRepository = new ComplaintRepository();

        AuthService = new AuthService(UserRepository);
        RoomService = new RoomService(RoomRepository, TenantRepository);
        TenantService = new TenantService(TenantRepository, RoomRepository);
        PaymentService = new PaymentService(PaymentRepository, TenantRepository);
        ComplaintService = new ComplaintService(ComplaintRepository, TenantRepository);
        DashboardService = new DashboardService(
            TenantRepository,
            RoomRepository,
            PaymentRepository,
            ComplaintRepository);
        ReportService = new ReportService(TenantRepository, PaymentRepository, ComplaintRepository);
        ImportExportService = new ImportExportService(
            TenantRepository,
            TenantService,
            PaymentRepository,
            ComplaintRepository,
            RoomRepository);
        BackupService = new BackupService();
    }

    public static ServiceContainer Instance
    {
        get
        {
            if (_instance == null)
            {
                lock (Lock)
                {
                    _instance ??= new ServiceContainer();
                }
            }

            return _instance;
        }
    }

    public IUserRepository UserRepository { get; }
    public IRoomRepository RoomRepository { get; }
    public ITenantRepository TenantRepository { get; }
    public IPaymentRepository PaymentRepository { get; }
    public IComplaintRepository ComplaintRepository { get; }

    public AuthService AuthService { get; }
    public RoomService RoomService { get; }
    public TenantService TenantService { get; }
    public PaymentService PaymentService { get; }
    public ComplaintService ComplaintService { get; }
    public DashboardService DashboardService { get; }
    public ReportService ReportService { get; }
    public ImportExportService ImportExportService { get; }
    public BackupService BackupService { get; }

    public void Initialize()
    {
        DatabaseInitializer.Initialize();
    }
}
