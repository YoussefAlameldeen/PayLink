using PayLink.Domain.Entities;

namespace PayLink.Application.Notifications;

public class PaymentNotifier : IPaymentNotifier
{
    private readonly IEnumerable<IPaymentObserver> _observers;

    public PaymentNotifier(IEnumerable<IPaymentObserver> observers)
    {
        _observers = observers;
    }

    public async Task NotifyAsync(Payment payment, string eventType)
    {
        foreach (var observer in _observers)
        {
            await observer.NotifyAsync(payment, eventType);
        }
    }
}
