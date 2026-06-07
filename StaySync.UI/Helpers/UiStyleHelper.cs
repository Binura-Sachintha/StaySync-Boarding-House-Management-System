using System.Drawing;

namespace StaySync.UI.Helpers;

public static class UiStyleHelper
{
    public static readonly Color SidebarColor = Color.FromArgb(30, 58, 95);
    public static readonly Color SidebarButtonColor = Color.FromArgb(42, 74, 112);
    public static readonly Color SidebarButtonHoverColor = Color.FromArgb(0, 123, 255);
    public static readonly Color HeaderColor = Color.FromArgb(245, 247, 250);
    public static readonly Color CardColor = Color.White;
    public static readonly Color AccentColor = Color.FromArgb(0, 123, 255);
    public static readonly Color SuccessColor = Color.FromArgb(40, 167, 69);
    public static readonly Color DangerColor = Color.FromArgb(220, 53, 69);
    public static readonly Color WarningColor = Color.FromArgb(255, 193, 7);
    public static readonly Color AvailableRoomColor = Color.FromArgb(40, 167, 69);
    public static readonly Color OccupiedRoomColor = Color.FromArgb(220, 53, 69);

    public static void StyleSidebarButton(Button button)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.BackColor = SidebarButtonColor;
        button.ForeColor = Color.White;
        button.TextAlign = ContentAlignment.MiddleLeft;
        button.Padding = new Padding(12, 0, 0, 0);
        button.Cursor = Cursors.Hand;
        button.Height = 44;
        button.Dock = DockStyle.Top;
    }

    public static void StylePrimaryButton(Button button)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.BackColor = AccentColor;
        button.ForeColor = Color.White;
        button.Cursor = Cursors.Hand;
    }

    public static void StyleDangerButton(Button button)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.BackColor = DangerColor;
        button.ForeColor = Color.White;
        button.Cursor = Cursors.Hand;
    }

    public static void StyleDataGrid(DataGridView grid)
    {
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 58, 64);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 123, 255);
        grid.DefaultCellStyle.SelectionForeColor = Color.White;
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
        grid.RowHeadersVisible = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.ReadOnly = true;
    }
}
