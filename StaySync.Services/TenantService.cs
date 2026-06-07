using StaySync.Common;
using StaySync.Data.Repositories;
using StaySync.Models;

namespace StaySync.Services;

public class TenantService
{
    private readonly ITenantRepository _tenantRepository;
    private readonly IRoomRepository _roomRepository;

    public TenantService(ITenantRepository tenantRepository, IRoomRepository roomRepository)
    {
        _tenantRepository = tenantRepository;
        _roomRepository = roomRepository;
    }

    public List<Tenant> GetAllTenants()
    {
        return _tenantRepository.GetAll();
    }

    public Tenant? GetTenantById(int tenantId)
    {
        return _tenantRepository.GetById(tenantId);
    }

    public List<Tenant> SearchTenants(string searchTerm)
    {
        return string.IsNullOrWhiteSpace(searchTerm)
            ? _tenantRepository.GetAll()
            : _tenantRepository.Search(searchTerm.Trim());
    }

    public OperationResult CreateTenant(Tenant tenant)
    {
        var validation = ValidateTenant(tenant, null);
        if (!validation.Success)
        {
            return validation;
        }

        if (_tenantRepository.NicExists(tenant.NICPassport))
        {
            return OperationResult.Fail("A tenant with this NIC/Passport number already exists.");
        }

        if (_roomRepository.GetById(tenant.RoomID) == null)
        {
            return OperationResult.Fail("Selected room does not exist.");
        }

        _tenantRepository.Create(tenant);
        UpdateRoomStatus(tenant.RoomID);

        return OperationResult.Ok("Tenant added successfully.");
    }

    public OperationResult UpdateTenant(Tenant tenant)
    {
        var existing = _tenantRepository.GetById(tenant.TenantID);
        if (existing == null)
        {
            return OperationResult.Fail("Tenant not found.");
        }

        var validation = ValidateTenant(tenant, tenant.TenantID);
        if (!validation.Success)
        {
            return validation;
        }

        if (_tenantRepository.NicExists(tenant.NICPassport, tenant.TenantID))
        {
            return OperationResult.Fail("A tenant with this NIC/Passport number already exists.");
        }

        if (_roomRepository.GetById(tenant.RoomID) == null)
        {
            return OperationResult.Fail("Selected room does not exist.");
        }

        var previousRoomId = existing.RoomID;
        _tenantRepository.Update(tenant);

        if (previousRoomId != tenant.RoomID)
        {
            UpdateRoomStatus(previousRoomId);
        }

        UpdateRoomStatus(tenant.RoomID);

        return OperationResult.Ok("Tenant updated successfully.");
    }

    public OperationResult DeleteTenant(int tenantId)
    {
        var tenant = _tenantRepository.GetById(tenantId);
        if (tenant == null)
        {
            return OperationResult.Fail("Tenant not found.");
        }

        var roomId = tenant.RoomID;
        _tenantRepository.Delete(tenantId);
        UpdateRoomStatus(roomId);

        return OperationResult.Ok("Tenant deleted successfully.");
    }

    private OperationResult ValidateTenant(Tenant tenant, int? excludeTenantId)
    {
        if (!ValidationHelper.IsNotEmpty(tenant.FullName))
        {
            return OperationResult.Fail("Full name is required.");
        }

        if (!ValidationHelper.IsNotEmpty(tenant.NICPassport))
        {
            return OperationResult.Fail("NIC/Passport is required.");
        }

        if (!ValidationHelper.IsValidNic(tenant.NICPassport))
        {
            return OperationResult.Fail("Invalid NIC/Passport format. Use 9 digits followed by V or X, or exactly 12 digits.");
        }

        if (!ValidationHelper.IsNotEmpty(tenant.Phone))
        {
            return OperationResult.Fail("Phone number is required.");
        }

        if (!ValidationHelper.IsValidPhone(tenant.Phone))
        {
            return OperationResult.Fail("Invalid phone number. Use exactly 10 digits starting with 07.");
        }

        if (!ValidationHelper.IsNotEmpty(tenant.Address))
        {
            return OperationResult.Fail("Address is required.");
        }

        if (tenant.RoomID <= 0)
        {
            return OperationResult.Fail("A valid room must be selected.");
        }

        if (tenant.RegistrationDate == default)
        {
            return OperationResult.Fail("Registration date is required.");
        }

        tenant.FullName = tenant.FullName.Trim();
        tenant.NICPassport = tenant.NICPassport.Trim().ToUpperInvariant();
        tenant.Phone = tenant.Phone.Trim();
        tenant.Address = tenant.Address.Trim();

        return OperationResult.Ok();
    }

    private void UpdateRoomStatus(int roomId)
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
}
