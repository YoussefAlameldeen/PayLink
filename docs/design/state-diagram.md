# Payment state diagram

Matches section 2.5 of the brief, plus one extra arrow (Completed -> Refunded)
added for FR-27 - see "Ambiguities found and decisions made" in requirements.md.

```mermaid
stateDiagram-v2
  [*] --> Initiated
  Initiated --> FundsHeld
  Initiated --> Rejected
  FundsHeld --> SentToBiller
  SentToBiller --> Completed
  SentToBiller --> Failed
  SentToBiller --> Unknown
  Unknown --> Completed
  Unknown --> Failed
  Failed --> Refunded
  Completed --> Refunded : support refund (FR-27)
  Rejected --> [*]
  Completed --> [*]
  Refunded --> [*]
```
