using PayLink.Application.FraudChecks;
using PayLink.Domain.Entities;

namespace PayLink.Application.Services;

public interface IFraudCheckService
{
    Task<FraudCheckResult> RunChecksAsync(Customer customer, decimal paymentTotal);
}
