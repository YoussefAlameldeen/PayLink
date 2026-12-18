namespace PayLink.Application.PaymentStates;

// Reached when the biller does not answer within the timeout.
// Re-queried later by the retry rules (not built yet - see roadmap).
public class UnknownState : PaymentStateBase
{
    public UnknownState() : base("Unknown", "Completed", "Failed")
    {
    }
}
