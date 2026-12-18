# Domain class diagram

```mermaid
classDiagram
  class Customer { int Id; string Name; string Phone; string VerificationLevel; bool IsBlocked; DateTime? BlockedUntil }
  class Agent { int Id; string Name; string Phone; bool IsActive }
  class Wallet { int Id; int? CustomerId; int? AgentId }
  class Transaction { long Id; int WalletId; string Type; decimal Amount; long? PaymentId; DateTime Date }
  class Biller { int Id; string Name; bool IsActive }
  class Service { int Id; int BillerId; decimal MinAmount; decimal MaxAmount }
  class Fee { int Id; int ServiceId; string Type; decimal? Amount; decimal? Percentage; decimal? MinimumFee; decimal? TierThreshold; decimal? TierAmountAbove }
  class Payment { long Id; string IdempotencyKey; int CustomerId; int WalletId; int? AgentId; int ServiceId; decimal AmountDue; decimal Fee; decimal Total; string Status; string? BillerReference; DateTime Date }
  class PaymentHistory { long Id; long PaymentId; string Status; string? Reason; DateTime Date }
  class Commission { long Id; long PaymentId; int AgentId; decimal Amount }
  class Notification { long Id; int CustomerId; long? PaymentId; string Channel; string Message; string Status; int RetryCount }
  class Setting { string SettingKey; string SettingValue }
  class AuditLog { long Id; string Entity; string EntityId; string Action; string PerformedBy; DateTime Date }
  class Settlement { long Id; int BillerId; DateTime Date }
  class SettlementItem { long Id; long SettlementId; string BillerReference; decimal Amount; long? MatchedPaymentId; bool IsFlagged }

  Customer "1" --> "1" Wallet
  Agent "1" --> "1" Wallet
  Wallet "1" --> "*" Transaction
  Payment "1" --> "*" Transaction
  Payment "1" --> "*" PaymentHistory
  Payment "0..1" --> "1" Commission
  Payment "1" --> "*" Notification
  Biller "1" --> "*" Service
  Service "1" --> "1" Fee
  Customer "1" --> "*" Payment
  Service "1" --> "*" Payment
  Settlement "1" --> "*" SettlementItem
  SettlementItem "0..1" --> "1" Payment
```
