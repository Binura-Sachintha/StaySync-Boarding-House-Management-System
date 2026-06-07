using System.Diagnostics;
using StaySync.Services;
using StaySync.UI.Helpers;

namespace StaySync.UI.Forms;

public partial class ReportsForm : Form
{
    public ReportsForm()
    {
        InitializeComponent();
        UiStyleHelper.StylePrimaryButton(btnTenantPdf);
        UiStyleHelper.StylePrimaryButton(btnTenantCsv);
        UiStyleHelper.StylePrimaryButton(btnTenantPrint);
        UiStyleHelper.StylePrimaryButton(btnPaymentPdf);
        UiStyleHelper.StylePrimaryButton(btnPaymentCsv);
        UiStyleHelper.StylePrimaryButton(btnPaymentPrint);
        UiStyleHelper.StylePrimaryButton(btnComplaintPdf);
        UiStyleHelper.StylePrimaryButton(btnComplaintCsv);
        UiStyleHelper.StylePrimaryButton(btnComplaintPrint);
        UiStyleHelper.StylePrimaryButton(btnExportPaymentsCsv);
        UiStyleHelper.StylePrimaryButton(btnExportComplaintsCsv);
    }

    private void btnTenantPdf_Click(object sender, EventArgs e) =>
        GenerateReport(path => ServiceContainer.Instance.ReportService.GenerateTenantReportPdf(path), "tenant_report.pdf", "PDF Files (*.pdf)|*.pdf");

    private void btnTenantCsv_Click(object sender, EventArgs e) =>
        GenerateReport(path => ServiceContainer.Instance.ReportService.GenerateTenantReportCsv(path), "tenant_report.csv", "CSV Files (*.csv)|*.csv");

    private void btnTenantPrint_Click(object sender, EventArgs e) =>
        PrintReport(path => ServiceContainer.Instance.ReportService.GenerateTenantReportPdf(path), "tenant_report.pdf");

    private void btnPaymentPdf_Click(object sender, EventArgs e) =>
        GenerateReport(path => ServiceContainer.Instance.ReportService.GeneratePaymentReportPdf(path), "payment_report.pdf", "PDF Files (*.pdf)|*.pdf");

    private void btnPaymentCsv_Click(object sender, EventArgs e) =>
        GenerateReport(path => ServiceContainer.Instance.ReportService.GeneratePaymentReportCsv(path), "payment_report.csv", "CSV Files (*.csv)|*.csv");

    private void btnPaymentPrint_Click(object sender, EventArgs e) =>
        PrintReport(path => ServiceContainer.Instance.ReportService.GeneratePaymentReportPdf(path), "payment_report.pdf");

    private void btnComplaintPdf_Click(object sender, EventArgs e) =>
        GenerateReport(path => ServiceContainer.Instance.ReportService.GenerateComplaintReportPdf(path), "complaint_report.pdf", "PDF Files (*.pdf)|*.pdf");

    private void btnComplaintCsv_Click(object sender, EventArgs e) =>
        GenerateReport(path => ServiceContainer.Instance.ReportService.GenerateComplaintReportCsv(path), "complaint_report.csv", "CSV Files (*.csv)|*.csv");

    private void btnComplaintPrint_Click(object sender, EventArgs e) =>
        PrintReport(path => ServiceContainer.Instance.ReportService.GenerateComplaintReportPdf(path), "complaint_report.pdf");

    private void btnExportPaymentsCsv_Click(object sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog { Filter = "CSV Files (*.csv)|*.csv", FileName = "payments.csv" };
        if (dialog.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        var result = ServiceContainer.Instance.ImportExportService.ExportPaymentsCsv(dialog.FileName);
        ShowResult(result);
    }

    private void btnExportComplaintsCsv_Click(object sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog { Filter = "CSV Files (*.csv)|*.csv", FileName = "complaints.csv" };
        if (dialog.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        var result = ServiceContainer.Instance.ImportExportService.ExportComplaintsCsv(dialog.FileName);
        ShowResult(result);
    }

    private static void GenerateReport(Func<string, StaySync.Common.OperationResult> generator, string defaultFileName, string filter)
    {
        using var dialog = new SaveFileDialog { Filter = filter, FileName = defaultFileName };
        if (dialog.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        var result = generator(dialog.FileName);
        ShowResult(result);
    }

    private static void PrintReport(Func<string, StaySync.Common.OperationResult> generator, string fileName)
    {
        var tempPath = Path.Combine(Path.GetTempPath(), fileName);
        var result = generator(tempPath);
        if (!result.Success)
        {
            ShowResult(result);
            return;
        }

        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = tempPath,
                Verb = "print",
                UseShellExecute = true
            });
            MessageBox.Show("Report sent to the default printer.", "Print", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            Process.Start(new ProcessStartInfo { FileName = tempPath, UseShellExecute = true });
            MessageBox.Show($"Opened report for printing: {ex.Message}", "Print", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private static void ShowResult(StaySync.Common.OperationResult result)
    {
        MessageBox.Show(result.Message, result.Success ? "Success" : "Error", MessageBoxButtons.OK,
            result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Error);
    }
}
