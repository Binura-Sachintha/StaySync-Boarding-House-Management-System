using StaySync.Common;
using StaySync.Data.Repositories;
using StaySync.Models;

namespace StaySync.Services;

public class ComplaintService
{
    private readonly IComplaintRepository _complaintRepository;
    private readonly ITenantRepository _tenantRepository;

    public ComplaintService(IComplaintRepository complaintRepository, ITenantRepository tenantRepository)
    {
        _complaintRepository = complaintRepository;
        _tenantRepository = tenantRepository;
    }

    public List<Complaint> GetAllComplaints()
    {
        return _complaintRepository.GetAll();
    }

    public Complaint? GetComplaintById(int complaintId)
    {
        return _complaintRepository.GetById(complaintId);
    }

    public List<Complaint> SearchComplaints(string searchTerm)
    {
        return string.IsNullOrWhiteSpace(searchTerm)
            ? _complaintRepository.GetAll()
            : _complaintRepository.Search(searchTerm.Trim());
    }

    public OperationResult CreateComplaint(Complaint complaint)
    {
        var validation = ValidateComplaint(complaint);
        if (!validation.Success)
        {
            return validation;
        }

        _complaintRepository.Create(complaint);

        return OperationResult.Ok("Complaint added successfully.");
    }

    public OperationResult UpdateComplaint(Complaint complaint)
    {
        var existing = _complaintRepository.GetById(complaint.ComplaintID);
        if (existing == null)
        {
            return OperationResult.Fail("Complaint not found.");
        }

        var validation = ValidateComplaint(complaint);
        if (!validation.Success)
        {
            return validation;
        }

        _complaintRepository.Update(complaint);

        return OperationResult.Ok("Complaint updated successfully.");
    }

    public OperationResult DeleteComplaint(int complaintId)
    {
        if (_complaintRepository.GetById(complaintId) == null)
        {
            return OperationResult.Fail("Complaint not found.");
        }

        _complaintRepository.Delete(complaintId);

        return OperationResult.Ok("Complaint deleted successfully.");
    }

    private OperationResult ValidateComplaint(Complaint complaint)
    {
        if (complaint.TenantID <= 0)
        {
            return OperationResult.Fail("A valid tenant must be selected.");
        }

        if (_tenantRepository.GetById(complaint.TenantID) == null)
        {
            return OperationResult.Fail("Selected tenant does not exist.");
        }

        if (!ValidationHelper.IsNotEmpty(complaint.Description))
        {
            return OperationResult.Fail("Description is required.");
        }

        if (complaint.DateSubmitted == default)
        {
            return OperationResult.Fail("Date submitted is required.");
        }

        complaint.Description = complaint.Description.Trim();

        return OperationResult.Ok();
    }
}
