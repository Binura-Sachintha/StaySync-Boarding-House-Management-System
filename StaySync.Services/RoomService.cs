using StaySync.Common;
using StaySync.Data.Repositories;
using StaySync.Models;

namespace StaySync.Services;

public class RoomService
{
    private readonly IRoomRepository _roomRepository;
    private readonly ITenantRepository _tenantRepository;

    public RoomService(IRoomRepository roomRepository, ITenantRepository tenantRepository)
    {
        _roomRepository = roomRepository;
        _tenantRepository = tenantRepository;
    }

    public List<Room> GetAllRooms()
    {
        return _roomRepository.GetAll();
    }

    public Room? GetRoomById(int roomId)
    {
        return _roomRepository.GetById(roomId);
    }

    public List<Room> SearchRooms(string searchTerm)
    {
        return string.IsNullOrWhiteSpace(searchTerm)
            ? _roomRepository.GetAll()
            : _roomRepository.Search(searchTerm.Trim());
    }

    public OperationResult CreateRoom(Room room)
    {
        var validation = ValidateRoom(room);
        if (!validation.Success)
        {
            return validation;
        }

        if (_roomRepository.GetByRoomNumber(room.RoomNumber) != null)
        {
            return OperationResult.Fail("A room with this room number already exists.");
        }

        room.Status = RoomStatus.Available;
        _roomRepository.Create(room);

        return OperationResult.Ok("Room added successfully.");
    }

    public OperationResult UpdateRoom(Room room)
    {
        var existing = _roomRepository.GetById(room.RoomID);
        if (existing == null)
        {
            return OperationResult.Fail("Room not found.");
        }

        var validation = ValidateRoom(room);
        if (!validation.Success)
        {
            return validation;
        }

        var duplicate = _roomRepository.GetByRoomNumber(room.RoomNumber);
        if (duplicate != null && duplicate.RoomID != room.RoomID)
        {
            return OperationResult.Fail("A room with this room number already exists.");
        }

        var hasTenants = _tenantRepository.GetAll().Any(t => t.RoomID == room.RoomID);
        room.Status = hasTenants ? RoomStatus.Occupied : RoomStatus.Available;
        _roomRepository.Update(room);

        return OperationResult.Ok("Room updated successfully.");
    }

    public OperationResult DeleteRoom(int roomId)
    {
        var room = _roomRepository.GetById(roomId);
        if (room == null)
        {
            return OperationResult.Fail("Room not found.");
        }

        if (_tenantRepository.GetAll().Any(t => t.RoomID == roomId))
        {
            return OperationResult.Fail("Cannot delete a room that is assigned to tenants.");
        }

        _roomRepository.Delete(roomId);

        return OperationResult.Ok("Room deleted successfully.");
    }

    public void SyncRoomStatus(int roomId)
    {
        var room = _roomRepository.GetById(roomId);
        if (room == null)
        {
            return;
        }

        var hasTenants = _tenantRepository.GetAll().Any(t => t.RoomID == roomId);
        room.Status = hasTenants ? RoomStatus.Occupied : RoomStatus.Available;
        _roomRepository.Update(room);
    }

    private static OperationResult ValidateRoom(Room room)
    {
        if (!ValidationHelper.IsNotEmpty(room.RoomNumber))
        {
            return OperationResult.Fail("Room number is required.");
        }

        if (room.Capacity <= 0)
        {
            return OperationResult.Fail("Capacity must be greater than zero.");
        }

        if (room.MonthlyRent < 0)
        {
            return OperationResult.Fail("Monthly rent cannot be negative.");
        }

        room.RoomNumber = room.RoomNumber.Trim();

        return OperationResult.Ok();
    }
}
