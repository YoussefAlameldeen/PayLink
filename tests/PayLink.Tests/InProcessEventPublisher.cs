using PayLink.Application.Events;
using PayLink.Application.Interfaces;
using PayLink.Application.Notifications;

namespace PayLink.Tests;

// Test double for IEventPublisher: calls the same handler the real RabbitMQ
// consumer would, but inline, so a test can assert on the notification
// right after PayAsync returns instead of waiting on a real queue.
public class InProcessEventPublisher : IEventPublisher
{
    private readonly IPayLinkDbContext _context;
    private readonly IPaymentNotifier _notifier;

    public InProcessEventPublisher(IPayLinkDbContext context, IPaymentNotifier notifier)
    {
        _context = context;
        _notifier = notifier;
    }

    public Task PublishPaymentFinishedAsync(PaymentFinishedEvent evt) =>
        PaymentFinishedEventHandler.HandleAsync(_context, _notifier, evt);
}
