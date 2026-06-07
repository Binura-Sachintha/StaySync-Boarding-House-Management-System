using StaySync.Models;
using StaySync.Services;
using StaySync.UI.Helpers;

namespace StaySync.UI.Forms;

public partial class PaymentManagementForm : Form
{
    private int? _selectedPaymentId;

    public PaymentManagementForm()
    {
        InitializeComponent();
        UiStyleHelper.StyleDataGrid(dgvPayments);
        UiStyleHelper.StylePrimaryButton(btnAdd);
        UiStyleHelper.StylePrimaryButton(btnEdit);
        UiStyleHelper.StylePrimaryButton(btnRefresh);
        UiStyleHelper.StylePrimaryButton(btnViewHistory);
        UiStyleHelper.StyleDangerButton(btnDelete);
        cmbStatus.DataSource = Enum.GetValues(typeof(PaymentStatus));
    }

    private void PaymentManagementForm_Load(object sender, EventArgs e)
    {
        LoadTenantsCombo();
        LoadPayments();
    }

    private void LoadTenantsCombo()
    {
        var tenants = ServiceContainer.Instance.TenantService.GetAllTenants();
        cmbTenant.DisplayMember = "FullName";
        cmbTenant.ValueMember = "TenantID";
        cmbTenant.DataSource = tenants;
    }

    private void LoadPayments()
    {
        var payments = ServiceContainer.Instance.PaymentService.SearchPayments(txtSearch.Text);
        dgvPayments.DataSource = null;
        dgvPayments.DataSource = payments;
        if (dgvPayments.Columns.Count > 0)
        {
            dgvPayments.Columns["TenantID"].Visible = false;
        }
    }

    private void ClearForm()
    {
        _selectedPaymentId = null;
        numAmount.Value = 0;
        dtpPaymentDate.Value = DateTime.Today;
        cmbStatus.SelectedItem = PaymentStatus.Paid;
        if (cmbTenant.Items.Count > 0)
        {
            cmbTenant.SelectedIndex = 0;
        }
    }

    private Payment BuildPaymentFromForm()
    {
        return new Payment
        {
            PaymentID = _selectedPaymentId ?? 0,
            TenantID = cmbTenant.SelectedValue is int tenantId ? tenantId : 0,
            Amount = numAmount.Value,
            PaymentDate = dtpPaymentDate.Value.Date,
            Status = (PaymentStatus)cmbStatus.SelectedItem!
        };
    }

    private void dgvPayments_SelectionChanged(object sender, EventArgs e)
    {
        if (dgvPayments.CurrentRow?.DataBoundItem is not Payment payment)
        {
            return;
        }

        _selectedPaymentId = payment.PaymentID;
        cmbTenant.SelectedValue = payment.TenantID;
        numAmount.Value = payment.Amount;
        dtpPaymentDate.Value = payment.PaymentDate;
        cmbStatus.SelectedItem = payment.Status;
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        var result = ServiceContainer.Instance.PaymentService.CreatePayment(BuildPaymentFromForm());
        ShowResult(result);
        if (result.Success)
        {
            ClearForm();
            LoadPayments();
        }
    }

    private void btnEdit_Click(object sender, EventArgs e)
    {
        if (_selectedPaymentId == null)
        {
            MessageBox.Show("Select a payment to update.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var result = ServiceContainer.Instance.PaymentService.UpdatePayment(BuildPaymentFromForm());
        ShowResult(result);
        if (result.Success)
        {
            LoadPayments();
        }
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (_selectedPaymentId == null)
        {
            MessageBox.Show("Select a payment to delete.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (MessageBox.Show("Delete selected payment?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }

        var result = ServiceContainer.Instance.PaymentService.DeletePayment(_selectedPaymentId.Value);
        ShowResult(result);
        if (result.Success)
        {
            ClearForm();
            LoadPayments();
        }
    }

    private void btnViewHistory_Click(object sender, EventArgs e)
    {
        var history = ServiceContainer.Instance.PaymentService.GetAllPayments()
            .OrderByDescending(p => p.PaymentDate)
            .Select(p => $"{p.PaymentDate:yyyy-MM-dd} | {p.TenantName} | {p.Amount:N2} | {p.Status}")
            .ToList();

        MessageBox.Show(string.Join(Environment.NewLine, history), "Payment History",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnSearch_Click(object sender, EventArgs e) => LoadPayments();

    private void btnRefresh_Click(object sender, EventArgs e)
    {
        txtSearch.Clear();
        ClearForm();
        LoadTenantsCombo();
        LoadPayments();
    }

    private static void ShowResult(StaySync.Common.OperationResult result)
    {
        MessageBox.Show(result.Message, result.Success ? "Success" : "Error", MessageBoxButtons.OK,
            result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Error);
    }
}
