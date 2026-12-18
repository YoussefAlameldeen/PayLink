namespace PayLink.Application.FraudChecks;

// Chain of Responsibility: each check either rejects the payment itself,
// or passes the context along to the next check in the chain.
public interface IFraudCheck
{
    IFraudCheck SetNext(IFraudCheck next);

    FraudCheckResult Check(FraudCheckContext context);
}
