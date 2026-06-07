using StaySync.Models;
using StaySync.Services;
using StaySync.UI.Helpers;

namespace StaySync.UI.UserControls;

public partial class RoomOccupancyHeatMapControl : UserControl
{
    public RoomOccupancyHeatMapControl()
    {
        InitializeComponent();
    }

    public void LoadRooms()
    {
        flowLayoutPanelRooms.Controls.Clear();
        var rooms = ServiceContainer.Instance.RoomService.GetAllRooms()
            .OrderBy(room => room.RoomNumber)
            .ToList();

        foreach (var room in rooms)
        {
            var isAvailable = room.Status == RoomStatus.Available;
            var tile = new Panel
            {
                Width = 110,
                Height = 80,
                Margin = new Padding(6),
                BackColor = isAvailable ? UiStyleHelper.AvailableRoomColor : UiStyleHelper.OccupiedRoomColor,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblRoom = new Label
            {
                Text = $"Room {room.RoomNumber}",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 40
            };

            var lblStatus = new Label
            {
                Text = room.Status.ToString(),
                ForeColor = Color.White,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill
            };

            tile.Controls.Add(lblStatus);
            tile.Controls.Add(lblRoom);
            flowLayoutPanelRooms.Controls.Add(tile);
        }
    }
}
