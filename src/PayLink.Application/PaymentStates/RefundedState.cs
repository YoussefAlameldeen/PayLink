namespace PayLink.Application.PaymentStates;

// Final state - the held money has gone back to the wallet.
public class RefundedState : PaymentStateBase
{
    public RefundedState() : base("Refunded")
    {
    }
}
