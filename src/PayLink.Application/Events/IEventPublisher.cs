namespace PayLink.Application.Events;

// PaymentService no longer calls the notifier directly - it publishes an
// event instead. In production this goes over RabbitMQ (Infrastructure);
// tests use an in-process publisher that calls the same handler inline.
// This is the "Notifications evolved to event-driven" step from section 3.4.
public interface IEventPublisher
{
    Task PublishPaymentFinishedAsync(PaymentFinishedEvent evt);
}
