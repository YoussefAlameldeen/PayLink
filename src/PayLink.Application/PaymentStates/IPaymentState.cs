namespace PayLink.Application.PaymentStates;

// State pattern: one class per box in the state diagram from section 2.5
// of the brief. Each class only knows its own name and which states it
// is allowed to move to next - nothing else in the system needs to know
// the whole diagram by heart.
public interface IPaymentState
{
    string Name { get; }
    bool CanTransitionTo(string nextStateName);
}
