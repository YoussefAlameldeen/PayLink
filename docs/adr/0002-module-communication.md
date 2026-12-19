# ADR 0002: RabbitMQ for Notifications, direct call for Reconciliation

## Status
Accepted (superseded the earlier "stay synchronous" decision below)

## Context
Section 3.2 of the brief asks the architecture to evolve toward event-driven
communication for Notifications and Reconciliation. These modules do not
need to block the payment flow.

## Options considered
1. **Message queue (RabbitMQ/Azure Service Bus)** - fully decoupled, survives a crash mid-send, but adds infrastructure the project does not otherwise need, and a second moving part to deploy, monitor and explain.
2. **Direct, synchronous call** (what `PaymentService` did originally, via `IPaymentNotifier`) - simplest, but a slow or down SMS/push provider could, in theory, slow down the payment response.
3. **In-process event + background dispatch** (e.g. a `Channel<T>` the Api drains on a background service) - decouples timing without adding external infrastructure.

## Decision
Option 1, for Notifications: `PaymentService` publishes a `PaymentFinishedEvent`
(`IEventPublisher`) and no longer knows `IPaymentNotifier` exists at all.
`RabbitMqEventPublisher` (Infrastructure) puts it on a durable queue;
`RabbitMqNotificationConsumer` (a `BackgroundService` in Api) is the only
thing that still calls `IPaymentNotifier.NotifyAsync`. docker-compose runs a
`rabbitmq` container next to the database.

If RabbitMQ is unreachable (plain `dotnet run`, or CI without docker compose),
both sides degrade to a no-op instead of failing the payment - notifications
are a side channel, never the payment itself. Tests use an in-process
publisher (`InProcessEventPublisher`) that calls the same handler inline, so
unit tests can still assert a notification happened immediately.

Reconciliation stays a direct, on-demand call (`POST /api/reconciliation/run`)
- it already reacts to an uploaded settlement file rather than to every
payment, so a queue would add infrastructure without changing when it runs.

## Consequences
- A notification is now "fire and forget" from the payment's point of view - the payment finishes even if RabbitMQ (or the SMS/push provider behind the consumer) is down; the customer simply does not get notified for that payment.
- One more moving part to run locally and in CI (`docker-compose up` starts it; the graceful no-op fallback means `dotnet run` alone still works for everything except actually sending a notification).
- Reconciliation remains the simpler, synchronous design - documented here as a deliberate choice, not an oversight.
