using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using StaySync.Common;
using StaySync.Data.Repositories;
using StaySync.Models;

namespace StaySync.Services;

public class ImportExportService
{
    private readonly ITenantRepository _tenantRepository;
    private readonly TenantService _tenantService;
    private readonly IPaymentRepository _paymentRepository;
    private readonly IComplaintRepository _complaintRepository;
    private readonly IRoomRepository _roomRepository;

    public ImportExportService(
        ITenantRepository tenantRepository,
        TenantService tenantService,
        IPaymentRepository paymentRepository,
        IComplaintRepository complaintRepository,
        IRoomRepository roomRepository)
    {
        _tenantRepository = tenantRepository;
        _tenantService = tenantService;
        _paymentRepository = paymentRepository;
        _complaintRepository = complaintRepository;
        _roomRepository = roomRepository;
    }

    public OperationResult ImportTenantsCsv(string filePath)
    {
        if (!File.Exists(filePath))
        {
            return OperationResult.Fail("The selected CSV file does not exist.");
        }

        try
        {
            using var reader = new StreamReader(filePath);
            using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HeaderValidated = null,
                MissingFieldFound = null
            });

            var rows = csv.GetRecords<TenantImportRow>().ToList();
            if (rows.Count == 0)
            {
                return OperationResult.Fail("The CSV file does not contain any tenant records.");
            }

            var importedCount = 0;

            for (var index = 0; index < rows.Count; index++)
            {
                var row = rows[index];
                var rowNumber = index + 2;

                if (!ValidationHelper.IsNotEmpty(row.FullName) ||
                    !ValidationHelper.IsNotEmpty(row.NICPassport) ||
                    !ValidationHelper.IsNotEmpty(row.Phone) ||
                    !ValidationHelper.IsNotEmpty(row.Address) ||
                    !ValidationHelper.IsNotEmpty(row.RoomNumber))
                {
                    return OperationResult.Fail($"Row {rowNumber}: Required tenant fields are missing.");
                }

                var room = _roomRepository.GetByRoomNumber(row.RoomNumber.Trim());
                if (room == null)
                {
                    return OperationResult.Fail($"Row {rowNumber}: Room '{row.RoomNumber}' was not found.");
                }

                if (!DateTime.TryParse(row.RegistrationDate, CultureInfo.InvariantCulture, DateTimeStyles.None, out var registrationDate))
                {
                    return OperationResult.Fail($"Row {rowNumber}: Registration date '{row.RegistrationDate}' is invalid.");
                }

                var tenant = new Tenant
                {
                    FullName = row.FullName.Trim(),
                    NICPassport = row.NICPassport.Trim(),
                    Phone = row.Phone.Trim(),
                    Address = row.Address.Trim(),
                    RoomID = room.RoomID,
                    RegistrationDate = registrationDate
                };

                var result = _tenantService.CreateTenant(tenant);
                if (!result.Success)
                {
                    return OperationResult.Fail($"Row {rowNumber}: {result.Message}");
                }

                importedCount++;
            }

            return OperationResult.Ok($"Successfully imported {importedCount} tenant(s).");
        }
        catch (Exception ex)
        {
            return OperationResult.Fail($"Failed to import tenants: {ex.Message}");
        }
    }

    public OperationResult ExportTenantsCsv(string filePath)
    {
        try
        {
            var rows = _tenantRepository.GetAll().Select(tenant => new TenantExportRow
            {
                TenantID = tenant.TenantID,
                FullName = tenant.FullName,
                NICPassport = tenant.NICPassport,
                Phone = tenant.Phone,
                Address = tenant.Address,
                RoomNumber = tenant.RoomNumber ?? string.Empty,
                RegistrationDate = tenant.RegistrationDate.ToString("yyyy-MM-dd")
            }).ToList();

            WriteCsv(filePath, rows);

            return OperationResult.Ok($"Tenants exported to {filePath}.");
        }
        catch (Exception ex)
        {
            return OperationResult.Fail($"Failed to export tenants: {ex.Message}");
        }
    }

    public OperationResult ExportPaymentsCsv(string filePath)
    {
        try
        {
            var rows = _paymentRepository.GetAll().Select(payment => new PaymentExportRow
            {
                PaymentID = payment.PaymentID,
                TenantID = payment.TenantID,
                TenantName = payment.TenantName ?? string.Empty,
                Amount = payment.Amount,
                PaymentDate = payment.PaymentDate.ToString("yyyy-MM-dd"),
                Status = payment.Status.ToString()
            }).ToList();

            WriteCsv(filePath, rows);

            return OperationResult.Ok($"Payments exported to {filePath}.");
        }
        catch (Exception ex)
        {
            return OperationResult.Fail($"Failed to export payments: {ex.Message}");
        }
    }

    public OperationResult ExportComplaintsCsv(string filePath)
    {
        try
        {
            var rows = _complaintRepository.GetAll().Select(complaint => new ComplaintExportRow
            {
                ComplaintID = complaint.ComplaintID,
                TenantID = complaint.TenantID,
                TenantName = complaint.TenantName ?? string.Empty,
                Description = complaint.Description,
                DateSubmitted = complaint.DateSubmitted.ToString("yyyy-MM-dd"),
                Status = complaint.Status.ToString()
            }).ToList();

            WriteCsv(filePath, rows);

            return OperationResult.Ok($"Complaints exported to {filePath}.");
        }
        catch (Exception ex)
        {
            return OperationResult.Fail($"Failed to export complaints: {ex.Message}");
        }
    }

    private static void WriteCsv<T>(string filePath, IEnumerable<T> records)
    {
        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        using var writer = new StreamWriter(filePath);
        using var csv = new CsvWriter(writer, new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true
        });

        csv.WriteRecords(records);
    }

    private sealed class TenantImportRow
    {
        public string FullName { get; set; } = string.Empty;
        public string NICPassport { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string RoomNumber { get; set; } = string.Empty;
        public string RegistrationDate { get; set; } = string.Empty;
    }

    private sealed class TenantExportRow
    {
        public int TenantID { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string NICPassport { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string RoomNumber { get; set; } = string.Empty;
        public string RegistrationDate { get; set; } = string.Empty;
    }

    private sealed class PaymentExportRow
    {
        public int PaymentID { get; set; }
        public int TenantID { get; set; }
        public string TenantName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string PaymentDate { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }

    private sealed class ComplaintExportRow
    {
        public int ComplaintID { get; set; }
        public int TenantID { get; set; }
        public string TenantName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string DateSubmitted { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}
