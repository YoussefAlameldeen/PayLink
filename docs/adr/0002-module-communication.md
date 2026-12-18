# ADR 0002: Direct in-process calls for Notifications and Reconciliation, not a message queue

## Status
Accepted

## Context
Section 3.2 of the brief asks the architecture to evolve toward event-driven
communication for Notifications and Reconciliation. These modules do not
need to block the payment flow.

## Options considered
1. **Message queue (RabbitMQ/Azure Service Bus)** - fully decoupled, survives a crash mid-send, but adds infrastructure the project does not otherwise need, and a second moving part to deploy, monitor and explain.
2. **Direct, synchronous call** (what PaymentService does today via `IPaymentNotifier`) - simplest, but a slow or down SMS/push provider could, in theory, slow down the payment response.
3. **In-process event + background dispatch** (e.g. a `Channel<T>` the Api drains on a background service) - decouples timing without adding external infrastructure.

## Decision
Option 2 for now (Observer pattern, direct call), with the seam for option 3 already in place: `PaymentService` only knows about `IPaymentNotifier.NotifyAsync`, never about SMS or Push directly. Moving to a background-dispatched event, or later a real queue, means changing what sits behind `IPaymentNotifier` - not `PaymentService`.

## Consequences
- Today, a very slow notification gateway would add to the request's latency. Documented as a known limitation (see NFR 1 in requirements.md), acceptable for the project's current scale.
- Reconciliation already runs as a separate, on-demand operation (`POST /api/reconciliation/run`), not inside the payment flow - it is already "event-driven" in the sense that it reacts to an uploaded settlement file, not to every payment.
