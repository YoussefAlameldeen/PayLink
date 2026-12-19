using PayLink.Application.Interfaces;
using PayLink.Application.Notifications;

namespace PayLink.Application.Events;

// The actual work done when a PaymentFinishedEvent is handled - shared by
// the real RabbitMQ consumer and the in-process test publisher, so both
// paths notify the customer exactly the same way.
public static class PaymentFinishedEventHandler
{
    public static async Task HandleAsync(IPayLinkDbContext context, IPaymentNotifier notifier, PaymentFinishedEvent evt)
    {
        var payment = await context.Payments.FindAsync(evt.PaymentId);
        if (payment == null)
        {
            return;
        }

        await notifier.NotifyAsync(payment, evt.Status);
    }
}
