using StaySync.Common;
using StaySync.UI.Helpers;

namespace StaySync.UI.Forms;

public partial class MainForm : Form
{
    private Form? _activeForm;

    public MainForm()
    {
        InitializeComponent();
        lblUserInfo.Text = $"Signed in as {SessionManager.CurrentUser?.Username ?? "User"}";
        ApplySavedTheme();
        NavigateToDashboard();
    }

    private void ApplySavedTheme()
    {
        var settings = SettingsHelper.Load();
        ThemeManager.ApplyTheme(this, settings.Theme);
    }

    private void NavigateTo(Form form, string title)
    {
        _activeForm?.Close();
        _activeForm?.Dispose();
        _activeForm = form;
        lblPageTitle.Text = title;
        FormNavigationHelper.LoadForm(panelContent, form);
    }

    private void NavigateToDashboard() => NavigateTo(new DashboardForm(), "Dashboard");

    private void btnDashboard_Click(object sender, EventArgs e) => NavigateToDashboard();

    private void btnTenants_Click(object sender, EventArgs e) =>
        NavigateTo(new TenantManagementForm(), "Tenant Management");

    private void btnRooms_Click(object sender, EventArgs e) =>
        NavigateTo(new RoomManagementForm(), "Room Management");

    private void btnPayments_Click(object sender, EventArgs e) =>
        NavigateTo(new PaymentManagementForm(), "Payment Management");

    private void btnComplaints_Click(object sender, EventArgs e) =>
        NavigateTo(new ComplaintManagementForm(), "Complaint Management");

    private void btnReports_Click(object sender, EventArgs e) =>
        NavigateTo(new ReportsForm(), "Reports");

    private void btnSettings_Click(object sender, EventArgs e) =>
        NavigateTo(new SettingsForm(), "Settings");

    private void btnLogout_Click(object sender, EventArgs e)
    {
        var confirm = MessageBox.Show(
            "Are you sure you want to logout?",
            "Logout",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes)
        {
            return;
        }

        SessionManager.ClearSession();
        Close();
    }
}
