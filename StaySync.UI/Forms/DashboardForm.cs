using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.SkiaSharpView.WinForms;
using SkiaSharp;
using StaySync.Common;
using StaySync.Models;
using StaySync.Services;
using StaySync.UI.Helpers;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace StaySync.UI.Forms;

public partial class DashboardForm : Form
{
    public DashboardForm()
    {
        InitializeComponent();
    }

    private void DashboardForm_Load(object sender, EventArgs e)
    {
        RefreshDashboard();
    }

    public void RefreshDashboard()
    {
        var settings = SettingsHelper.Load();
        bool isDark = settings.Theme == AppTheme.Dark;
        ApplyDashboardTheme(isDark);

        var dashboardService = ServiceContainer.Instance.DashboardService;
        var stats = dashboardService.GetDashboardStats();
        var incomeData = dashboardService.GetMonthlyIncomeData();
        var occupancyData = dashboardService.GetOccupancyData();

        lblTotalTenantsValue.Text = stats.TotalTenants.ToString();
        lblTotalRoomsValue.Text = stats.TotalRooms.ToString();
        lblOccupiedRoomsValue.Text = stats.OccupiedRooms.ToString();
        lblAvailableRoomsValue.Text = stats.AvailableRooms.ToString();
        lblMonthlyIncomeValue.Text = stats.MonthlyIncome.ToString("N2");
        lblPendingComplaintsValue.Text = stats.PendingComplaints.ToString();

        chartIncome.Series = new ISeries[]
        {
            new ColumnSeries<decimal>
            {
                Name = "Income",
                Values = incomeData.Select(point => point.Amount).ToArray(),
                Fill = new SolidColorPaint(isDark ? SKColors.DodgerBlue : SKColors.SteelBlue)
            }
        };

        chartIncome.XAxes = new Axis[]
        {
            new Axis
            {
                Labels = incomeData.Select(point => point.MonthLabel).ToArray(),
                LabelsPaint = new SolidColorPaint(isDark ? SKColors.White : SKColors.Black)
            }
        };

        chartOccupancy.Series = new ISeries[]
        {
            new ColumnSeries<int>
            {
                Name = "Rooms",
                Values = occupancyData.Select(point => point.Value).ToArray(),
                Fill = new SolidColorPaint(SKColors.MediumSeaGreen)
            }
        };

        chartOccupancy.XAxes = new Axis[]
        {
            new Axis
            {
                Labels = occupancyData.Select(point => point.Label).ToArray(),
                LabelsPaint = new SolidColorPaint(isDark ? SKColors.White : SKColors.Black)
            }
        };

        heatMapControl.LoadRooms();
    }

    private void btnRefresh_Click(object sender, EventArgs e)
    {
        RefreshDashboard();
    }

    private void ApplyDashboardTheme(bool isDark)
    {
        Color backColor = isDark ? Color.FromArgb(32, 32, 32) : Color.FromArgb(245, 245, 245);
        Color foreColor = isDark ? Color.White : Color.Black;
        Color panelColor = isDark ? Color.FromArgb(45, 45, 45) : Color.White;
        Color cardColor = isDark ? Color.FromArgb(50, 50, 50) : Color.White;

        this.BackColor = backColor;
        this.ForeColor = foreColor;

        foreach (Control control in this.Controls)
        {
            if (control is Panel panel)
            {
                panel.BackColor = panel.Name.Contains("Card") || panel.Name.Contains("card") ? cardColor : panelColor;
                panel.ForeColor = foreColor;

                foreach (Control child in panel.Controls)
                {
                    if (child is Label label)
                    {
                        if (panel.Name.Contains("Card") || panel.Name.Contains("card"))
                        {
                            if (label.Name.Contains("Value"))
                            {
                                if (label.Name.Contains("Occupied")) label.ForeColor = Color.FromArgb(220, 53, 69);
                                else if (label.Name.Contains("Available")) label.ForeColor = Color.FromArgb(40, 167, 69);
                                else if (label.Name.Contains("Income")) label.ForeColor = Color.FromArgb(0, 123, 255);
                                else if (label.Name.Contains("Pending")) label.ForeColor = Color.FromArgb(255, 193, 7);
                                else label.ForeColor = foreColor;
                            }
                            else
                            {
                                label.ForeColor = isDark ? Color.FromArgb(200, 200, 200) : Color.DimGray;
                            }
                        }
                        else
                        {
                            label.ForeColor = foreColor;
                        }
                    }
                }
            }
            else if (control is Label label)
            {
                label.ForeColor = foreColor;
            }
            else if (control is CartesianChart || control.GetType().Name.Contains("Chart"))
            {
                control.BackColor = panelColor;
                control.ForeColor = foreColor;
            }
        }
    }
}