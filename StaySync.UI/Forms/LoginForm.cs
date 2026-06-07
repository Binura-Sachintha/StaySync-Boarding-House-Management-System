using StaySync.Common;
using StaySync.Services;
using StaySync.UI.Helpers;

namespace StaySync.UI.Forms;

public partial class LoginForm : Form
{
    public LoginForm()
    {
        InitializeComponent();
        lblVersion.Text = $"Version {AppConstants.Version}";
        txtUsername.Text = SessionManager.GetRememberedUsername();
        chkRememberMe.Checked = !string.IsNullOrWhiteSpace(txtUsername.Text);
    }

    private void btnLogin_Click(object sender, EventArgs e)
    {
        var username = txtUsername.Text.Trim();
        var password = txtPassword.Text;

        if (!ValidationHelper.IsNotEmpty(username))
        {
            MessageBox.Show("Username is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtUsername.Focus();
            return;
        }

        if (!ValidationHelper.IsNotEmpty(password))
        {
            MessageBox.Show("Password is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtPassword.Focus();
            return;
        }

        var result = ServiceContainer.Instance.AuthService.Login(username, password, chkRememberMe.Checked);
        if (!result.Success)
        {
            MessageBox.Show(result.Message, "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            txtPassword.Clear();
            txtPassword.Focus();
            return;
        }

        Hide();
        using var mainForm = new MainForm();
        mainForm.ShowDialog();
        txtPassword.Clear();
        Show();
    }

    private void btnExit_Click(object sender, EventArgs e)
    {
        Application.Exit();
    }

    private void LoginForm_Load(object sender, EventArgs e)
    {
        AcceptButton = btnLogin;
    }
}
