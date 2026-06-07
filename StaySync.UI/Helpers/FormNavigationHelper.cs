namespace StaySync.UI.Helpers;

public static class FormNavigationHelper
{
    public static void LoadForm(Panel container, Form form)
    {
        foreach (Control control in container.Controls)
        {
            if (control is Form childForm)
            {
                childForm.Close();
                childForm.Dispose();
            }
            else
            {
                control.Dispose();
            }
        }

        container.Controls.Clear();

        form.TopLevel = false;
        form.FormBorderStyle = FormBorderStyle.None;
        form.Dock = DockStyle.Fill;
        container.Controls.Add(form);
        form.Show();
    }
}
