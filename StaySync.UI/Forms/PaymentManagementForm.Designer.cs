namespace StaySync.UI.Forms;

partial class PaymentManagementForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        panelTop = new Panel();
        btnViewHistory = new Button();
        btnRefresh = new Button();
        btnDelete = new Button();
        btnEdit = new Button();
        btnAdd = new Button();
        btnSearch = new Button();
        txtSearch = new TextBox();
        lblSearch = new Label();
        splitMain = new SplitContainer();
        dgvPayments = new DataGridView();
        panelInput = new Panel();
        cmbStatus = new ComboBox();
        lblStatus = new Label();
        dtpPaymentDate = new DateTimePicker();
        lblPaymentDate = new Label();
        numAmount = new NumericUpDown();
        lblAmount = new Label();
        cmbTenant = new ComboBox();
        lblTenant = new Label();
        lblInputTitle = new Label();
        panelTop.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
        splitMain.Panel1.SuspendLayout();
        splitMain.Panel2.SuspendLayout();
        splitMain.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvPayments).BeginInit();
        panelInput.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numAmount).BeginInit();
        SuspendLayout();
        // 
        // panelTop
        // 
        panelTop.Controls.Add(btnViewHistory);
        panelTop.Controls.Add(btnRefresh);
        panelTop.Controls.Add(btnDelete);
        panelTop.Controls.Add(btnEdit);
        panelTop.Controls.Add(btnAdd);
        panelTop.Controls.Add(btnSearch);
        panelTop.Controls.Add(txtSearch);
        panelTop.Controls.Add(lblSearch);
        panelTop.Dock = DockStyle.Top;
        panelTop.Location = new Point(0, 0);
        panelTop.Name = "panelTop";
        panelTop.Padding = new Padding(8);
        panelTop.Size = new Size(900, 48);
        panelTop.TabIndex = 0;
        // 
        // lblSearch
        // 
        lblSearch.AutoSize = true;
        lblSearch.Location = new Point(11, 16);
        lblSearch.Name = "lblSearch";
        lblSearch.Size = new Size(42, 15);
        lblSearch.TabIndex = 0;
        lblSearch.Text = "Search";
        // 
        // txtSearch
        // 
        txtSearch.Location = new Point(59, 12);
        txtSearch.Name = "txtSearch";
        txtSearch.Size = new Size(180, 23);
        txtSearch.TabIndex = 1;
        // 
        // btnSearch
        // 
        btnSearch.Location = new Point(245, 11);
        btnSearch.Name = "btnSearch";
        btnSearch.Size = new Size(75, 25);
        btnSearch.TabIndex = 2;
        btnSearch.Text = "Search";
        btnSearch.UseVisualStyleBackColor = true;
        btnSearch.Click += btnSearch_Click;
        // 
        // btnAdd
        // 
        btnAdd.Location = new Point(330, 11);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(100, 25);
        btnAdd.TabIndex = 3;
        btnAdd.Text = "Record";
        btnAdd.UseVisualStyleBackColor = true;
        btnAdd.Click += btnAdd_Click;
        // 
        // btnEdit
        // 
        btnEdit.Location = new Point(436, 11);
        btnEdit.Name = "btnEdit";
        btnEdit.Size = new Size(75, 25);
        btnEdit.TabIndex = 4;
        btnEdit.Text = "Update";
        btnEdit.UseVisualStyleBackColor = true;
        btnEdit.Click += btnEdit_Click;
        // 
        // btnDelete
        // 
        btnDelete.Location = new Point(517, 11);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(75, 25);
        btnDelete.TabIndex = 5;
        btnDelete.Text = "Delete";
        btnDelete.UseVisualStyleBackColor = true;
        btnDelete.Click += btnDelete_Click;
        // 
        // btnRefresh
        // 
        btnRefresh.Location = new Point(598, 11);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(75, 25);
        btnRefresh.TabIndex = 6;
        btnRefresh.Text = "Refresh";
        btnRefresh.UseVisualStyleBackColor = true;
        btnRefresh.Click += btnRefresh_Click;
        // 
        // btnViewHistory
        // 
        btnViewHistory.Location = new Point(679, 11);
        btnViewHistory.Name = "btnViewHistory";
        btnViewHistory.Size = new Size(100, 25);
        btnViewHistory.TabIndex = 7;
        btnViewHistory.Text = "View History";
        btnViewHistory.UseVisualStyleBackColor = true;
        btnViewHistory.Click += btnViewHistory_Click;
        // 
        // splitMain
        // 
        splitMain.Dock = DockStyle.Fill;
        splitMain.Location = new Point(0, 48);
        splitMain.Name = "splitMain";
        splitMain.Panel1.Controls.Add(dgvPayments);
        splitMain.Panel2.Controls.Add(panelInput);
        splitMain.Size = new Size(900, 552);
        splitMain.SplitterDistance = 580;
        splitMain.TabIndex = 1;
        // 
        // dgvPayments
        // 
        dgvPayments.Dock = DockStyle.Fill;
        dgvPayments.Location = new Point(0, 0);
        dgvPayments.Name = "dgvPayments";
        dgvPayments.Size = new Size(580, 552);
        dgvPayments.TabIndex = 0;
        dgvPayments.SelectionChanged += dgvPayments_SelectionChanged;
        // 
        // panelInput
        // 
        panelInput.Controls.Add(cmbStatus);
        panelInput.Controls.Add(lblStatus);
        panelInput.Controls.Add(dtpPaymentDate);
        panelInput.Controls.Add(lblPaymentDate);
        panelInput.Controls.Add(numAmount);
        panelInput.Controls.Add(lblAmount);
        panelInput.Controls.Add(cmbTenant);
        panelInput.Controls.Add(lblTenant);
        panelInput.Controls.Add(lblInputTitle);
        panelInput.Dock = DockStyle.Fill;
        panelInput.Location = new Point(0, 0);
        panelInput.Name = "panelInput";
        panelInput.Padding = new Padding(12);
        panelInput.Size = new Size(316, 552);
        panelInput.TabIndex = 0;
        // 
        // lblInputTitle
        // 
        lblInputTitle.AutoSize = true;
        lblInputTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblInputTitle.Location = new Point(12, 12);
        lblInputTitle.Name = "lblInputTitle";
        lblInputTitle.Size = new Size(118, 20);
        lblInputTitle.TabIndex = 0;
        lblInputTitle.Text = "Payment Details";
        // 
        // lblTenant
        // 
        lblTenant.AutoSize = true;
        lblTenant.Location = new Point(12, 48);
        lblTenant.Name = "lblTenant";
        lblTenant.Size = new Size(41, 15);
        lblTenant.TabIndex = 1;
        lblTenant.Text = "Tenant";
        // 
        // cmbTenant
        // 
        cmbTenant.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTenant.Location = new Point(12, 66);
        cmbTenant.Name = "cmbTenant";
        cmbTenant.Size = new Size(280, 23);
        cmbTenant.TabIndex = 2;
        // 
        // lblAmount
        // 
        lblAmount.AutoSize = true;
        lblAmount.Location = new Point(12, 98);
        lblAmount.Name = "lblAmount";
        lblAmount.Size = new Size(51, 15);
        lblAmount.TabIndex = 3;
        lblAmount.Text = "Amount";
        // 
        // numAmount
        // 
        numAmount.DecimalPlaces = 2;
        numAmount.Location = new Point(12, 116);
        numAmount.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        numAmount.Name = "numAmount";
        numAmount.Size = new Size(280, 23);
        numAmount.TabIndex = 4;
        // 
        // lblPaymentDate
        // 
        lblPaymentDate.AutoSize = true;
        lblPaymentDate.Location = new Point(12, 148);
        lblPaymentDate.Name = "lblPaymentDate";
        lblPaymentDate.Size = new Size(81, 15);
        lblPaymentDate.TabIndex = 5;
        lblPaymentDate.Text = "Payment Date";
        // 
        // dtpPaymentDate
        // 
        dtpPaymentDate.Location = new Point(12, 166);
        dtpPaymentDate.Name = "dtpPaymentDate";
        dtpPaymentDate.Size = new Size(280, 23);
        dtpPaymentDate.TabIndex = 6;
        // 
        // lblStatus
        // 
        lblStatus.AutoSize = true;
        lblStatus.Location = new Point(12, 198);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(39, 15);
        lblStatus.TabIndex = 7;
        lblStatus.Text = "Status";
        // 
        // cmbStatus
        // 
        cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbStatus.Location = new Point(12, 216);
        cmbStatus.Name = "cmbStatus";
        cmbStatus.Size = new Size(280, 23);
        cmbStatus.TabIndex = 8;
        // 
        // PaymentManagementForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 600);
        Controls.Add(splitMain);
        Controls.Add(panelTop);
        FormBorderStyle = FormBorderStyle.None;
        Name = "PaymentManagementForm";
        Text = "Payment Management";
        Load += PaymentManagementForm_Load;
        panelTop.ResumeLayout(false);
        panelTop.PerformLayout();
        splitMain.Panel1.ResumeLayout(false);
        splitMain.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
        splitMain.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvPayments).EndInit();
        panelInput.ResumeLayout(false);
        panelInput.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numAmount).EndInit();
        ResumeLayout(false);
    }

    private Panel panelTop;
    private Label lblSearch;
    private TextBox txtSearch;
    private Button btnSearch;
    private Button btnAdd;
    private Button btnEdit;
    private Button btnDelete;
    private Button btnRefresh;
    private Button btnViewHistory;
    private SplitContainer splitMain;
    private DataGridView dgvPayments;
    private Panel panelInput;
    private Label lblInputTitle;
    private Label lblTenant;
    private ComboBox cmbTenant;
    private Label lblAmount;
    private NumericUpDown numAmount;
    private Label lblPaymentDate;
    private DateTimePicker dtpPaymentDate;
    private Label lblStatus;
    private ComboBox cmbStatus;
}
