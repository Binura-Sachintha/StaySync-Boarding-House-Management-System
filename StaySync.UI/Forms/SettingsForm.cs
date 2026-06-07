using StaySync.Common;
using StaySync.Models;
using StaySync.Services;
using StaySync.UI.Helpers;

namespace StaySync.UI.Forms;

public partial class SettingsForm : Form
{
    public SettingsForm()
    {
        InitializeComponent();
        UiStyleHelper.StylePrimaryButton(btnApplyTheme);
        UiStyleHelper.StylePrimaryButton(btnBackup);
        UiStyleHelper.StylePrimaryButton(btnRestore);
        UiStyleHelper.StylePrimaryButton(btnUpdateAccount);
        cmbTheme.DataSource = Enum.GetValues(typeof(AppTheme));
    }

    private void SettingsForm_Load(object sender, EventArgs e)
    {
        lblAppNameValue.Text = AppConstants.AppName;
        lblVersionValue.Text = AppConstants.Version;
        lblDatabasePathValue.Text = AppPaths.GetDatabasePath();

        var settings = SettingsHelper.Load();
        cmbTheme.SelectedItem = settings.Theme;

        txtCurrentUsername.Text = SessionManager.CurrentUser?.Username ?? string.Empty;
    }

    private void btnApplyTheme_Click(object sender, EventArgs e)
    {
        if (cmbTheme.SelectedItem is not AppTheme theme)
        {
            return;
        }

        var settings = SettingsHelper.Load();
        settings.Theme = theme;
        SettingsHelper.Save(settings);

        var parent = FindForm();
        if (parent != null)
        {
            ThemeManager.ApplyTheme(parent, theme);
        }

        MessageBox.Show("Theme applied successfully.", "Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnBackup_Click(object sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "SQLite Database (*.db)|*.db",
            FileName = $"StaySync_Backup_{DateTime.Now:yyyyMMdd_HHmmss}.db"
        };

        if (dialog.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        var result = ServiceContainer.Instance.BackupService.BackupDatabase(dialog.FileName);
        lblBackupStatus.Text = result.Message;
        MessageBox.Show(result.Message, result.Success ? "Backup" : "Error", MessageBoxButtons.OK,
            result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Error);
    }

    private void btnRestore_Click(object sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog { Filter = "SQLite Database (*.db)|*.db" };
        if (dialog.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        if (MessageBox.Show(
                "Restoring will overwrite the current database. Continue?",
                "Confirm Restore",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
        {
            return;
        }

        var result = ServiceContainer.Instance.BackupService.RestoreDatabase(dialog.FileName);
        lblBackupStatus.Text = result.Message;
        MessageBox.Show(result.Message, result.Success ? "Restore" : "Error", MessageBoxButtons.OK,
            result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Error);
    }

    private void btnUpdateAccount_Click(object sender, EventArgs e)
    {
        var result = ServiceContainer.Instance.AuthService.UpdateCredentials(
            txtCurrentUsername.Text.Trim(),
            txtCurrentPassword.Text,
            txtNewUsername.Text.Trim(),
            txtNewPassword.Text,
            txtConfirmPassword.Text);

        if (result.Success)
        {
            MessageBox.Show(result.Message, "Account Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtCurrentPassword.Clear();
            txtNewPassword.Clear();
            txtConfirmPassword.Clear();
        }
        else
        {
            MessageBox.Show(result.Message, "Account Settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
