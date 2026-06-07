using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using StaySync.Common;
using StaySync.Data.Repositories;
using StaySync.Models;

namespace StaySync.Services;

public class ReportService
{
    private readonly ITenantRepository _tenantRepository;
    private readonly IPaymentRepository _paymentRepository;
    private readonly IComplaintRepository _complaintRepository;

    static ReportService()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public ReportService(
        ITenantRepository tenantRepository,
        IPaymentRepository paymentRepository,
        IComplaintRepository complaintRepository)
    {
        _tenantRepository = tenantRepository;
        _paymentRepository = paymentRepository;
        _complaintRepository = complaintRepository;
    }

    public OperationResult GenerateTenantReportPdf(string filePath)
    {
        return GeneratePdfReport(
            filePath,
            "Tenant Report",
            ["ID", "Full Name", "NIC/Passport", "Phone", "Address", "Room", "Registered"],
            _tenantRepository.GetAll(),
            tenant => new[]
            {
                tenant.TenantID.ToString(),
                tenant.FullName,
                tenant.NICPassport,
                tenant.Phone,
                tenant.Address,
                tenant.RoomNumber ?? string.Empty,
                tenant.RegistrationDate.ToString("yyyy-MM-dd")
            });
    }

    public OperationResult GenerateTenantReportCsv(string filePath)
    {
        return GenerateCsvReport(
            filePath,
            _tenantRepository.GetAll(),
            tenant => new TenantReportRow
            {
                TenantID = tenant.TenantID,
                FullName = tenant.FullName,
                NICPassport = tenant.NICPassport,
                Phone = tenant.Phone,
                Address = tenant.Address,
                RoomNumber = tenant.RoomNumber ?? string.Empty,
                RegistrationDate = tenant.RegistrationDate.ToString("yyyy-MM-dd")
            });
    }

    public OperationResult GeneratePaymentReportPdf(string filePath)
    {
        return GeneratePdfReport(
            filePath,
            "Payment Report",
            ["ID", "Tenant", "Amount", "Payment Date", "Status"],
            _paymentRepository.GetAll(),
            payment => new[]
            {
                payment.PaymentID.ToString(),
                payment.TenantName ?? string.Empty,
                payment.Amount.ToString("N2", CultureInfo.InvariantCulture),
                payment.PaymentDate.ToString("yyyy-MM-dd"),
                payment.Status.ToString()
            });
    }

    public OperationResult GeneratePaymentReportCsv(string filePath)
    {
        return GenerateCsvReport(
            filePath,
            _paymentRepository.GetAll(),
            payment => new PaymentReportRow
            {
                PaymentID = payment.PaymentID,
                TenantName = payment.TenantName ?? string.Empty,
                Amount = payment.Amount,
                PaymentDate = payment.PaymentDate.ToString("yyyy-MM-dd"),
                Status = payment.Status.ToString()
            });
    }

    public OperationResult GenerateComplaintReportPdf(string filePath)
    {
        return GeneratePdfReport(
            filePath,
            "Complaint Report",
            ["ID", "Tenant", "Description", "Date Submitted", "Status"],
            _complaintRepository.GetAll(),
            complaint => new[]
            {
                complaint.ComplaintID.ToString(),
                complaint.TenantName ?? string.Empty,
                complaint.Description,
                complaint.DateSubmitted.ToString("yyyy-MM-dd"),
                complaint.Status.ToString()
            });
    }

    public OperationResult GenerateComplaintReportCsv(string filePath)
    {
        return GenerateCsvReport(
            filePath,
            _complaintRepository.GetAll(),
            complaint => new ComplaintReportRow
            {
                ComplaintID = complaint.ComplaintID,
                TenantName = complaint.TenantName ?? string.Empty,
                Description = complaint.Description,
                DateSubmitted = complaint.DateSubmitted.ToString("yyyy-MM-dd"),
                Status = complaint.Status.ToString()
            });
    }

    private static OperationResult GeneratePdfReport<T>(
        string filePath,
        string title,
        string[] headers,
        IReadOnlyList<T> records,
        Func<T, string[]> rowMapper)
    {
        try
        {
            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(style => style.FontSize(10));

                    page.Header().Column(column =>
                    {
                        column.Item().Text(AppConstants.AppName).FontSize(18).Bold();
                        column.Item().Text(title).FontSize(14).SemiBold();
                        column.Item().Text($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm}");
                        column.Item().PaddingBottom(10);
                    });

                    page.Content().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            foreach (var _ in headers)
                            {
                                columns.RelativeColumn();
                            }
                        });

                        table.Header(header =>
                        {
                            foreach (var headerText in headers)
                            {
                                header.Cell().Background(Colors.Grey.Lighten2)
                                    .Border(0.5f)
                                    .Padding(5)
                                    .Text(headerText)
                                    .Bold();
                            }
                        });

                        foreach (var record in records)
                        {
                            foreach (var cellValue in rowMapper(record))
                            {
                                table.Cell().Border(0.5f).Padding(5).Text(cellValue);
                            }
                        }
                    });

                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.Span("Page ");
                        text.CurrentPageNumber();
                        text.Span(" of ");
                        text.TotalPages();
                    });
                });
            }).GeneratePdf(filePath);

            return OperationResult.Ok($"Report saved to {filePath}. The PDF is ready for printing.");
        }
        catch (Exception ex)
        {
            return OperationResult.Fail($"Failed to generate PDF report: {ex.Message}");
        }
    }

    private static OperationResult GenerateCsvReport<TRecord, TRow>(
        string filePath,
        IReadOnlyList<TRecord> records,
        Func<TRecord, TRow> rowMapper)
    {
        try
        {
            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var rows = records.Select(rowMapper).ToList();

            using var writer = new StreamWriter(filePath);
            using var csv = new CsvWriter(writer, new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true
            });

            csv.WriteRecords(rows);

            return OperationResult.Ok($"Report exported to {filePath}.");
        }
        catch (Exception ex)
        {
            return OperationResult.Fail($"Failed to generate CSV report: {ex.Message}");
        }
    }

    private sealed class TenantReportRow
    {
        public int TenantID { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string NICPassport { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string RoomNumber { get; set; } = string.Empty;
        public string RegistrationDate { get; set; } = string.Empty;
    }

    private sealed class PaymentReportRow
    {
        public int PaymentID { get; set; }
        public string TenantName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string PaymentDate { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }

    private sealed class ComplaintReportRow
    {
        public int ComplaintID { get; set; }
        public string TenantName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string DateSubmitted { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}
