namespace StaySync.UI.Forms;

partial class TenantManagementForm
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
        btnExportCsv = new Button();
        btnImportCsv = new Button();
        btnViewDetails = new Button();
        btnRefresh = new Button();
        btnDelete = new Button();
        btnEdit = new Button();
        btnAdd = new Button();
        btnSearch = new Button();
        txtSearch = new TextBox();
        lblSearch = new Label();
        splitMain = new SplitContainer();
        dgvTenants = new DataGridView();
        panelInput = new Panel();
        dtpRegistrationDate = new DateTimePicker();
        lblRegistrationDate = new Label();
        cmbRoom = new ComboBox();
        lblRoom = new Label();
        txtAddress = new TextBox();
        lblAddress = new Label();
        txtPhone = new TextBox();
        lblPhone = new Label();
        txtNic = new TextBox();
        lblNic = new Label();
        txtFullName = new TextBox();
        lblFullName = new Label();
        lblInputTitle = new Label();
        panelTop.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
        splitMain.Panel1.SuspendLayout();
        splitMain.Panel2.SuspendLayout();
        splitMain.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvTenants).BeginInit();
        panelInput.SuspendLayout();
        SuspendLayout();
        // 
        // panelTop
        // 
        panelTop.Controls.Add(btnExportCsv);
        panelTop.Controls.Add(btnImportCsv);
        panelTop.Controls.Add(btnViewDetails);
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
        btnAdd.Size = new Size(75, 25);
        btnAdd.TabIndex = 3;
        btnAdd.Text = "Add";
        btnAdd.UseVisualStyleBackColor = true;
        btnAdd.Click += btnAdd_Click;
        // 
        // btnEdit
        // 
        btnEdit.Location = new Point(411, 11);
        btnEdit.Name = "btnEdit";
        btnEdit.Size = new Size(75, 25);
        btnEdit.TabIndex = 4;
        btnEdit.Text = "Edit";
        btnEdit.UseVisualStyleBackColor = true;
        btnEdit.Click += btnEdit_Click;
        // 
        // btnDelete
        // 
        btnDelete.Location = new Point(492, 11);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(75, 25);
        btnDelete.TabIndex = 5;
        btnDelete.Text = "Delete";
        btnDelete.UseVisualStyleBackColor = true;
        btnDelete.Click += btnDelete_Click;
        // 
        // btnRefresh
        // 
        btnRefresh.Location = new Point(573, 11);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(75, 25);
        btnRefresh.TabIndex = 6;
        btnRefresh.Text = "Refresh";
        btnRefresh.UseVisualStyleBackColor = true;
        btnRefresh.Click += btnRefresh_Click;
        // 
        // btnViewDetails
        // 
        btnViewDetails.Location = new Point(654, 11);
        btnViewDetails.Name = "btnViewDetails";
        btnViewDetails.Size = new Size(90, 25);
        btnViewDetails.TabIndex = 7;
        btnViewDetails.Text = "View Details";
        btnViewDetails.UseVisualStyleBackColor = true;
        btnViewDetails.Click += btnViewDetails_Click;
        // 
        // btnImportCsv
        // 
        btnImportCsv.Location = new Point(750, 11);
        btnImportCsv.Name = "btnImportCsv";
        btnImportCsv.Size = new Size(90, 25);
        btnImportCsv.TabIndex = 8;
        btnImportCsv.Text = "Import CSV";
        btnImportCsv.UseVisualStyleBackColor = true;
        btnImportCsv.Click += btnImportCsv_Click;
        // 
        // btnExportCsv
        // 
        btnExportCsv.Location = new Point(846, 11);
        btnExportCsv.Name = "btnExportCsv";
        btnExportCsv.Size = new Size(90, 25);
        btnExportCsv.TabIndex = 9;
        btnExportCsv.Text = "Export CSV";
        btnExportCsv.UseVisualStyleBackColor = true;
        btnExportCsv.Click += btnExportCsv_Click;
        // 
        // splitMain
        // 
        splitMain.Dock = DockStyle.Fill;
        splitMain.Location = new Point(0, 48);
        splitMain.Name = "splitMain";
        // 
        // splitMain.Panel1
        // 
        splitMain.Panel1.Controls.Add(dgvTenants);
        // 
        // splitMain.Panel2
        // 
        splitMain.Panel2.Controls.Add(panelInput);
        splitMain.Size = new Size(900, 552);
        splitMain.SplitterDistance = 580;
        splitMain.TabIndex = 1;
        // 
        // dgvTenants
        // 
        dgvTenants.Dock = DockStyle.Fill;
        dgvTenants.Location = new Point(0, 0);
        dgvTenants.Name = "dgvTenants";
        dgvTenants.Size = new Size(580, 552);
        dgvTenants.TabIndex = 0;
        dgvTenants.SelectionChanged += dgvTenants_SelectionChanged;
        // 
        // panelInput
        // 
        panelInput.Controls.Add(dtpRegistrationDate);
        panelInput.Controls.Add(lblRegistrationDate);
        panelInput.Controls.Add(cmbRoom);
        panelInput.Controls.Add(lblRoom);
        panelInput.Controls.Add(txtAddress);
        panelInput.Controls.Add(lblAddress);
        panelInput.Controls.Add(txtPhone);
        panelInput.Controls.Add(lblPhone);
        panelInput.Controls.Add(txtNic);
        panelInput.Controls.Add(lblNic);
        panelInput.Controls.Add(txtFullName);
        panelInput.Controls.Add(lblFullName);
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
        lblInputTitle.Size = new Size(109, 20);
        lblInputTitle.TabIndex = 0;
        lblInputTitle.Text = "Tenant Details";
        // 
        // lblFullName
        // 
        lblFullName.AutoSize = true;
        lblFullName.Location = new Point(12, 48);
        lblFullName.Name = "lblFullName";
        lblFullName.Size = new Size(61, 15);
        lblFullName.TabIndex = 1;
        lblFullName.Text = "Full Name";
        // 
        // txtFullName
        // 
        txtFullName.Location = new Point(12, 66);
        txtFullName.Name = "txtFullName";
        txtFullName.Size = new Size(280, 23);
        txtFullName.TabIndex = 2;
        // 
        // lblNic
        // 
        lblNic.AutoSize = true;
        lblNic.Location = new Point(12, 98);
        lblNic.Name = "lblNic";
        lblNic.Size = new Size(76, 15);
        lblNic.TabIndex = 3;
        lblNic.Text = "NIC/Passport";
        // 
        // txtNic
        // 
        txtNic.Location = new Point(12, 116);
        txtNic.Name = "txtNic";
        txtNic.Size = new Size(280, 23);
        txtNic.TabIndex = 4;
        // 
        // lblPhone
        // 
        lblPhone.AutoSize = true;
        lblPhone.Location = new Point(12, 148);
        lblPhone.Name = "lblPhone";
        lblPhone.Size = new Size(41, 15);
        lblPhone.TabIndex = 5;
        lblPhone.Text = "Phone";
        // 
        // txtPhone
        // 
        txtPhone.Location = new Point(12, 166);
        txtPhone.Name = "txtPhone";
        txtPhone.Size = new Size(280, 23);
        txtPhone.TabIndex = 6;
        // 
        // lblAddress
        // 
        lblAddress.AutoSize = true;
        lblAddress.Location = new Point(12, 198);
        lblAddress.Name = "lblAddress";
        lblAddress.Size = new Size(49, 15);
        lblAddress.TabIndex = 7;
        lblAddress.Text = "Address";
        // 
        // txtAddress
        // 
        txtAddress.Location = new Point(12, 216);
        txtAddress.Multiline = true;
        txtAddress.Name = "txtAddress";
        txtAddress.Size = new Size(280, 60);
        txtAddress.TabIndex = 8;
        // 
        // lblRoom
        // 
        lblRoom.AutoSize = true;
        lblRoom.Location = new Point(12, 286);
        lblRoom.Name = "lblRoom";
        lblRoom.Size = new Size(38, 15);
        lblRoom.TabIndex = 9;
        lblRoom.Text = "Room";
        // 
        // cmbRoom
        // 
        cmbRoom.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbRoom.Location = new Point(12, 304);
        cmbRoom.Name = "cmbRoom";
        cmbRoom.Size = new Size(280, 23);
        cmbRoom.TabIndex = 10;
        // 
        // lblRegistrationDate
        // 
        lblRegistrationDate.AutoSize = true;
        lblRegistrationDate.Location = new Point(12, 336);
        lblRegistrationDate.Name = "lblRegistrationDate";
        lblRegistrationDate.Size = new Size(100, 15);
        lblRegistrationDate.TabIndex = 11;
        lblRegistrationDate.Text = "Registration Date";
        // 
        // dtpRegistrationDate
        // 
        dtpRegistrationDate.Location = new Point(12, 354);
        dtpRegistrationDate.Name = "dtpRegistrationDate";
        dtpRegistrationDate.Size = new Size(280, 23);
        dtpRegistrationDate.TabIndex = 12;
        // 
        // TenantManagementForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 600);
        Controls.Add(splitMain);
        Controls.Add(panelTop);
        FormBorderStyle = FormBorderStyle.None;
        Name = "TenantManagementForm";
        Text = "Tenant Management";
        Load += TenantManagementForm_Load;
        panelTop.ResumeLayout(false);
        panelTop.PerformLayout();
        splitMain.Panel1.ResumeLayout(false);
        splitMain.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
        splitMain.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvTenants).EndInit();
        panelInput.ResumeLayout(false);
        panelInput.PerformLayout();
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
    private Button btnViewDetails;
    private Button btnImportCsv;
    private Button btnExportCsv;
    private SplitContainer splitMain;
    private DataGridView dgvTenants;
    private Panel panelInput;
    private Label lblInputTitle;
    private Label lblFullName;
    private TextBox txtFullName;
    private Label lblNic;
    private TextBox txtNic;
    private Label lblPhone;
    private TextBox txtPhone;
    private Label lblAddress;
    private TextBox txtAddress;
    private Label lblRoom;
    private ComboBox cmbRoom;
    private Label lblRegistrationDate;
    private DateTimePicker dtpRegistrationDate;
}
