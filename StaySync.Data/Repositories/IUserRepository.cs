using StaySync.Models;

namespace StaySync.Data.Repositories;

public interface IUserRepository
{
    User? GetById(int userId);
    User? GetByUsername(string username);
    List<User> GetAll();
    List<User> Search(string searchTerm);
    int Create(User user);
    void Update(User user);
    void Delete(int userId);
    bool UsernameExists(string username, int? excludeUserId = null);
}
