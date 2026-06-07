namespace StaySync.UI.Forms;

partial class RoomManagementForm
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
        btnRefresh = new Button();
        btnDelete = new Button();
        btnEdit = new Button();
        btnAdd = new Button();
        btnSearch = new Button();
        txtSearch = new TextBox();
        lblSearch = new Label();
        splitMain = new SplitContainer();
        dgvRooms = new DataGridView();
        panelInput = new Panel();
        cmbStatus = new ComboBox();
        lblStatus = new Label();
        numMonthlyRent = new NumericUpDown();
        lblMonthlyRent = new Label();
        numCapacity = new NumericUpDown();
        lblCapacity = new Label();
        txtRoomNumber = new TextBox();
        lblRoomNumber = new Label();
        lblInputTitle = new Label();
        panelTop.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
        splitMain.Panel1.SuspendLayout();
        splitMain.Panel2.SuspendLayout();
        splitMain.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvRooms).BeginInit();
        panelInput.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numMonthlyRent).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numCapacity).BeginInit();
        SuspendLayout();
        // 
        // panelTop
        // 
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
        // splitMain
        // 
        splitMain.Dock = DockStyle.Fill;
        splitMain.Location = new Point(0, 48);
        splitMain.Name = "splitMain";
        splitMain.Panel1.Controls.Add(dgvRooms);
        splitMain.Panel2.Controls.Add(panelInput);
        splitMain.Size = new Size(900, 552);
        splitMain.SplitterDistance = 580;
        splitMain.TabIndex = 1;
        // 
        // dgvRooms
        // 
        dgvRooms.Dock = DockStyle.Fill;
        dgvRooms.Location = new Point(0, 0);
        dgvRooms.Name = "dgvRooms";
        dgvRooms.Size = new Size(580, 552);
        dgvRooms.TabIndex = 0;
        dgvRooms.SelectionChanged += dgvRooms_SelectionChanged;
        // 
        // panelInput
        // 
        panelInput.Controls.Add(cmbStatus);
        panelInput.Controls.Add(lblStatus);
        panelInput.Controls.Add(numMonthlyRent);
        panelInput.Controls.Add(lblMonthlyRent);
        panelInput.Controls.Add(numCapacity);
        panelInput.Controls.Add(lblCapacity);
        panelInput.Controls.Add(txtRoomNumber);
        panelInput.Controls.Add(lblRoomNumber);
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
        lblInputTitle.Size = new Size(100, 20);
        lblInputTitle.TabIndex = 0;
        lblInputTitle.Text = "Room Details";
        // 
        // lblRoomNumber
        // 
        lblRoomNumber.AutoSize = true;
        lblRoomNumber.Location = new Point(12, 48);
        lblRoomNumber.Name = "lblRoomNumber";
        lblRoomNumber.Size = new Size(84, 15);
        lblRoomNumber.TabIndex = 1;
        lblRoomNumber.Text = "Room Number";
        // 
        // txtRoomNumber
        // 
        txtRoomNumber.Location = new Point(12, 66);
        txtRoomNumber.Name = "txtRoomNumber";
        txtRoomNumber.Size = new Size(280, 23);
        txtRoomNumber.TabIndex = 2;
        // 
        // lblCapacity
        // 
        lblCapacity.AutoSize = true;
        lblCapacity.Location = new Point(12, 98);
        lblCapacity.Name = "lblCapacity";
        lblCapacity.Size = new Size(53, 15);
        lblCapacity.TabIndex = 3;
        lblCapacity.Text = "Capacity";
        // 
        // numCapacity
        // 
        numCapacity.Location = new Point(12, 116);
        numCapacity.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
        numCapacity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        numCapacity.Name = "numCapacity";
        numCapacity.Size = new Size(280, 23);
        numCapacity.TabIndex = 4;
        numCapacity.Value = new decimal(new int[] { 1, 0, 0, 0 });
        // 
        // lblMonthlyRent
        // 
        lblMonthlyRent.AutoSize = true;
        lblMonthlyRent.Location = new Point(12, 148);
        lblMonthlyRent.Name = "lblMonthlyRent";
        lblMonthlyRent.Size = new Size(77, 15);
        lblMonthlyRent.TabIndex = 5;
        lblMonthlyRent.Text = "Monthly Rent";
        // 
        // numMonthlyRent
        // 
        numMonthlyRent.DecimalPlaces = 2;
        numMonthlyRent.Location = new Point(12, 166);
        numMonthlyRent.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        numMonthlyRent.Name = "numMonthlyRent";
        numMonthlyRent.Size = new Size(280, 23);
        numMonthlyRent.TabIndex = 6;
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
        // RoomManagementForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 600);
        Controls.Add(splitMain);
        Controls.Add(panelTop);
        FormBorderStyle = FormBorderStyle.None;
        Name = "RoomManagementForm";
        Text = "Room Management";
        Load += RoomManagementForm_Load;
        panelTop.ResumeLayout(false);
        panelTop.PerformLayout();
        splitMain.Panel1.ResumeLayout(false);
        splitMain.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
        splitMain.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvRooms).EndInit();
        panelInput.ResumeLayout(false);
        panelInput.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numMonthlyRent).EndInit();
        ((System.ComponentModel.ISupportInitialize)numCapacity).EndInit();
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
    private SplitContainer splitMain;
    private DataGridView dgvRooms;
    private Panel panelInput;
    private Label lblInputTitle;
    private Label lblRoomNumber;
    private TextBox txtRoomNumber;
    private Label lblCapacity;
    private NumericUpDown numCapacity;
    private Label lblMonthlyRent;
    private NumericUpDown numMonthlyRent;
    private Label lblStatus;
    private ComboBox cmbStatus;
}
