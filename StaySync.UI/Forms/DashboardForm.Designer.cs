using LiveChartsCore.SkiaSharpView.WinForms;
using StaySync.UI.Helpers;
using StaySync.UI.UserControls;

namespace StaySync.UI.Forms;

partial class DashboardForm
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
        panelCards = new FlowLayoutPanel();
        cardTotalTenants = new Panel();
        lblTotalTenantsValue = new Label();
        lblTotalTenantsTitle = new Label();
        cardTotalRooms = new Panel();
        lblTotalRoomsValue = new Label();
        lblTotalRoomsTitle = new Label();
        cardOccupied = new Panel();
        lblOccupiedRoomsValue = new Label();
        lblOccupiedRoomsTitle = new Label();
        cardAvailable = new Panel();
        lblAvailableRoomsValue = new Label();
        lblAvailableRoomsTitle = new Label();
        cardIncome = new Panel();
        lblMonthlyIncomeValue = new Label();
        lblMonthlyIncomeTitle = new Label();
        cardComplaints = new Panel();
        lblPendingComplaintsValue = new Label();
        lblPendingComplaintsTitle = new Label();
        panelCharts = new TableLayoutPanel();
        panelOccupancyChart = new Panel();
        lblOccupancyChartTitle = new Label();
        chartOccupancy = new CartesianChart();
        panelIncomeChart = new Panel();
        lblIncomeChartTitle = new Label();
        chartIncome = new CartesianChart();
        heatMapControl = new RoomOccupancyHeatMapControl();
        btnRefresh = new Button();
        panelCards.SuspendLayout();
        cardTotalTenants.SuspendLayout();
        cardTotalRooms.SuspendLayout();
        cardOccupied.SuspendLayout();
        cardAvailable.SuspendLayout();
        cardIncome.SuspendLayout();
        cardComplaints.SuspendLayout();
        panelCharts.SuspendLayout();
        panelOccupancyChart.SuspendLayout();
        panelIncomeChart.SuspendLayout();
        SuspendLayout();
        // 
        // panelCards
        // 
        panelCards.Controls.Add(cardTotalTenants);
        panelCards.Controls.Add(cardTotalRooms);
        panelCards.Controls.Add(cardOccupied);
        panelCards.Controls.Add(cardAvailable);
        panelCards.Controls.Add(cardIncome);
        panelCards.Controls.Add(cardComplaints);
        panelCards.Dock = DockStyle.Top;
        panelCards.Location = new Point(0, 0);
        panelCards.Name = "panelCards";
        panelCards.Padding = new Padding(8);
        panelCards.Size = new Size(800, 120);
        panelCards.TabIndex = 0;
        panelCards.WrapContents = false;
        // 
        // cardTotalTenants
        // 
        cardTotalTenants.BackColor = UiStyleHelper.CardColor;
        cardTotalTenants.BorderStyle = BorderStyle.FixedSingle;
        cardTotalTenants.Controls.Add(lblTotalTenantsValue);
        cardTotalTenants.Controls.Add(lblTotalTenantsTitle);
        cardTotalTenants.Location = new Point(11, 11);
        cardTotalTenants.Margin = new Padding(3);
        cardTotalTenants.Name = "cardTotalTenants";
        cardTotalTenants.Size = new Size(120, 90);
        cardTotalTenants.TabIndex = 0;
        // 
        // lblTotalTenantsValue
        // 
        lblTotalTenantsValue.Dock = DockStyle.Fill;
        lblTotalTenantsValue.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblTotalTenantsValue.Location = new Point(0, 28);
        lblTotalTenantsValue.Name = "lblTotalTenantsValue";
        lblTotalTenantsValue.Size = new Size(118, 60);
        lblTotalTenantsValue.TabIndex = 1;
        lblTotalTenantsValue.Text = "0";
        lblTotalTenantsValue.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblTotalTenantsTitle
        // 
        lblTotalTenantsTitle.Dock = DockStyle.Top;
        lblTotalTenantsTitle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        lblTotalTenantsTitle.Location = new Point(0, 0);
        lblTotalTenantsTitle.Name = "lblTotalTenantsTitle";
        lblTotalTenantsTitle.Size = new Size(118, 28);
        lblTotalTenantsTitle.TabIndex = 0;
        lblTotalTenantsTitle.Text = "Total Tenants";
        lblTotalTenantsTitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // cardTotalRooms
        // 
        cardTotalRooms.BackColor = UiStyleHelper.CardColor;
        cardTotalRooms.BorderStyle = BorderStyle.FixedSingle;
        cardTotalRooms.Controls.Add(lblTotalRoomsValue);
        cardTotalRooms.Controls.Add(lblTotalRoomsTitle);
        cardTotalRooms.Location = new Point(137, 11);
        cardTotalRooms.Margin = new Padding(3);
        cardTotalRooms.Name = "cardTotalRooms";
        cardTotalRooms.Size = new Size(120, 90);
        cardTotalRooms.TabIndex = 1;
        // 
        // lblTotalRoomsValue
        // 
        lblTotalRoomsValue.Dock = DockStyle.Fill;
        lblTotalRoomsValue.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblTotalRoomsValue.Location = new Point(0, 28);
        lblTotalRoomsValue.Name = "lblTotalRoomsValue";
        lblTotalRoomsValue.Size = new Size(118, 60);
        lblTotalRoomsValue.TabIndex = 1;
        lblTotalRoomsValue.Text = "0";
        lblTotalRoomsValue.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblTotalRoomsTitle
        // 
        lblTotalRoomsTitle.Dock = DockStyle.Top;
        lblTotalRoomsTitle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        lblTotalRoomsTitle.Location = new Point(0, 0);
        lblTotalRoomsTitle.Name = "lblTotalRoomsTitle";
        lblTotalRoomsTitle.Size = new Size(118, 28);
        lblTotalRoomsTitle.TabIndex = 0;
        lblTotalRoomsTitle.Text = "Total Rooms";
        lblTotalRoomsTitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // cardOccupied
        // 
        cardOccupied.BackColor = UiStyleHelper.CardColor;
        cardOccupied.BorderStyle = BorderStyle.FixedSingle;
        cardOccupied.Controls.Add(lblOccupiedRoomsValue);
        cardOccupied.Controls.Add(lblOccupiedRoomsTitle);
        cardOccupied.Location = new Point(263, 11);
        cardOccupied.Margin = new Padding(3);
        cardOccupied.Name = "cardOccupied";
        cardOccupied.Size = new Size(120, 90);
        cardOccupied.TabIndex = 2;
        // 
        // lblOccupiedRoomsValue
        // 
        lblOccupiedRoomsValue.Dock = DockStyle.Fill;
        lblOccupiedRoomsValue.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblOccupiedRoomsValue.ForeColor = UiStyleHelper.OccupiedRoomColor;
        lblOccupiedRoomsValue.Location = new Point(0, 28);
        lblOccupiedRoomsValue.Name = "lblOccupiedRoomsValue";
        lblOccupiedRoomsValue.Size = new Size(118, 60);
        lblOccupiedRoomsValue.TabIndex = 1;
        lblOccupiedRoomsValue.Text = "0";
        lblOccupiedRoomsValue.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblOccupiedRoomsTitle
        // 
        lblOccupiedRoomsTitle.Dock = DockStyle.Top;
        lblOccupiedRoomsTitle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        lblOccupiedRoomsTitle.Location = new Point(0, 0);
        lblOccupiedRoomsTitle.Name = "lblOccupiedRoomsTitle";
        lblOccupiedRoomsTitle.Size = new Size(118, 28);
        lblOccupiedRoomsTitle.TabIndex = 0;
        lblOccupiedRoomsTitle.Text = "Occupied";
        lblOccupiedRoomsTitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // cardAvailable
        // 
        cardAvailable.BackColor = UiStyleHelper.CardColor;
        cardAvailable.BorderStyle = BorderStyle.FixedSingle;
        cardAvailable.Controls.Add(lblAvailableRoomsValue);
        cardAvailable.Controls.Add(lblAvailableRoomsTitle);
        cardAvailable.Location = new Point(389, 11);
        cardAvailable.Margin = new Padding(3);
        cardAvailable.Name = "cardAvailable";
        cardAvailable.Size = new Size(120, 90);
        cardAvailable.TabIndex = 3;
        // 
        // lblAvailableRoomsValue
        // 
        lblAvailableRoomsValue.Dock = DockStyle.Fill;
        lblAvailableRoomsValue.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblAvailableRoomsValue.ForeColor = UiStyleHelper.AvailableRoomColor;
        lblAvailableRoomsValue.Location = new Point(0, 28);
        lblAvailableRoomsValue.Name = "lblAvailableRoomsValue";
        lblAvailableRoomsValue.Size = new Size(118, 60);
        lblAvailableRoomsValue.TabIndex = 1;
        lblAvailableRoomsValue.Text = "0";
        lblAvailableRoomsValue.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblAvailableRoomsTitle
        // 
        lblAvailableRoomsTitle.Dock = DockStyle.Top;
        lblAvailableRoomsTitle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        lblAvailableRoomsTitle.Location = new Point(0, 0);
        lblAvailableRoomsTitle.Name = "lblAvailableRoomsTitle";
        lblAvailableRoomsTitle.Size = new Size(118, 28);
        lblAvailableRoomsTitle.TabIndex = 0;
        lblAvailableRoomsTitle.Text = "Available";
        lblAvailableRoomsTitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // cardIncome
        // 
        cardIncome.BackColor = UiStyleHelper.CardColor;
        cardIncome.BorderStyle = BorderStyle.FixedSingle;
        cardIncome.Controls.Add(lblMonthlyIncomeValue);
        cardIncome.Controls.Add(lblMonthlyIncomeTitle);
        cardIncome.Location = new Point(515, 11);
        cardIncome.Margin = new Padding(3);
        cardIncome.Name = "cardIncome";
        cardIncome.Size = new Size(120, 90);
        cardIncome.TabIndex = 4;
        // 
        // lblMonthlyIncomeValue
        // 
        lblMonthlyIncomeValue.Dock = DockStyle.Fill;
        lblMonthlyIncomeValue.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblMonthlyIncomeValue.ForeColor = UiStyleHelper.AccentColor;
        lblMonthlyIncomeValue.Location = new Point(0, 28);
        lblMonthlyIncomeValue.Name = "lblMonthlyIncomeValue";
        lblMonthlyIncomeValue.Size = new Size(118, 60);
        lblMonthlyIncomeValue.TabIndex = 1;
        lblMonthlyIncomeValue.Text = "0.00";
        lblMonthlyIncomeValue.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblMonthlyIncomeTitle
        // 
        lblMonthlyIncomeTitle.Dock = DockStyle.Top;
        lblMonthlyIncomeTitle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        lblMonthlyIncomeTitle.Location = new Point(0, 0);
        lblMonthlyIncomeTitle.Name = "lblMonthlyIncomeTitle";
        lblMonthlyIncomeTitle.Size = new Size(118, 28);
        lblMonthlyIncomeTitle.TabIndex = 0;
        lblMonthlyIncomeTitle.Text = "Monthly Income";
        lblMonthlyIncomeTitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // cardComplaints
        // 
        cardComplaints.BackColor = UiStyleHelper.CardColor;
        cardComplaints.BorderStyle = BorderStyle.FixedSingle;
        cardComplaints.Controls.Add(lblPendingComplaintsValue);
        cardComplaints.Controls.Add(lblPendingComplaintsTitle);
        cardComplaints.Location = new Point(641, 11);
        cardComplaints.Margin = new Padding(3);
        cardComplaints.Name = "cardComplaints";
        cardComplaints.Size = new Size(120, 90);
        cardComplaints.TabIndex = 5;
        // 
        // lblPendingComplaintsValue
        // 
        lblPendingComplaintsValue.Dock = DockStyle.Fill;
        lblPendingComplaintsValue.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblPendingComplaintsValue.ForeColor = UiStyleHelper.WarningColor;
        lblPendingComplaintsValue.Location = new Point(0, 28);
        lblPendingComplaintsValue.Name = "lblPendingComplaintsValue";
        lblPendingComplaintsValue.Size = new Size(118, 60);
        lblPendingComplaintsValue.TabIndex = 1;
        lblPendingComplaintsValue.Text = "0";
        lblPendingComplaintsValue.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblPendingComplaintsTitle
        // 
        lblPendingComplaintsTitle.Dock = DockStyle.Top;
        lblPendingComplaintsTitle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        lblPendingComplaintsTitle.Location = new Point(0, 0);
        lblPendingComplaintsTitle.Name = "lblPendingComplaintsTitle";
        lblPendingComplaintsTitle.Size = new Size(118, 28);
        lblPendingComplaintsTitle.TabIndex = 0;
        lblPendingComplaintsTitle.Text = "Pending Complaints";
        lblPendingComplaintsTitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // panelCharts
        // 
        panelCharts.ColumnCount = 2;
        panelCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        panelCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        panelCharts.Controls.Add(panelOccupancyChart, 0, 0);
        panelCharts.Controls.Add(panelIncomeChart, 1, 0);
        panelCharts.Dock = DockStyle.Top;
        panelCharts.Location = new Point(0, 120);
        panelCharts.Name = "panelCharts";
        panelCharts.Padding = new Padding(8);
        panelCharts.RowCount = 1;
        panelCharts.RowStyles.Add(new RowStyle(SizeType.Absolute, 260F));
        panelCharts.Size = new Size(800, 276);
        panelCharts.TabIndex = 1;
        // 
        // panelOccupancyChart
        // 
        panelOccupancyChart.Controls.Add(chartOccupancy);
        panelOccupancyChart.Controls.Add(lblOccupancyChartTitle);
        panelOccupancyChart.Dock = DockStyle.Fill;
        panelOccupancyChart.Location = new Point(11, 11);
        panelOccupancyChart.Name = "panelOccupancyChart";
        panelOccupancyChart.Size = new Size(386, 254);
        panelOccupancyChart.TabIndex = 0;
        // 
        // lblOccupancyChartTitle
        // 
        lblOccupancyChartTitle.Dock = DockStyle.Top;
        lblOccupancyChartTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblOccupancyChartTitle.Location = new Point(0, 0);
        lblOccupancyChartTitle.Name = "lblOccupancyChartTitle";
        lblOccupancyChartTitle.Size = new Size(386, 24);
        lblOccupancyChartTitle.TabIndex = 0;
        lblOccupancyChartTitle.Text = "Occupancy Chart";
        // 
        // chartOccupancy
        // 
        chartOccupancy.Dock = DockStyle.Fill;
        chartOccupancy.Location = new Point(0, 24);
        chartOccupancy.Name = "chartOccupancy";
        chartOccupancy.Size = new Size(386, 230);
        chartOccupancy.TabIndex = 1;
        // 
        // panelIncomeChart
        // 
        panelIncomeChart.Controls.Add(chartIncome);
        panelIncomeChart.Controls.Add(lblIncomeChartTitle);
        panelIncomeChart.Dock = DockStyle.Fill;
        panelIncomeChart.Location = new Point(403, 11);
        panelIncomeChart.Name = "panelIncomeChart";
        panelIncomeChart.Size = new Size(386, 254);
        panelIncomeChart.TabIndex = 1;
        // 
        // lblIncomeChartTitle
        // 
        lblIncomeChartTitle.Dock = DockStyle.Top;
        lblIncomeChartTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblIncomeChartTitle.Location = new Point(0, 0);
        lblIncomeChartTitle.Name = "lblIncomeChartTitle";
        lblIncomeChartTitle.Size = new Size(386, 24);
        lblIncomeChartTitle.TabIndex = 0;
        lblIncomeChartTitle.Text = "Income Chart (Last 6 Months)";
        // 
        // chartIncome
        // 
        chartIncome.Dock = DockStyle.Fill;
        chartIncome.Location = new Point(0, 24);
        chartIncome.Name = "chartIncome";
        chartIncome.Size = new Size(386, 230);
        chartIncome.TabIndex = 1;
        // 
        // heatMapControl
        // 
        heatMapControl.Dock = DockStyle.Fill;
        heatMapControl.Location = new Point(0, 396);
        heatMapControl.Name = "heatMapControl";
        heatMapControl.Size = new Size(800, 204);
        heatMapControl.TabIndex = 2;
        // 
        // btnRefresh
        // 
        btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRefresh.Location = new Point(700, 128);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(90, 28);
        btnRefresh.TabIndex = 3;
        btnRefresh.Text = "Refresh";
        btnRefresh.UseVisualStyleBackColor = true;
        btnRefresh.Click += btnRefresh_Click;
        // 
        // DashboardForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 600);
        Controls.Add(heatMapControl);
        Controls.Add(btnRefresh);
        Controls.Add(panelCharts);
        Controls.Add(panelCards);
        FormBorderStyle = FormBorderStyle.None;
        Name = "DashboardForm";
        Text = "Dashboard";
        Load += DashboardForm_Load;
        panelCards.ResumeLayout(false);
        cardTotalTenants.ResumeLayout(false);
        cardTotalRooms.ResumeLayout(false);
        cardOccupied.ResumeLayout(false);
        cardAvailable.ResumeLayout(false);
        cardIncome.ResumeLayout(false);
        cardComplaints.ResumeLayout(false);
        panelCharts.ResumeLayout(false);
        panelOccupancyChart.ResumeLayout(false);
        panelIncomeChart.ResumeLayout(false);
        ResumeLayout(false);

        UiStyleHelper.StylePrimaryButton(btnRefresh);
    }

    private FlowLayoutPanel panelCards;
    private Panel cardTotalTenants;
    private Label lblTotalTenantsTitle;
    private Label lblTotalTenantsValue;
    private Panel cardTotalRooms;
    private Label lblTotalRoomsTitle;
    private Label lblTotalRoomsValue;
    private Panel cardOccupied;
    private Label lblOccupiedRoomsTitle;
    private Label lblOccupiedRoomsValue;
    private Panel cardAvailable;
    private Label lblAvailableRoomsTitle;
    private Label lblAvailableRoomsValue;
    private Panel cardIncome;
    private Label lblMonthlyIncomeTitle;
    private Label lblMonthlyIncomeValue;
    private Panel cardComplaints;
    private Label lblPendingComplaintsTitle;
    private Label lblPendingComplaintsValue;
    private TableLayoutPanel panelCharts;
    private Panel panelOccupancyChart;
    private Label lblOccupancyChartTitle;
    private CartesianChart chartOccupancy;
    private Panel panelIncomeChart;
    private Label lblIncomeChartTitle;
    private CartesianChart chartIncome;
    private RoomOccupancyHeatMapControl heatMapControl;
    private Button btnRefresh;
}
