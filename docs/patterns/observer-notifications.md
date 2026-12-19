# Pattern note: Observer - notifications

## Problem
Section 2.7 (FR-22/23) wants both SMS and push sent on a payment's
completion or failure, each retried independently up to
`NotificationMaxRetries` times before being marked `Undelivered`.
`PaymentService` should not need to know SMS and push even exist.

## Code before (the naive version)
```csharp
await _smsGateway.SendAsync(customer.Phone, BuildSmsText(payment));
await _pushGateway.SendAsync(customer.Id, BuildPushText(payment));
```
directly inside `PaymentService`, with no retry and no record of whether
either one actually got through.

## AI prompt and answer
Prompt: "Payment completion needs to notify by SMS and push, each with
their own retry-then-give-up behaviour, without PaymentService caring how
many channels there are." The AI's answer was the Observer pattern:
`PaymentService` calls one `IPaymentNotifier.NotifyAsync`, which fans out
to every registered `IPaymentObserver` (`SmsObserver`, `PushObserver`),
each independently retrying its own gateway and recording a `Notification`
row.

## Critique
The first draft had `PaymentNotifier` await each observer one at a time,
so a slow SMS retry loop would delay the push notification too. Changed
to run every observer concurrently (`Task.WhenAll`), since the two
channels genuinely do not depend on each other.

## Final code
See [`Notifications/`](../../src/PayLink.Application/Notifications/):
`IPaymentObserver.cs`, `PaymentNotifier.cs`, `SmsObserver.cs`,
`PushObserver.cs`. Since this session's event-driven change (ADR 0002),
`PaymentNotifier` itself is now called from `RabbitMqNotificationConsumer`
rather than directly from `PaymentService` - the Observer pattern inside
it did not need to change at all for that move.
