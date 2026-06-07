namespace StaySync.UI.Forms;

partial class SettingsForm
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
        tabControl = new TabControl();
        tabApplication = new TabPage();
        btnApplyTheme = new Button();
        cmbTheme = new ComboBox();
        lblTheme = new Label();
        lblDatabasePathValue = new Label();
        lblDatabasePath = new Label();
        lblVersionValue = new Label();
        lblVersion = new Label();
        lblAppNameValue = new Label();
        lblAppName = new Label();
        tabBackup = new TabPage();
        lblBackupStatus = new Label();
        btnRestore = new Button();
        btnBackup = new Button();
        tabAccount = new TabPage();
        btnUpdateAccount = new Button();
        txtConfirmPassword = new TextBox();
        lblConfirmPassword = new Label();
        txtNewPassword = new TextBox();
        lblNewPassword = new Label();
        txtNewUsername = new TextBox();
        lblNewUsername = new Label();
        txtCurrentPassword = new TextBox();
        lblCurrentPassword = new Label();
        txtCurrentUsername = new TextBox();
        lblCurrentUsername = new Label();
        lblAccountTitle = new Label();
        tabControl.SuspendLayout();
        tabApplication.SuspendLayout();
        tabBackup.SuspendLayout();
        tabAccount.SuspendLayout();
        SuspendLayout();
        // 
        // tabControl
        // 
        tabControl.Controls.Add(tabApplication);
        tabControl.Controls.Add(tabBackup);
        tabControl.Controls.Add(tabAccount);
        tabControl.Dock = DockStyle.Fill;
        tabControl.Location = new Point(0, 0);
        tabControl.Name = "tabControl";
        tabControl.SelectedIndex = 0;
        tabControl.Size = new Size(800, 600);
        tabControl.TabIndex = 0;
        // 
        // tabApplication
        // 
        tabApplication.Controls.Add(btnApplyTheme);
        tabApplication.Controls.Add(cmbTheme);
        tabApplication.Controls.Add(lblTheme);
        tabApplication.Controls.Add(lblDatabasePathValue);
        tabApplication.Controls.Add(lblDatabasePath);
        tabApplication.Controls.Add(lblVersionValue);
        tabApplication.Controls.Add(lblVersion);
        tabApplication.Controls.Add(lblAppNameValue);
        tabApplication.Controls.Add(lblAppName);
        tabApplication.Location = new Point(4, 24);
        tabApplication.Name = "tabApplication";
        tabApplication.Padding = new Padding(16);
        tabApplication.Size = new Size(792, 572);
        tabApplication.TabIndex = 0;
        tabApplication.Text = "Application";
        tabApplication.UseVisualStyleBackColor = true;
        // 
        // lblAppName
        // 
        lblAppName.AutoSize = true;
        lblAppName.Location = new Point(19, 19);
        lblAppName.Name = "lblAppName";
        lblAppName.Size = new Size(62, 15);
        lblAppName.TabIndex = 0;
        lblAppName.Text = "Application";
        // 
        // lblAppNameValue
        // 
        lblAppNameValue.AutoSize = true;
        lblAppNameValue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblAppNameValue.Location = new Point(140, 17);
        lblAppNameValue.Name = "lblAppNameValue";
        lblAppNameValue.Size = new Size(68, 19);
        lblAppNameValue.TabIndex = 1;
        lblAppNameValue.Text = "StaySync";
        // 
        // lblVersion
        // 
        lblVersion.AutoSize = true;
        lblVersion.Location = new Point(19, 52);
        lblVersion.Name = "lblVersion";
        lblVersion.Size = new Size(45, 15);
        lblVersion.TabIndex = 2;
        lblVersion.Text = "Version";
        // 
        // lblVersionValue
        // 
        lblVersionValue.AutoSize = true;
        lblVersionValue.Location = new Point(140, 52);
        lblVersionValue.Name = "lblVersionValue";
        lblVersionValue.Size = new Size(34, 15);
        lblVersionValue.TabIndex = 3;
        lblVersionValue.Text = "1.0.0";
        // 
        // lblDatabasePath
        // 
        lblDatabasePath.AutoSize = true;
        lblDatabasePath.Location = new Point(19, 84);
        lblDatabasePath.Name = "lblDatabasePath";
        lblDatabasePath.Size = new Size(86, 15);
        lblDatabasePath.TabIndex = 4;
        lblDatabasePath.Text = "Database Path";
        // 
        // lblDatabasePathValue
        // 
        lblDatabasePathValue.AutoSize = true;
        lblDatabasePathValue.Location = new Point(140, 84);
        lblDatabasePathValue.MaximumSize = new Size(600, 0);
        lblDatabasePathValue.Name = "lblDatabasePathValue";
        lblDatabasePathValue.Size = new Size(10, 15);
        lblDatabasePathValue.TabIndex = 5;
        lblDatabasePathValue.Text = "-";
        // 
        // lblTheme
        // 
        lblTheme.AutoSize = true;
        lblTheme.Location = new Point(19, 124);
        lblTheme.Name = "lblTheme";
        lblTheme.Size = new Size(42, 15);
        lblTheme.TabIndex = 6;
        lblTheme.Text = "Theme";
        // 
        // cmbTheme
        // 
        cmbTheme.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTheme.Location = new Point(140, 120);
        cmbTheme.Name = "cmbTheme";
        cmbTheme.Size = new Size(200, 23);
        cmbTheme.TabIndex = 7;
        // 
        // btnApplyTheme
        // 
        btnApplyTheme.Location = new Point(352, 118);
        btnApplyTheme.Name = "btnApplyTheme";
        btnApplyTheme.Size = new Size(120, 27);
        btnApplyTheme.TabIndex = 8;
        btnApplyTheme.Text = "Apply Theme";
        btnApplyTheme.UseVisualStyleBackColor = true;
        btnApplyTheme.Click += btnApplyTheme_Click;
        // 
        // tabBackup
        // 
        tabBackup.Controls.Add(lblBackupStatus);
        tabBackup.Controls.Add(btnRestore);
        tabBackup.Controls.Add(btnBackup);
        tabBackup.Location = new Point(4, 24);
        tabBackup.Name = "tabBackup";
        tabBackup.Padding = new Padding(16);
        tabBackup.Size = new Size(792, 572);
        tabBackup.TabIndex = 1;
        tabBackup.Text = "Backup";
        tabBackup.UseVisualStyleBackColor = true;
        // 
        // btnBackup
        // 
        btnBackup.Location = new Point(19, 19);
        btnBackup.Name = "btnBackup";
        btnBackup.Size = new Size(180, 36);
        btnBackup.TabIndex = 0;
        btnBackup.Text = "Backup Database";
        btnBackup.UseVisualStyleBackColor = true;
        btnBackup.Click += btnBackup_Click;
        // 
        // btnRestore
        // 
        btnRestore.Location = new Point(212, 19);
        btnRestore.Name = "btnRestore";
        btnRestore.Size = new Size(180, 36);
        btnRestore.TabIndex = 1;
        btnRestore.Text = "Restore Database";
        btnRestore.UseVisualStyleBackColor = true;
        btnRestore.Click += btnRestore_Click;
        // 
        // lblBackupStatus
        // 
        lblBackupStatus.AutoSize = true;
        lblBackupStatus.Location = new Point(19, 68);
        lblBackupStatus.MaximumSize = new Size(700, 0);
        lblBackupStatus.Name = "lblBackupStatus";
        lblBackupStatus.Size = new Size(161, 15);
        lblBackupStatus.TabIndex = 2;
        lblBackupStatus.Text = "No backup operation performed.";
        // 
        // tabAccount
        // 
        tabAccount.Controls.Add(btnUpdateAccount);
        tabAccount.Controls.Add(txtConfirmPassword);
        tabAccount.Controls.Add(lblConfirmPassword);
        tabAccount.Controls.Add(txtNewPassword);
        tabAccount.Controls.Add(lblNewPassword);
        tabAccount.Controls.Add(txtNewUsername);
        tabAccount.Controls.Add(lblNewUsername);
        tabAccount.Controls.Add(txtCurrentPassword);
        tabAccount.Controls.Add(lblCurrentPassword);
        tabAccount.Controls.Add(txtCurrentUsername);
        tabAccount.Controls.Add(lblCurrentUsername);
        tabAccount.Controls.Add(lblAccountTitle);
        tabAccount.Location = new Point(4, 24);
        tabAccount.Name = "tabAccount";
        tabAccount.Padding = new Padding(16);
        tabAccount.Size = new Size(792, 572);
        tabAccount.TabIndex = 2;
        tabAccount.Text = "Account";
        tabAccount.UseVisualStyleBackColor = true;
        // 
        // lblAccountTitle
        // 
        lblAccountTitle.AutoSize = true;
        lblAccountTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblAccountTitle.Location = new Point(19, 19);
        lblAccountTitle.Name = "lblAccountTitle";
        lblAccountTitle.Size = new Size(119, 20);
        lblAccountTitle.TabIndex = 0;
        lblAccountTitle.Text = "Account Settings";
        // 
        // lblCurrentUsername
        // 
        lblCurrentUsername.AutoSize = true;
        lblCurrentUsername.Location = new Point(19, 56);
        lblCurrentUsername.Name = "lblCurrentUsername";
        lblCurrentUsername.Size = new Size(107, 15);
        lblCurrentUsername.TabIndex = 1;
        lblCurrentUsername.Text = "Current Username";
        // 
        // txtCurrentUsername
        // 
        txtCurrentUsername.Location = new Point(180, 52);
        txtCurrentUsername.Name = "txtCurrentUsername";
        txtCurrentUsername.Size = new Size(280, 23);
        txtCurrentUsername.TabIndex = 2;
        // 
        // lblCurrentPassword
        // 
        lblCurrentPassword.AutoSize = true;
        lblCurrentPassword.Location = new Point(19, 92);
        lblCurrentPassword.Name = "lblCurrentPassword";
        lblCurrentPassword.Size = new Size(103, 15);
        lblCurrentPassword.TabIndex = 3;
        lblCurrentPassword.Text = "Current Password";
        // 
        // txtCurrentPassword
        // 
        txtCurrentPassword.Location = new Point(180, 88);
        txtCurrentPassword.Name = "txtCurrentPassword";
        txtCurrentPassword.PasswordChar = '●';
        txtCurrentPassword.Size = new Size(280, 23);
        txtCurrentPassword.TabIndex = 4;
        // 
        // lblNewUsername
        // 
        lblNewUsername.AutoSize = true;
        lblNewUsername.Location = new Point(19, 128);
        lblNewUsername.Name = "lblNewUsername";
        lblNewUsername.Size = new Size(84, 15);
        lblNewUsername.TabIndex = 5;
        lblNewUsername.Text = "New Username";
        // 
        // txtNewUsername
        // 
        txtNewUsername.Location = new Point(180, 124);
        txtNewUsername.Name = "txtNewUsername";
        txtNewUsername.Size = new Size(280, 23);
        txtNewUsername.TabIndex = 6;
        // 
        // lblNewPassword
        // 
        lblNewPassword.AutoSize = true;
        lblNewPassword.Location = new Point(19, 164);
        lblNewPassword.Name = "lblNewPassword";
        lblNewPassword.Size = new Size(80, 15);
        lblNewPassword.TabIndex = 7;
        lblNewPassword.Text = "New Password";
        // 
        // txtNewPassword
        // 
        txtNewPassword.Location = new Point(180, 160);
        txtNewPassword.Name = "txtNewPassword";
        txtNewPassword.PasswordChar = '●';
        txtNewPassword.Size = new Size(280, 23);
        txtNewPassword.TabIndex = 8;
        // 
        // lblConfirmPassword
        // 
        lblConfirmPassword.AutoSize = true;
        lblConfirmPassword.Location = new Point(19, 200);
        lblConfirmPassword.Name = "lblConfirmPassword";
        lblConfirmPassword.Size = new Size(107, 15);
        lblConfirmPassword.TabIndex = 9;
        lblConfirmPassword.Text = "Confirm Password";
        // 
        // txtConfirmPassword
        // 
        txtConfirmPassword.Location = new Point(180, 196);
        txtConfirmPassword.Name = "txtConfirmPassword";
        txtConfirmPassword.PasswordChar = '●';
        txtConfirmPassword.Size = new Size(280, 23);
        txtConfirmPassword.TabIndex = 10;
        // 
        // btnUpdateAccount
        // 
        btnUpdateAccount.Location = new Point(180, 236);
        btnUpdateAccount.Name = "btnUpdateAccount";
        btnUpdateAccount.Size = new Size(180, 32);
        btnUpdateAccount.TabIndex = 11;
        btnUpdateAccount.Text = "Update Account";
        btnUpdateAccount.UseVisualStyleBackColor = true;
        btnUpdateAccount.Click += btnUpdateAccount_Click;
        // 
        // SettingsForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 600);
        Controls.Add(tabControl);
        FormBorderStyle = FormBorderStyle.None;
        Name = "SettingsForm";
        Text = "Settings";
        Load += SettingsForm_Load;
        tabControl.ResumeLayout(false);
        tabApplication.ResumeLayout(false);
        tabApplication.PerformLayout();
        tabBackup.ResumeLayout(false);
        tabBackup.PerformLayout();
        tabAccount.ResumeLayout(false);
        tabAccount.PerformLayout();
        ResumeLayout(false);
    }

    private TabControl tabControl;
    private TabPage tabApplication;
    private Label lblAppName;
    private Label lblAppNameValue;
    private Label lblVersion;
    private Label lblVersionValue;
    private Label lblDatabasePath;
    private Label lblDatabasePathValue;
    private Label lblTheme;
    private ComboBox cmbTheme;
    private Button btnApplyTheme;
    private TabPage tabBackup;
    private Button btnBackup;
    private Button btnRestore;
    private Label lblBackupStatus;
    private TabPage tabAccount;
    private Label lblAccountTitle;
    private Label lblCurrentUsername;
    private TextBox txtCurrentUsername;
    private Label lblCurrentPassword;
    private TextBox txtCurrentPassword;
    private Label lblNewUsername;
    private TextBox txtNewUsername;
    private Label lblNewPassword;
    private TextBox txtNewPassword;
    private Label lblConfirmPassword;
    private TextBox txtConfirmPassword;
    private Button btnUpdateAccount;
}
