namespace PayLink.Application.PaymentStates;

public abstract class PaymentStateBase : IPaymentState
{
    private readonly HashSet<string> _allowedNextStates;

    protected PaymentStateBase(string name, params string[] allowedNextStates)
    {
        Name = name;
        _allowedNextStates = new HashSet<string>(allowedNextStates, StringComparer.OrdinalIgnoreCase);
    }

    public string Name { get; }

    public bool CanTransitionTo(string nextStateName) => _allowedNextStates.Contains(nextStateName);
}
