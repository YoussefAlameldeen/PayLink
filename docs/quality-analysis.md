# Quality analysis: performance, availability, modifiability

## Performance
Target (section 3.4): sustain 100 payments/sec. `PerformanceTests.cs`
(`tests/PayLink.IntegrationTests`) fires 200 concurrent payments across
200 different customers/wallets over real HTTP and asserts throughput
stays >= 100/sec; it passes comfortably against the InMemory provider
locally. The one deliberate bottleneck is `PaymentService`'s per-wallet
`SemaphoreSlim` (hard case 4) - two payments from the *same* wallet are
serialized on purpose, so throughput against a single wallet is bounded by
how fast one payment completes, not by this NFR. That is the correct
trade-off: correctness for one customer's balance matters more than raw
throughput against that one wallet.

## Availability
Three single points of failure exist, each handled differently:
- **SQL Server**: no failover configured. Acceptable for a student project;
  documented as a gap, not solved.
- **RabbitMQ** (Notifications, see ADR 0002): both the publisher and the
  consumer catch a connection failure and degrade to a no-op instead of
  throwing. A payment completes normally even if RabbitMQ is down - the
  customer just does not get notified for that payment.
- **Biller adapters**: `BillerAdapterResolver` resolves one adapter per
  payment. A `Task.WhenAny` race against `BillerTimeoutSeconds` means one
  slow/down biller cannot block a payment forever - it becomes `Unknown`
  and is retried later (FR-13) - and a failure in one biller's adapter has
  no path to affect a different biller's adapter, since each payment only
  ever touches the one adapter it resolved.

## Modifiability
The brief's own test of this is the ElectroCo v2 change request
(`docs/change-request-electroco-v2.md`): it changed only
`ElectroCoAdapter.cs`, nothing else, because the Adapter pattern keeps
`PaymentService` ignorant of any biller's wire format. The same holds for
adding a fee type (one new `IFeeStrategy`, see
`docs/patterns/strategy-fees.md`) and a fraud rule (one new chain link,
see `docs/patterns/chain-of-responsibility-fraud.md`) - in every case the
change is additive (one new file registered in `Program.cs`), not a
change to an existing class.
