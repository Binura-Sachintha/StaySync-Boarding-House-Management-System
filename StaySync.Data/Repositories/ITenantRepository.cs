using StaySync.Models;

namespace StaySync.Data.Repositories;

public interface ITenantRepository
{
    Tenant? GetById(int tenantId);
    List<Tenant> GetAll();
    List<Tenant> Search(string searchTerm);
    int Create(Tenant tenant);
    void Update(Tenant tenant);
    void Delete(int tenantId);
    bool NicExists(string nicPassport, int? excludeTenantId = null);
}
