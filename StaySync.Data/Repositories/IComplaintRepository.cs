using StaySync.Models;

namespace StaySync.Data.Repositories;

public interface IComplaintRepository
{
    Complaint? GetById(int complaintId);
    List<Complaint> GetAll();
    List<Complaint> Search(string searchTerm);
    int Create(Complaint complaint);
    void Update(Complaint complaint);
    void Delete(int complaintId);
}
