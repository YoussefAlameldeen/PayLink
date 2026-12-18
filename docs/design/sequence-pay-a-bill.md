# Sequence: pay a bill

```mermaid
sequenceDiagram
  participant C as Customer
  participant Api as PaymentsController
  participant PS as PaymentService
  participant Fraud as FraudCheckService
  participant Fee as FeeService
  participant Biller as IBillerAdapter
  participant Notif as PaymentNotifier

  C->>Api: POST /api/payments
  Api->>PS: PayAsync(...)
  PS->>PS: check idempotency key
  PS->>Fee: CalculateFeeAsync
  PS->>Fraud: RunChecksAsync (blocked -> velocity -> daily limit)
  alt fraud check fails
    PS-->>Api: Rejected
  else passes
    PS->>PS: lock wallet, check balance, hold funds (FundsHeld)
    PS->>Biller: PayAsync (SentToBiller)
    alt biller times out
      PS-->>Api: Unknown
    else biller answers
      alt success
        PS->>PS: release hold as spent (Completed)
        PS->>Notif: NotifyAsync("Completed")
      else failure
        PS->>PS: release hold back to wallet (Failed -> Refunded)
        PS->>Notif: NotifyAsync("Failed")
      end
      PS-->>Api: Payment
    end
  end
  Api-->>C: PaymentResponse
```
