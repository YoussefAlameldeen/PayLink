namespace PayLink.Application.PaymentStates;

public class SentToBillerState : PaymentStateBase
{
    public SentToBillerState() : base("SentToBiller", "Completed", "Failed", "Unknown")
    {
    }
}
