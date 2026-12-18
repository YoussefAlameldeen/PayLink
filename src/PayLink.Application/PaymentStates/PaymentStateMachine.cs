namespace PayLink.Application.PaymentStates;

public class PaymentStateMachine : IPaymentStateMachine
{
    private readonly Dictionary<string, IPaymentState> _statesByName;

    public PaymentStateMachine()
    {
        IPaymentState[] states =
        {
            new InitiatedState(),
            new FundsHeldState(),
            new SentToBillerState(),
            new UnknownState(),
            new FailedState(),
            new CompletedState(),
            new RejectedState(),
            new RefundedState()
        };

        _statesByName = states.ToDictionary(s => s.Name, StringComparer.OrdinalIgnoreCase);
    }

    public void EnsureTransitionAllowed(string currentStatus, string nextStatus)
    {
        if (!_statesByName.TryGetValue(currentStatus, out var state))
        {
            throw new InvalidOperationException($"Unknown payment status '{currentStatus}'.");
        }

        if (!state.CanTransitionTo(nextStatus))
        {
            throw new InvalidOperationException($"A payment cannot go from '{currentStatus}' to '{nextStatus}'.");
        }
    }
}
