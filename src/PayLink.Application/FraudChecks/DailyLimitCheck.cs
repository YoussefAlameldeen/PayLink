namespace PayLink.Application.FraudChecks;

public class DailyLimitCheck : FraudCheckHandlerBase
{
    protected override FraudCheckResult CheckThis(FraudCheckContext context)
    {
        if (context.AlreadyPaidToday + context.PaymentTotal > context.DailyLimit)
        {
            return FraudCheckResult.Reject(
                $"This payment would go over the daily limit of {context.DailyLimit} EGP.");
        }

        return FraudCheckResult.Pass();
    }
}
