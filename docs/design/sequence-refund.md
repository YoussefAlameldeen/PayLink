# Sequence: refund a completed payment

```mermaid
sequenceDiagram
  participant Support
  participant Api as PaymentsController
  participant PS as PaymentService
  participant DB as Database
  participant Notif as PaymentNotifier

  Support->>Api: POST /api/payments/{id}/refund
  Api->>PS: RefundCompletedPaymentAsync(id, reason)
  PS->>DB: find payment, must be Completed
  PS->>DB: add Transaction (Available += Total)
  PS->>PS: TransitionTo(Refunded)
  PS->>DB: AuditLog "RefundedAfterCompletion"
  PS->>Notif: NotifyAsync("Failed" template - money returned)
  PS-->>Api: Payment (Refunded)
  Api-->>Support: PaymentResponse
```
