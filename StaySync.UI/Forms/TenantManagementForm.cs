using StaySync.Models;
using StaySync.Services;
using StaySync.UI.Helpers;

namespace StaySync.UI.Forms;

public partial class TenantManagementForm : Form
{
    private int? _selectedTenantId;

    public TenantManagementForm()
    {
        InitializeComponent();
        UiStyleHelper.StyleDataGrid(dgvTenants);
        UiStyleHelper.StylePrimaryButton(btnAdd);
        UiStyleHelper.StylePrimaryButton(btnEdit);
        UiStyleHelper.StylePrimaryButton(btnRefresh);
        UiStyleHelper.StylePrimaryButton(btnViewDetails);
        UiStyleHelper.StylePrimaryButton(btnImportCsv);
        UiStyleHelper.StylePrimaryButton(btnExportCsv);
        UiStyleHelper.StyleDangerButton(btnDelete);
    }

    private void TenantManagementForm_Load(object sender, EventArgs e)
    {
        LoadRoomsCombo();
        LoadTenants();
    }

    private void LoadRoomsCombo()
    {
        var rooms = ServiceContainer.Instance.RoomService.GetAllRooms();
        cmbRoom.DisplayMember = "RoomNumber";
        cmbRoom.ValueMember = "RoomID";
        cmbRoom.DataSource = rooms;
    }

    private void LoadTenants()
    {
        var tenants = ServiceContainer.Instance.TenantService.SearchTenants(txtSearch.Text);
        dgvTenants.DataSource = null;
        dgvTenants.DataSource = tenants;
        if (dgvTenants.Columns.Count > 0)
        {
            dgvTenants.Columns["TenantID"].HeaderText = "ID";
            dgvTenants.Columns["RoomID"].Visible = false;
        }
    }

    private void ClearForm()
    {
        _selectedTenantId = null;
        txtFullName.Clear();
        txtNic.Clear();
        txtPhone.Clear();
        txtAddress.Clear();
        dtpRegistrationDate.Value = DateTime.Today;
        if (cmbRoom.Items.Count > 0)
        {
            cmbRoom.SelectedIndex = 0;
        }
    }

    private Tenant BuildTenantFromForm()
    {
        return new Tenant
        {
            TenantID = _selectedTenantId ?? 0,
            FullName = txtFullName.Text.Trim(),
            NICPassport = txtNic.Text.Trim().ToUpperInvariant(),
            Phone = txtPhone.Text.Trim(),
            Address = txtAddress.Text.Trim(),
            RoomID = cmbRoom.SelectedValue is int roomId ? roomId : 0,
            RegistrationDate = dtpRegistrationDate.Value.Date
        };
    }

    private void dgvTenants_SelectionChanged(object sender, EventArgs e)
    {
        if (dgvTenants.CurrentRow?.DataBoundItem is not Tenant tenant)
        {
            return;
        }

        _selectedTenantId = tenant.TenantID;
        txtFullName.Text = tenant.FullName;
        txtNic.Text = tenant.NICPassport;
        txtPhone.Text = tenant.Phone;
        txtAddress.Text = tenant.Address;
        dtpRegistrationDate.Value = tenant.RegistrationDate;
        cmbRoom.SelectedValue = tenant.RoomID;
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        var result = ServiceContainer.Instance.TenantService.CreateTenant(BuildTenantFromForm());
        ShowResult(result);
        if (result.Success)
        {
            ClearForm();
            LoadRoomsCombo();
            LoadTenants();
        }
    }

    private void btnEdit_Click(object sender, EventArgs e)
    {
        if (_selectedTenantId == null)
        {
            MessageBox.Show("Select a tenant to edit.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var result = ServiceContainer.Instance.TenantService.UpdateTenant(BuildTenantFromForm());
        ShowResult(result);
        if (result.Success)
        {
            LoadRoomsCombo();
            LoadTenants();
        }
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (_selectedTenantId == null)
        {
            MessageBox.Show("Select a tenant to delete.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (MessageBox.Show("Delete selected tenant?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }

        var result = ServiceContainer.Instance.TenantService.DeleteTenant(_selectedTenantId.Value);
        ShowResult(result);
        if (result.Success)
        {
            ClearForm();
            LoadRoomsCombo();
            LoadTenants();
        }
    }

    private void btnViewDetails_Click(object sender, EventArgs e)
    {
        if (dgvTenants.CurrentRow?.DataBoundItem is not Tenant tenant)
        {
            MessageBox.Show("Select a tenant to view details.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        MessageBox.Show(
            $"Tenant ID: {tenant.TenantID}\n" +
            $"Full Name: {tenant.FullName}\n" +
            $"NIC/Passport: {tenant.NICPassport}\n" +
            $"Phone: {tenant.Phone}\n" +
            $"Address: {tenant.Address}\n" +
            $"Room: {tenant.RoomNumber}\n" +
            $"Registration Date: {tenant.RegistrationDate:yyyy-MM-dd}",
            "Tenant Details",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private void btnSearch_Click(object sender, EventArgs e) => LoadTenants();

    private void btnRefresh_Click(object sender, EventArgs e)
    {
        txtSearch.Clear();
        ClearForm();
        LoadRoomsCombo();
        LoadTenants();
    }

    private void btnImportCsv_Click(object sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog { Filter = "CSV Files (*.csv)|*.csv" };
        if (dialog.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        var result = ServiceContainer.Instance.ImportExportService.ImportTenantsCsv(dialog.FileName);
        ShowResult(result);
        if (result.Success)
        {
            LoadRoomsCombo();
            LoadTenants();
        }
    }

    private void btnExportCsv_Click(object sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog { Filter = "CSV Files (*.csv)|*.csv", FileName = "tenants.csv" };
        if (dialog.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        var result = ServiceContainer.Instance.ImportExportService.ExportTenantsCsv(dialog.FileName);
        ShowResult(result);
    }

    private static void ShowResult(StaySync.Common.OperationResult result)
    {
        MessageBox.Show(
            result.Message,
            result.Success ? "Success" : "Error",
            MessageBoxButtons.OK,
            result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Error);
    }
}
