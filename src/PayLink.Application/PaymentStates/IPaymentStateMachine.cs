namespace PayLink.Application.PaymentStates;

public interface IPaymentStateMachine
{
    // Throws if currentStatus -> nextStatus is not one of the arrows in
    // the state diagram from section 2.5 of the brief.
    void EnsureTransitionAllowed(string currentStatus, string nextStatus);
}
