# Pattern note: Chain of Responsibility - fraud checks

## Problem
Section 2.7 asks for several independent fraud rules (blocked account,
velocity, daily limit), each of which can reject a payment on its own, and
says a 4th rule should be addable without touching the others.

## Code before (the naive version)
```csharp
public async Task<string?> CheckFraud(int customerId, decimal amount)
{
    if (await IsBlocked(customerId)) return "Account is blocked.";
    if (await ExceedsVelocity(customerId)) return "Too many payments too fast.";
    if (await ExceedsDailyLimit(customerId, amount)) return "Over the daily limit.";
    return null;
}
```

## AI prompt and answer
Prompt: "These three checks are unrelated to each other but all live in one
method - what if we need a 4th check later, or want to skip one in a test?"
The AI suggested Chain of Responsibility: each check is its own class with
a `SetNext`, and `FraudCheckService` just runs the chain's head.

## Critique
The AI's first draft had each check class call the next one even when it
itself failed (so a blocked account would still run the velocity check
and the limit check, wastefully). Fixed so a check that rejects the
payment stops the chain right there and returns its own reason, instead
of continuing.

## Final code
See [`FraudChecks/`](../../src/PayLink.Application/FraudChecks/) and
`FraudCheckService.cs`, which wires `BlockedAccountCheck -> VelocityCheck
-> DailyLimitCheck` once, in that order.
