namespace PayLink.Application.FraudChecks;

// Cheapest check, so it runs first - no point checking limits for an
// account that is blocked anyway.
public class BlockedAccountCheck : FraudCheckHandlerBase
{
    protected override FraudCheckResult CheckThis(FraudCheckContext context)
    {
        if (context.Customer.IsBlocked)
        {
            return FraudCheckResult.Reject("This account is currently blocked.");
        }

        return FraudCheckResult.Pass();
    }
}
