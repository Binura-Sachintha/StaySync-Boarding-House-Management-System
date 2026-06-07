namespace StaySync.UI.Forms;

partial class LoginForm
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
        panelMain = new Panel();
        panelCard = new Panel();
        lblVersion = new Label();
        btnExit = new Button();
        btnLogin = new Button();
        chkRememberMe = new CheckBox();
        txtPassword = new TextBox();
        lblPassword = new Label();
        txtUsername = new TextBox();
        lblUsername = new Label();
        lblSubtitle = new Label();
        lblTitle = new Label();
        panelMain.SuspendLayout();
        panelCard.SuspendLayout();
        SuspendLayout();
        // 
        // panelMain
        // 
        panelMain.BackColor = Color.FromArgb(30, 58, 95);
        panelMain.Controls.Add(panelCard);
        panelMain.Dock = DockStyle.Fill;
        panelMain.Location = new Point(0, 0);
        panelMain.Name = "panelMain";
        panelMain.Size = new Size(484, 461);
        panelMain.TabIndex = 0;
        // 
        // panelCard
        // 
        panelCard.Anchor = AnchorStyles.None;
        panelCard.BackColor = Color.White;
        panelCard.Controls.Add(lblVersion);
        panelCard.Controls.Add(btnExit);
        panelCard.Controls.Add(btnLogin);
        panelCard.Controls.Add(chkRememberMe);
        panelCard.Controls.Add(txtPassword);
        panelCard.Controls.Add(lblPassword);
        panelCard.Controls.Add(txtUsername);
        panelCard.Controls.Add(lblUsername);
        panelCard.Controls.Add(lblSubtitle);
        panelCard.Controls.Add(lblTitle);
        panelCard.Location = new Point(42, 40);
        panelCard.Name = "panelCard";
        panelCard.Size = new Size(400, 380);
        panelCard.TabIndex = 0;
        // 
        // lblVersion
        // 
        lblVersion.AutoSize = true;
        lblVersion.ForeColor = Color.Gray;
        lblVersion.Location = new Point(24, 350);
        lblVersion.Name = "lblVersion";
        lblVersion.Size = new Size(54, 15);
        lblVersion.TabIndex = 9;
        lblVersion.Text = "Version 1";
        // 
        // btnExit
        // 
        btnExit.BackColor = Color.FromArgb(108, 117, 125);
        btnExit.FlatAppearance.BorderSize = 0;
        btnExit.FlatStyle = FlatStyle.Flat;
        btnExit.ForeColor = Color.White;
        btnExit.Location = new Point(210, 300);
        btnExit.Name = "btnExit";
        btnExit.Size = new Size(166, 36);
        btnExit.TabIndex = 8;
        btnExit.Text = "Exit";
        btnExit.UseVisualStyleBackColor = false;
        btnExit.Click += btnExit_Click;
        // 
        // btnLogin
        // 
        btnLogin.BackColor = Color.FromArgb(0, 123, 255);
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.ForeColor = Color.White;
        btnLogin.Location = new Point(24, 300);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(166, 36);
        btnLogin.TabIndex = 7;
        btnLogin.Text = "Login";
        btnLogin.UseVisualStyleBackColor = false;
        btnLogin.Click += btnLogin_Click;
        // 
        // chkRememberMe
        // 
        chkRememberMe.AutoSize = true;
        chkRememberMe.Location = new Point(24, 260);
        chkRememberMe.Name = "chkRememberMe";
        chkRememberMe.Size = new Size(104, 19);
        chkRememberMe.TabIndex = 6;
        chkRememberMe.Text = "Remember me";
        chkRememberMe.UseVisualStyleBackColor = true;
        // 
        // txtPassword
        // 
        txtPassword.Location = new Point(24, 220);
        txtPassword.Name = "txtPassword";
        txtPassword.PasswordChar = '●';
        txtPassword.Size = new Size(352, 23);
        txtPassword.TabIndex = 5;
        // 
        // lblPassword
        // 
        lblPassword.AutoSize = true;
        lblPassword.Location = new Point(24, 202);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(57, 15);
        lblPassword.TabIndex = 4;
        lblPassword.Text = "Password";
        // 
        // txtUsername
        // 
        txtUsername.Location = new Point(24, 160);
        txtUsername.Name = "txtUsername";
        txtUsername.Size = new Size(352, 23);
        txtUsername.TabIndex = 3;
        // 
        // lblUsername
        // 
        lblUsername.AutoSize = true;
        lblUsername.Location = new Point(24, 142);
        lblUsername.Name = "lblUsername";
        lblUsername.Size = new Size(60, 15);
        lblUsername.TabIndex = 2;
        lblUsername.Text = "Username";
        // 
        // lblSubtitle
        // 
        lblSubtitle.AutoSize = true;
        lblSubtitle.ForeColor = Color.Gray;
        lblSubtitle.Location = new Point(24, 72);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(267, 15);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "Smart Boarding House Management System";
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(30, 58, 95);
        lblTitle.Location = new Point(20, 28);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(125, 32);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "StaySync";
        // 
        // LoginForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(484, 461);
        Controls.Add(panelMain);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "StaySync - Login";
        Load += LoginForm_Load;
        panelMain.ResumeLayout(false);
        panelCard.ResumeLayout(false);
        panelCard.PerformLayout();
        ResumeLayout(false);
    }

    private Panel panelMain;
    private Panel panelCard;
    private Label lblTitle;
    private Label lblSubtitle;
    private Label lblUsername;
    private TextBox txtUsername;
    private Label lblPassword;
    private TextBox txtPassword;
    private CheckBox chkRememberMe;
    private Button btnLogin;
    private Button btnExit;
    private Label lblVersion;
}
