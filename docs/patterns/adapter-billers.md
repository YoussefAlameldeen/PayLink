# Pattern note: Adapter - biller integrations

## Problem
Section 2.4 requires at least 3 billers, each with a different protocol
shape (REST/JSON, SOAP-style XML, async callback). `PaymentService` should
not need to know which biller it is talking to, or change when a 4th biller
is added.

## Code before (the naive version)
```csharp
public async Task<bool> PayBiller(Payment payment, Biller biller, string input)
{
    if (biller.Name == "ElectroCo")
    {
        // build ElectroCo's piaster amount + signature, call its endpoint
    }
    else if (biller.Name == "AquaCo")
    {
        // build AquaCo's XML envelope, call its SOAP endpoint
    }
    else if (biller.Name == "TopUpNet")
    {
        // call TopUpNet's REST endpoint, expect "accepted" now and a callback later
    }
    ...
}
```

## AI prompt and answer
Prompt: "Each biller needs totally different request/response handling -
how do I keep PaymentService from having a branch per biller forever?"
The AI proposed the Adapter pattern: one `IBillerAdapter` per biller behind
a single `PayAsync(amount, billerInput)` shape, resolved by name through a
`BillerAdapterResolver` built from whichever adapters are registered.

## Critique
The first draft had `BillerAdapterResolver` throw on an unknown biller name
only inside `PayAsync`, which meant a typo in a new biller's `Name` column
would fail at payment time instead of at startup. Left as is deliberately
(documented, not "fixed") since validating every biller name at startup
would need a stricter admin-side check that is out of scope here - but it
is the reason `BillersController.Create` exists at all, instead of editing
the Billers table by hand.

## Final code
See [`IBillerAdapter.cs`](../../src/PayLink.Application/Billers/IBillerAdapter.cs),
`ElectroCoAdapter.cs`, `AquaCoAdapter.cs`, `TopUpNetAdapter.cs` and
`BillerAdapterResolver.cs` in the same folder. The ElectroCo v2 change
request ([docs/change-request-electroco-v2.md](../change-request-electroco-v2.md))
only ever touched `ElectroCoAdapter.cs` - proof the adapter boundary holds.
