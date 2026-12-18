namespace PayLink.Application.PaymentStates;

public class FundsHeldState : PaymentStateBase
{
    public FundsHeldState() : base("FundsHeld", "SentToBiller")
    {
    }
}
