namespace PayLink.Application.FraudChecks;

// More than 5 payments in 60 seconds from one account blocks it for
// 10 minutes (section 2.6 of the brief).
public class VelocityCheck : FraudCheckHandlerBase
{
    protected override FraudCheckResult CheckThis(FraudCheckContext context)
    {
        if (context.RecentPaymentCount > context.VelocityMaxPayments)
        {
            return FraudCheckResult.Reject(
                "Too many payments in a short time. This account is now temporarily blocked.",
                shouldBlockAccount: true);
        }

        return FraudCheckResult.Pass();
    }
}
