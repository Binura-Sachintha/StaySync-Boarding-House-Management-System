using StaySync.UI.Helpers;

namespace StaySync.UI.Forms;

partial class MainForm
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
        panelSidebar = new Panel();
        btnLogout = new Button();
        btnSettings = new Button();
        btnReports = new Button();
        btnComplaints = new Button();
        btnPayments = new Button();
        btnRooms = new Button();
        btnTenants = new Button();
        btnDashboard = new Button();
        lblAppName = new Label();
        panelHeader = new Panel();
        lblUserInfo = new Label();
        lblPageTitle = new Label();
        panelContent = new Panel();
        panelSidebar.SuspendLayout();
        panelHeader.SuspendLayout();
        SuspendLayout();
        // 
        // panelSidebar
        // 
        panelSidebar.BackColor = UiStyleHelper.SidebarColor;
        panelSidebar.Controls.Add(btnLogout);
        panelSidebar.Controls.Add(btnSettings);
        panelSidebar.Controls.Add(btnReports);
        panelSidebar.Controls.Add(btnComplaints);
        panelSidebar.Controls.Add(btnPayments);
        panelSidebar.Controls.Add(btnRooms);
        panelSidebar.Controls.Add(btnTenants);
        panelSidebar.Controls.Add(btnDashboard);
        panelSidebar.Controls.Add(lblAppName);
        panelSidebar.Dock = DockStyle.Left;
        panelSidebar.Location = new Point(0, 0);
        panelSidebar.Name = "panelSidebar";
        panelSidebar.Size = new Size(220, 661);
        panelSidebar.TabIndex = 0;
        // 
        // btnLogout
        // 
        btnLogout.Dock = DockStyle.Bottom;
        btnLogout.Location = new Point(0, 617);
        btnLogout.Name = "btnLogout";
        btnLogout.Size = new Size(220, 44);
        btnLogout.TabIndex = 8;
        btnLogout.Text = "  Logout";
        btnLogout.UseVisualStyleBackColor = true;
        btnLogout.Click += btnLogout_Click;
        // 
        // btnSettings
        // 
        btnSettings.Location = new Point(0, 316);
        btnSettings.Name = "btnSettings";
        btnSettings.Size = new Size(220, 44);
        btnSettings.TabIndex = 7;
        btnSettings.Text = "  Settings";
        btnSettings.UseVisualStyleBackColor = true;
        btnSettings.Click += btnSettings_Click;
        // 
        // btnReports
        // 
        btnReports.Location = new Point(0, 272);
        btnReports.Name = "btnReports";
        btnReports.Size = new Size(220, 44);
        btnReports.TabIndex = 6;
        btnReports.Text = "  Reports";
        btnReports.UseVisualStyleBackColor = true;
        btnReports.Click += btnReports_Click;
        // 
        // btnComplaints
        // 
        btnComplaints.Location = new Point(0, 228);
        btnComplaints.Name = "btnComplaints";
        btnComplaints.Size = new Size(220, 44);
        btnComplaints.TabIndex = 5;
        btnComplaints.Text = "  Complaints";
        btnComplaints.UseVisualStyleBackColor = true;
        btnComplaints.Click += btnComplaints_Click;
        // 
        // btnPayments
        // 
        btnPayments.Location = new Point(0, 184);
        btnPayments.Name = "btnPayments";
        btnPayments.Size = new Size(220, 44);
        btnPayments.TabIndex = 4;
        btnPayments.Text = "  Payments";
        btnPayments.UseVisualStyleBackColor = true;
        btnPayments.Click += btnPayments_Click;
        // 
        // btnRooms
        // 
        btnRooms.Location = new Point(0, 140);
        btnRooms.Name = "btnRooms";
        btnRooms.Size = new Size(220, 44);
        btnRooms.TabIndex = 3;
        btnRooms.Text = "  Rooms";
        btnRooms.UseVisualStyleBackColor = true;
        btnRooms.Click += btnRooms_Click;
        // 
        // btnTenants
        // 
        btnTenants.Location = new Point(0, 96);
        btnTenants.Name = "btnTenants";
        btnTenants.Size = new Size(220, 44);
        btnTenants.TabIndex = 2;
        btnTenants.Text = "  Tenants";
        btnTenants.UseVisualStyleBackColor = true;
        btnTenants.Click += btnTenants_Click;
        // 
        // btnDashboard
        // 
        btnDashboard.Location = new Point(0, 52);
        btnDashboard.Name = "btnDashboard";
        btnDashboard.Size = new Size(220, 44);
        btnDashboard.TabIndex = 1;
        btnDashboard.Text = "  Dashboard";
        btnDashboard.UseVisualStyleBackColor = true;
        btnDashboard.Click += btnDashboard_Click;
        // 
        // lblAppName
        // 
        lblAppName.Dock = DockStyle.Top;
        lblAppName.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblAppName.ForeColor = Color.White;
        lblAppName.Location = new Point(0, 0);
        lblAppName.Name = "lblAppName";
        lblAppName.Padding = new Padding(12, 12, 0, 0);
        lblAppName.Size = new Size(220, 52);
        lblAppName.TabIndex = 0;
        lblAppName.Text = "StaySync";
        // 
        // panelHeader
        // 
        panelHeader.BackColor = UiStyleHelper.HeaderColor;
        panelHeader.Controls.Add(lblUserInfo);
        panelHeader.Controls.Add(lblPageTitle);
        panelHeader.Dock = DockStyle.Top;
        panelHeader.Location = new Point(220, 0);
        panelHeader.Name = "panelHeader";
        panelHeader.Size = new Size(864, 56);
        panelHeader.TabIndex = 1;
        // 
        // lblUserInfo
        // 
        lblUserInfo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblUserInfo.AutoSize = true;
        lblUserInfo.Location = new Point(680, 20);
        lblUserInfo.Name = "lblUserInfo";
        lblUserInfo.Size = new Size(72, 15);
        lblUserInfo.TabIndex = 1;
        lblUserInfo.Text = "Signed in as";
        // 
        // lblPageTitle
        // 
        lblPageTitle.AutoSize = true;
        lblPageTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblPageTitle.Location = new Point(16, 16);
        lblPageTitle.Name = "lblPageTitle";
        lblPageTitle.Size = new Size(99, 25);
        lblPageTitle.TabIndex = 0;
        lblPageTitle.Text = "Dashboard";
        // 
        // panelContent
        // 
        panelContent.BackColor = Color.FromArgb(245, 247, 250);
        panelContent.Dock = DockStyle.Fill;
        panelContent.Location = new Point(220, 56);
        panelContent.Name = "panelContent";
        panelContent.Size = new Size(864, 605);
        panelContent.TabIndex = 2;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1084, 661);
        Controls.Add(panelContent);
        Controls.Add(panelHeader);
        Controls.Add(panelSidebar);
        MinimumSize = new Size(1000, 600);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "StaySync - Boarding House Management";
        panelSidebar.ResumeLayout(false);
        panelHeader.ResumeLayout(false);
        panelHeader.PerformLayout();
        ResumeLayout(false);

        UiStyleHelper.StyleSidebarButton(btnDashboard);
        UiStyleHelper.StyleSidebarButton(btnTenants);
        UiStyleHelper.StyleSidebarButton(btnRooms);
        UiStyleHelper.StyleSidebarButton(btnPayments);
        UiStyleHelper.StyleSidebarButton(btnComplaints);
        UiStyleHelper.StyleSidebarButton(btnReports);
        UiStyleHelper.StyleSidebarButton(btnSettings);
        UiStyleHelper.StyleSidebarButton(btnLogout);
    }

    private Panel panelSidebar;
    private Label lblAppName;
    private Button btnDashboard;
    private Button btnTenants;
    private Button btnRooms;
    private Button btnPayments;
    private Button btnComplaints;
    private Button btnReports;
    private Button btnSettings;
    private Button btnLogout;
    private Panel panelHeader;
    private Label lblPageTitle;
    private Label lblUserInfo;
    private Panel panelContent;
}
