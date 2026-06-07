using StaySync.Models;
using StaySync.Services;
using StaySync.UI.Helpers;

namespace StaySync.UI.Forms;

public partial class ComplaintManagementForm : Form
{
    private int? _selectedComplaintId;

    public ComplaintManagementForm()
    {
        InitializeComponent();
        UiStyleHelper.StyleDataGrid(dgvComplaints);
        UiStyleHelper.StylePrimaryButton(btnAdd);
        UiStyleHelper.StylePrimaryButton(btnEdit);
        UiStyleHelper.StylePrimaryButton(btnRefresh);
        UiStyleHelper.StyleDangerButton(btnDelete);
        cmbStatus.DataSource = Enum.GetValues(typeof(ComplaintStatus));
    }

    private void ComplaintManagementForm_Load(object sender, EventArgs e)
    {
        LoadTenantsCombo();
        LoadComplaints();
    }

    private void LoadTenantsCombo()
    {
        var tenants = ServiceContainer.Instance.TenantService.GetAllTenants();
        cmbTenant.DisplayMember = "FullName";
        cmbTenant.ValueMember = "TenantID";
        cmbTenant.DataSource = tenants;
    }

    private void LoadComplaints()
    {
        var complaints = ServiceContainer.Instance.ComplaintService.SearchComplaints(txtSearch.Text);
        dgvComplaints.DataSource = null;
        dgvComplaints.DataSource = complaints;
        if (dgvComplaints.Columns.Count > 0)
        {
            dgvComplaints.Columns["TenantID"].Visible = false;
        }
    }

    private void ClearForm()
    {
        _selectedComplaintId = null;
        txtDescription.Clear();
        dtpDateSubmitted.Value = DateTime.Today;
        cmbStatus.SelectedItem = ComplaintStatus.Pending;
        if (cmbTenant.Items.Count > 0)
        {
            cmbTenant.SelectedIndex = 0;
        }
    }

    private Complaint BuildComplaintFromForm()
    {
        return new Complaint
        {
            ComplaintID = _selectedComplaintId ?? 0,
            TenantID = cmbTenant.SelectedValue is int tenantId ? tenantId : 0,
            Description = txtDescription.Text.Trim(),
            DateSubmitted = dtpDateSubmitted.Value.Date,
            Status = (ComplaintStatus)cmbStatus.SelectedItem!
        };
    }

    private void dgvComplaints_SelectionChanged(object sender, EventArgs e)
    {
        if (dgvComplaints.CurrentRow?.DataBoundItem is not Complaint complaint)
        {
            return;
        }

        _selectedComplaintId = complaint.ComplaintID;
        cmbTenant.SelectedValue = complaint.TenantID;
        txtDescription.Text = complaint.Description;
        dtpDateSubmitted.Value = complaint.DateSubmitted;
        cmbStatus.SelectedItem = complaint.Status;
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        var result = ServiceContainer.Instance.ComplaintService.CreateComplaint(BuildComplaintFromForm());
        ShowResult(result);
        if (result.Success)
        {
            ClearForm();
            LoadComplaints();
        }
    }

    private void btnEdit_Click(object sender, EventArgs e)
    {
        if (_selectedComplaintId == null)
        {
            MessageBox.Show("Select a complaint to edit.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var result = ServiceContainer.Instance.ComplaintService.UpdateComplaint(BuildComplaintFromForm());
        ShowResult(result);
        if (result.Success)
        {
            LoadComplaints();
        }
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (_selectedComplaintId == null)
        {
            MessageBox.Show("Select a complaint to delete.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (MessageBox.Show("Delete selected complaint?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }

        var result = ServiceContainer.Instance.ComplaintService.DeleteComplaint(_selectedComplaintId.Value);
        ShowResult(result);
        if (result.Success)
        {
            ClearForm();
            LoadComplaints();
        }
    }

    private void btnSearch_Click(object sender, EventArgs e) => LoadComplaints();

    private void btnRefresh_Click(object sender, EventArgs e)
    {
        txtSearch.Clear();
        ClearForm();
        LoadTenantsCombo();
        LoadComplaints();
    }

    private static void ShowResult(StaySync.Common.OperationResult result)
    {
        MessageBox.Show(result.Message, result.Success ? "Success" : "Error", MessageBoxButtons.OK,
            result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Error);
    }
}
