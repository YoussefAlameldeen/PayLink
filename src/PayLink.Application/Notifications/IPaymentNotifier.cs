using PayLink.Domain.Entities;

namespace PayLink.Application.Notifications;

// The Subject in the Observer pattern - PaymentService calls this one
// method, and it tells every registered observer.
public interface IPaymentNotifier
{
    Task NotifyAsync(Payment payment, string eventType);
}
