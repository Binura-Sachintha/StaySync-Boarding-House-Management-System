using StaySync.Models;

namespace StaySync.Data.Repositories;

public interface IPaymentRepository
{
    Payment? GetById(int paymentId);
    List<Payment> GetAll();
    List<Payment> Search(string searchTerm);
    int Create(Payment payment);
    void Update(Payment payment);
    void Delete(int paymentId);
}
