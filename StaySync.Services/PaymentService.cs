using StaySync.Common;
using StaySync.Data.Repositories;
using StaySync.Models;

namespace StaySync.Services;

public class PaymentService
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly ITenantRepository _tenantRepository;

    public PaymentService(IPaymentRepository paymentRepository, ITenantRepository tenantRepository)
    {
        _paymentRepository = paymentRepository;
        _tenantRepository = tenantRepository;
    }

    public List<Payment> GetAllPayments()
    {
        return _paymentRepository.GetAll();
    }

    public Payment? GetPaymentById(int paymentId)
    {
        return _paymentRepository.GetById(paymentId);
    }

    public List<Payment> SearchPayments(string searchTerm)
    {
        return string.IsNullOrWhiteSpace(searchTerm)
            ? _paymentRepository.GetAll()
            : _paymentRepository.Search(searchTerm.Trim());
    }

    public OperationResult CreatePayment(Payment payment)
    {
        var validation = ValidatePayment(payment);
        if (!validation.Success)
        {
            return validation;
        }

        _paymentRepository.Create(payment);

        return OperationResult.Ok("Payment recorded successfully.");
    }

    public OperationResult UpdatePayment(Payment payment)
    {
        var existing = _paymentRepository.GetById(payment.PaymentID);
        if (existing == null)
        {
            return OperationResult.Fail("Payment not found.");
        }

        var validation = ValidatePayment(payment);
        if (!validation.Success)
        {
            return validation;
        }

        _paymentRepository.Update(payment);

        return OperationResult.Ok("Payment updated successfully.");
    }

    public OperationResult DeletePayment(int paymentId)
    {
        if (_paymentRepository.GetById(paymentId) == null)
        {
            return OperationResult.Fail("Payment not found.");
        }

        _paymentRepository.Delete(paymentId);

        return OperationResult.Ok("Payment deleted successfully.");
    }

    private OperationResult ValidatePayment(Payment payment)
    {
        if (payment.TenantID <= 0)
        {
            return OperationResult.Fail("A valid tenant must be selected.");
        }

        if (_tenantRepository.GetById(payment.TenantID) == null)
        {
            return OperationResult.Fail("Selected tenant does not exist.");
        }

        if (payment.Amount <= 0)
        {
            return OperationResult.Fail("Payment amount must be greater than zero.");
        }

        if (payment.PaymentDate == default)
        {
            return OperationResult.Fail("Payment date is required.");
        }

        return OperationResult.Ok();
    }
}
