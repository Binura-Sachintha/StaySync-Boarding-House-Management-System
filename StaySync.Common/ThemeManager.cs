using System.Drawing;
using System.Windows.Forms;
using StaySync.Models;

namespace StaySync.Common;

public static class ThemeManager
{
    private static readonly Color LightBackground = Color.FromArgb(245, 247, 250);
    private static readonly Color LightSurface = Color.White;
    private static readonly Color LightForeground = Color.FromArgb(33, 37, 41);
    private static readonly Color LightAccent = Color.FromArgb(0, 123, 255);

    private static readonly Color DarkBackground = Color.FromArgb(30, 30, 30);
    private static readonly Color DarkSurface = Color.FromArgb(45, 45, 48);
    private static readonly Color DarkForeground = Color.FromArgb(241, 241, 241);
    private static readonly Color DarkAccent = Color.FromArgb(0, 122, 204);

    public static void ApplyTheme(Form form, AppTheme theme)
    {
        bool isDark = theme == AppTheme.Dark;

        Color background = isDark ? DarkBackground : LightBackground;
        Color surface = isDark ? DarkSurface : LightSurface;
        Color foreground = isDark ? DarkForeground : LightForeground;
        Color accent = isDark ? DarkAccent : LightAccent;

        form.BackColor = background;
        form.ForeColor = foreground;
        ApplyThemeToControls(form.Controls, background, surface, foreground, accent);
    }

    private static void ApplyThemeToControls(
        Control.ControlCollection controls,
        Color background,
        Color surface,
        Color foreground,
        Color accent)
    {
        foreach (Control control in controls)
        {
            switch (control)
            {
                case Button button:
                    button.BackColor = accent;
                    button.ForeColor = Color.White;
                    button.FlatStyle = FlatStyle.Flat;
                    button.FlatAppearance.BorderSize = 0;
                    break;

                case TextBox textBox:
                    textBox.BackColor = surface;
                    textBox.ForeColor = foreground;
                    textBox.BorderStyle = BorderStyle.FixedSingle;
                    break;

                case ComboBox comboBox:
                    comboBox.BackColor = surface;
                    comboBox.ForeColor = foreground;
                    break;

                case DataGridView grid:
                    grid.BackgroundColor = surface;
                    grid.GridColor = Color.FromArgb(200, 200, 200);
                    grid.DefaultCellStyle.BackColor = surface;
                    grid.DefaultCellStyle.ForeColor = foreground;
                    grid.DefaultCellStyle.SelectionBackColor = accent;
                    grid.DefaultCellStyle.SelectionForeColor = Color.White;
                    grid.ColumnHeadersDefaultCellStyle.BackColor = background;
                    grid.ColumnHeadersDefaultCellStyle.ForeColor = foreground;
                    grid.EnableHeadersVisualStyles = false;
                    break;

                case GroupBox groupBox:
                    groupBox.BackColor = background;
                    groupBox.ForeColor = foreground;
                    break;

                case Panel panel:
                    panel.BackColor = background;
                    panel.ForeColor = foreground;
                    break;

                case Label label:
                    label.BackColor = Color.Transparent;
                    label.ForeColor = foreground;
                    break;

                default:
                    control.BackColor = background;
                    control.ForeColor = foreground;
                    break;
            }

            if (control.HasChildren)
            {
                ApplyThemeToControls(control.Controls, background, surface, foreground, accent);
            }
        }
    }
}
