namespace PayLink.Application.PaymentStates;

public class FailedState : PaymentStateBase
{
    public FailedState() : base("Failed", "Refunded")
    {
    }
}
