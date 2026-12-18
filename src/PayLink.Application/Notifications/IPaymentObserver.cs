using PayLink.Domain.Entities;

namespace PayLink.Application.Notifications;

// Observer pattern: PaymentService does not know or care who is
// listening for "a payment finished" events, or how many observers
// there are. Adding a new channel (email, for example) later means
// adding one new class here - PaymentService does not change.
public interface IPaymentObserver
{
    // eventType is "Completed" or "Failed".
    Task NotifyAsync(Payment payment, string eventType);
}
