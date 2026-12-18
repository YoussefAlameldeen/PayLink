# Change request: ElectroCo API v2

## What changed
ElectroCo now requires amounts in piasters (amount x 100) instead of EGP,
and a signature on every call.

## What we changed
One file: `src/PayLink.Application/Billers/ElectroCoAdapter.cs`. The
conversion to piasters and the signature happen inside `PayAsync`, before
the (simulated) outbound call. Its public contract (`IBillerAdapter`) did
not change.

## What we did NOT touch
- `PaymentService` - still calls `adapter.PayAsync(amount, billerInput)` exactly as before.
- `Program.cs` DI registration - still `AddScoped<IBillerAdapter, ElectroCoAdapter>()`.
- Every other adapter (AquaCo, TopUpNet) and every test for them.
- The database schema.

## Why this proves the architecture works
The brief's Adapter pattern exists exactly so a biller-side API change is
contained to its own adapter class. This change request is the test of
that claim: a real v2 migration touched one file.

## Verification
`HardCase1`-style payment tests for ElectroCo (see `PaymentServiceTestHelper`
and `HardCaseTests`) still pass unchanged after this file was rewritten -
only the biller reference prefix changed from `ELC-` to `ELC2-`.
