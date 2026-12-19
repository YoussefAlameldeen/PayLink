# Pattern note: Strategy - fee calculation

## Problem
Section 2.3 of the brief lists three fee types (fixed, percentage-with-minimum,
tiered), and admins can change which type a service uses, or add a new type
later, without a redeploy. A single method with `if (type == "Fixed") ... else
if (type == "Percentage") ...` would need editing every time a fee type is
added, and would mix three unrelated calculations in one place.

## Code before (the naive version)
```csharp
public decimal CalculateFee(Service service, decimal amount)
{
    if (service.FeeType == "Fixed") return service.FeeAmount;
    if (service.FeeType == "Percentage")
    {
        var fee = amount * service.FeePercentage / 100;
        return Math.Max(fee, service.MinimumFee);
    }
    if (service.FeeType == "Tiered")
    {
        return amount <= service.TierThreshold ? service.FeeAmount : service.TierAmountAbove;
    }
    throw new InvalidOperationException("Unknown fee type");
}
```

## AI prompt and answer
Prompt: "This fee method is going to grow every time we add a fee type -
can you turn it into something that scales without touching this method
again?" The AI's answer was the Strategy pattern: one `IFeeStrategy` per
fee type, each only knowing its own math, and a `FeeService` that builds a
dictionary of `{ type name -> strategy }` from whatever `IFeeStrategy`
implementations are registered, then looks the service's fee type up in
that dictionary.

## Critique
The dictionary-of-strategies approach is good, but the AI's first draft had
`FeeService` new up each strategy itself (`new FixedFeeStrategy()` etc.)
inside its constructor, which meant `FeeService` still had to be edited to
add a type - defeating the point. Fixed by having the DI container hand
`FeeService` an `IEnumerable<IFeeStrategy>` instead, so registering a new
strategy in `Program.cs` is the only change a new fee type needs.

## Final code
See [`FeeStrategies/`](../../src/PayLink.Application/Services/FeeStrategies/)
and [`FeeService.cs`](../../src/PayLink.Application/Services/FeeService.cs).
`FeeService` takes `IEnumerable<IFeeStrategy>` and builds the lookup from
each strategy's own `FeeType` property.
