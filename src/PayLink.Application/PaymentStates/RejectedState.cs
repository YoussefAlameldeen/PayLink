namespace PayLink.Application.PaymentStates;

// Final state - the payment never reached the biller at all.
public class RejectedState : PaymentStateBase
{
    public RejectedState() : base("Rejected")
    {
    }
}
