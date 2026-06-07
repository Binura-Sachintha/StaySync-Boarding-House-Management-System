using StaySync.Models;
using StaySync.Services;
using StaySync.UI.Helpers;

namespace StaySync.UI.Forms;

public partial class RoomManagementForm : Form
{
    private int? _selectedRoomId;

    public RoomManagementForm()
    {
        InitializeComponent();
        UiStyleHelper.StyleDataGrid(dgvRooms);
        UiStyleHelper.StylePrimaryButton(btnAdd);
        UiStyleHelper.StylePrimaryButton(btnEdit);
        UiStyleHelper.StylePrimaryButton(btnRefresh);
        UiStyleHelper.StyleDangerButton(btnDelete);
        cmbStatus.DataSource = Enum.GetValues(typeof(RoomStatus));
    }

    private void RoomManagementForm_Load(object sender, EventArgs e) => LoadRooms();

    private void LoadRooms()
    {
        var rooms = ServiceContainer.Instance.RoomService.SearchRooms(txtSearch.Text);
        dgvRooms.DataSource = null;
        dgvRooms.DataSource = rooms;
    }

    private void ClearForm()
    {
        _selectedRoomId = null;
        txtRoomNumber.Clear();
        numCapacity.Value = 1;
        numMonthlyRent.Value = 0;
        cmbStatus.SelectedItem = RoomStatus.Available;
    }

    private Room BuildRoomFromForm()
    {
        return new Room
        {
            RoomID = _selectedRoomId ?? 0,
            RoomNumber = txtRoomNumber.Text.Trim(),
            Capacity = (int)numCapacity.Value,
            MonthlyRent = numMonthlyRent.Value,
            Status = (RoomStatus)cmbStatus.SelectedItem!
        };
    }

    private void dgvRooms_SelectionChanged(object sender, EventArgs e)
    {
        if (dgvRooms.CurrentRow?.DataBoundItem is not Room room)
        {
            return;
        }

        _selectedRoomId = room.RoomID;
        txtRoomNumber.Text = room.RoomNumber;
        numCapacity.Value = room.Capacity;
        numMonthlyRent.Value = room.MonthlyRent;
        cmbStatus.SelectedItem = room.Status;
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        var result = ServiceContainer.Instance.RoomService.CreateRoom(BuildRoomFromForm());
        ShowResult(result);
        if (result.Success)
        {
            ClearForm();
            LoadRooms();
        }
    }

    private void btnEdit_Click(object sender, EventArgs e)
    {
        if (_selectedRoomId == null)
        {
            MessageBox.Show("Select a room to edit.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var result = ServiceContainer.Instance.RoomService.UpdateRoom(BuildRoomFromForm());
        ShowResult(result);
        if (result.Success)
        {
            LoadRooms();
        }
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (_selectedRoomId == null)
        {
            MessageBox.Show("Select a room to delete.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (MessageBox.Show("Delete selected room?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }

        var result = ServiceContainer.Instance.RoomService.DeleteRoom(_selectedRoomId.Value);
        ShowResult(result);
        if (result.Success)
        {
            ClearForm();
            LoadRooms();
        }
    }

    private void btnSearch_Click(object sender, EventArgs e) => LoadRooms();

    private void btnRefresh_Click(object sender, EventArgs e)
    {
        txtSearch.Clear();
        ClearForm();
        LoadRooms();
    }

    private static void ShowResult(StaySync.Common.OperationResult result)
    {
        MessageBox.Show(result.Message, result.Success ? "Success" : "Error", MessageBoxButtons.OK,
            result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Error);
    }
}
