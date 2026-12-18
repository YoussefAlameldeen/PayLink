namespace PayLink.Application.PaymentStates;

// FR-27: a customer can request a refund of a completed payment, so
// Completed -> Refunded is allowed on top of the base diagram in section 2.5.
public class CompletedState : PaymentStateBase
{
    public CompletedState() : base("Completed", "Refunded")
    {
    }
}
