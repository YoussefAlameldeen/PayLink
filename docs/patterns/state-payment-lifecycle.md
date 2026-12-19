# Pattern note: State - payment life cycle

## Problem
Section 2.5 defines a strict life cycle (Initiated -> FundsHeld ->
SentToBiller -> Completed/Failed/Unknown/Rejected, Completed -> Refunded)
and says no other transition is allowed. A `Payment.Status` string field
alone does not stop code from setting it to anything, in any order.

## Code before (the naive version)
```csharp
payment.Status = "Completed"; // nothing stops this from any previous status
await _context.SaveChangesAsync();
```

## AI prompt and answer
Prompt: "I need the payment status changes to actually match the diagram -
right now any code anywhere could set Status to any string." The AI
suggested the State pattern: one small class per status, each only
declaring the statuses it is allowed to move to, and a
`PaymentStateMachine` that every status change must go through.

## Critique
The AI's first version put the allowed-transitions list as a static
`switch` inside `PaymentStateMachine` itself, one case per status - which
is the same "edit one big method for every change" problem the pattern is
supposed to avoid. Reworked so each state class (`CompletedState`,
`FailedState`, ...) declares its own allowed next states in its
constructor, and the state machine just asks the current state object,
not a switch.

## Final code
See [`PaymentStates/`](../../src/PayLink.Application/PaymentStates/) and
`PaymentStateMachine.cs`. `CompletedState` allows `"Refunded"` - a
deliberate addition beyond the base diagram, for FR-27 (refund after
completion), documented here rather than silently changing the diagram.
