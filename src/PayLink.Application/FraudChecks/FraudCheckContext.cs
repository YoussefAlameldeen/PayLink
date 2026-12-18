using PayLink.Domain.Entities;

namespace PayLink.Application.FraudChecks;

// Everything a fraud check might need to look at, gathered once by
// FraudCheckService so the individual checks do no database work themselves.
public class FraudCheckContext
{
    public required Customer Customer { get; init; }
    public required decimal PaymentTotal { get; init; }
    public required decimal AlreadyPaidToday { get; init; }
    public required decimal DailyLimit { get; init; }
    public required int RecentPaymentCount { get; init; }
    public required int VelocityMaxPayments { get; init; }
}
