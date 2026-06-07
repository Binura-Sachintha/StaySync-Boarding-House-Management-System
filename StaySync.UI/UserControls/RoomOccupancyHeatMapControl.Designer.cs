namespace StaySync.UI.UserControls;

partial class RoomOccupancyHeatMapControl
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
        lblTitle = new Label();
        flowLayoutPanelRooms = new FlowLayoutPanel();
        SuspendLayout();
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Dock = DockStyle.Top;
        lblTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblTitle.Location = new Point(0, 0);
        lblTitle.Name = "lblTitle";
        lblTitle.Padding = new Padding(0, 0, 0, 8);
        lblTitle.Size = new Size(188, 27);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Room Occupancy Heat Map";
        // 
        // flowLayoutPanelRooms
        // 
        flowLayoutPanelRooms.AutoScroll = true;
        flowLayoutPanelRooms.Dock = DockStyle.Fill;
        flowLayoutPanelRooms.Location = new Point(0, 27);
        flowLayoutPanelRooms.Name = "flowLayoutPanelRooms";
        flowLayoutPanelRooms.Padding = new Padding(4);
        flowLayoutPanelRooms.Size = new Size(400, 200);
        flowLayoutPanelRooms.TabIndex = 1;
        flowLayoutPanelRooms.WrapContents = true;
        // 
        // RoomOccupancyHeatMapControl
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(flowLayoutPanelRooms);
        Controls.Add(lblTitle);
        Name = "RoomOccupancyHeatMapControl";
        Size = new Size(400, 227);
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblTitle;
    private FlowLayoutPanel flowLayoutPanelRooms;
}
