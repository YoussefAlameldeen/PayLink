# Use-case diagram

```mermaid
graph LR
  Customer((Customer))
  Agent((Agent))
  Support((Support))
  Admin((Admin))
  Biller((Biller system))

  Customer --> UC1[Create account / wallet]
  Customer --> UC2[Top up wallet]
  Customer --> UC3[Pay a bill]
  Customer --> UC4[Check fee]
  Customer --> UC5[Request refund]
  Agent --> UC3
  Agent --> UC6[Earn commission]
  Support --> UC7[Search payment history]
  Support --> UC8[Unblock account]
  Support --> UC5
  Admin --> UC9[Add/edit/disable biller]
  Admin --> UC10[Edit settings]
  Admin --> UC11[View daily totals]
  Admin --> UC12[Run reconciliation]
  UC3 --> Biller
  Biller --> UC13[Send callback]
  Biller --> UC12
```
