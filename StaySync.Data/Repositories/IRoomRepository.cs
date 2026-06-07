using StaySync.Models;

namespace StaySync.Data.Repositories;

public interface IRoomRepository
{
    Room? GetById(int roomId);
    Room? GetByRoomNumber(string roomNumber);
    List<Room> GetAll();
    List<Room> Search(string searchTerm);
    int Create(Room room);
    void Update(Room room);
    void Delete(int roomId);
}
