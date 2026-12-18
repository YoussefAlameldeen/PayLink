# ER diagram

```mermaid
erDiagram
  Customers ||--o| Wallets : owns
  Agents ||--o| Wallets : owns
  Wallets ||--o{ Transactions : has
  Payments ||--o{ Transactions : moves
  Payments ||--o{ PaymentHistory : logs
  Payments |o--o| Commissions : pays
  Payments ||--o{ Notifications : triggers
  Billers ||--o{ Services : offers
  Services ||--|| Fees : priced_by
  Customers ||--o{ Payments : makes
  Services ||--o{ Payments : for
  Settlements ||--o{ SettlementItems : contains
  SettlementItems |o--|| Payments : matches
```
