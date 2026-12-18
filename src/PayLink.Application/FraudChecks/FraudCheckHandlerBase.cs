namespace PayLink.Application.FraudChecks;

public abstract class FraudCheckHandlerBase : IFraudCheck
{
    private IFraudCheck? _next;

    public IFraudCheck SetNext(IFraudCheck next)
    {
        _next = next;
        return next;
    }

    public FraudCheckResult Check(FraudCheckContext context)
    {
        var result = CheckThis(context);
        if (!result.Passed)
        {
            return result;
        }

        // This check passed - let the next link in the chain look at it.
        // If there is no next check, the payment has passed every check.
        return _next?.Check(context) ?? FraudCheckResult.Pass();
    }

    protected abstract FraudCheckResult CheckThis(FraudCheckContext context);
}
