namespace PayLink.Application.PaymentStates;

public class InitiatedState : PaymentStateBase
{
    public InitiatedState() : base("Initiated", "FundsHeld", "Rejected")
    {
    }
}
