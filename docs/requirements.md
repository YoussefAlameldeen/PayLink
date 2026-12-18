# PayLink Requirements

## User stories

| # | As a... | I want to... | So that... | Priority | Given / When / Then |
|---|---|---|---|---|---|
| 1 | customer | create an account and wallet | I can start using PayLink | Must | Given valid name/phone, when I register, then a customer and an empty wallet are created |
| 2 | customer | top up my wallet | I have money to pay bills | Must | Given a positive amount, when I top up, then my available balance increases by that amount |
| 3 | customer | see my wallet balance | I know how much I can spend | Must | Given any state, when I check my balance, then it equals the sum of my Available transactions |
| 4 | customer | pay a bill | my bill is settled | Must | Given enough balance and valid limits, when I pay, then the payment reaches Completed and the biller confirms |
| 5 | customer | be quoted the fee before paying | I know the total cost | Must | Given a service and amount, when I ask for the fee, then the correct strategy (Fixed/Percentage/Tiered) is applied |
| 6 | customer | not be charged twice for one request | a retry is safe | Must | Given the same idempotency key, when I pay again, then the original payment is returned, not a new one |
| 7 | customer | be blocked from paying outside my daily limit | fraud risk is limited | Must | Given my limit is exceeded, when I pay, then the payment is Rejected with a clear reason |
| 8 | customer | be blocked after too many payments in a short time | my account is protected from abuse | Must | Given >5 payments in 60s, when I pay again, then my account is blocked for 10 minutes |
| 9 | customer | get an SMS/push message when my payment finishes | I know the outcome without checking the app | Should | Given a payment reaches Completed or Failed, when that happens, then I receive one message per channel |
| 10 | customer | request a refund of a completed payment | I get my money back if something was wrong | Should | Given a Completed payment, when support approves a refund, then the money returns to my wallet |
| 11 | support agent | search a payment and see its full history | I can help a customer with a dispute | Must | Given a payment id, when I search it, then I see every status it has been through |
| 12 | support agent | manually unblock a customer | a false positive is corrected | Should | Given a blocked customer, when I unblock them, then they can pay again immediately |
| 13 | admin | add, edit or disable a biller | the catalog of billers stays current without a redeploy | Must | Given a biller change, when I save it, then new payments reflect it immediately |
| 14 | admin | change a fee or limit value | business rules can be tuned without a redeploy | Must | Given a Settings key, when I update its value, then the next payment uses the new value |
| 15 | admin | see how much moved through the system today | I can report daily volume | Should | Given a date, when I ask for daily totals, then I see completed count, total amount and total fees |
| 14b | agent | be paid a commission for payments I process | I am compensated for my work | Should | Given a completed payment with an agent, when it completes, then 40% of the fee is credited to the agent's wallet |
| 16 | operations | reconcile a biller's settlement file against our records | mismatches are caught, not trusted blindly | Must | Given a settlement line, when it disagrees with our Payments table, then it is flagged, not silently accepted |
| 17 | operations | have a late/duplicate biller callback handled safely | a payment is never double-processed | Must | Given a payment already finished, when a second callback arrives, then it is ignored and logged |
| 18 | operations | know a payment is "unknown" instead of guessing | money is never silently lost or duplicated | Must | Given the biller does not answer within the timeout, when that happens, then the payment becomes Unknown, not Completed or Failed |
| 19 | operations | run the system locally with one command | onboarding a new developer is fast | Should | Given Docker is installed, when I run docker compose up, then the API and database are both running |
| 20 | operations | have CI catch a broken build | bugs are caught before merge | Must | Given a push or PR, when CI runs, then build and tests must pass before merge |
| 21 | developer | add a new biller without touching PaymentService | the system is easy to extend | Must | Given a new IBillerAdapter class, when it is registered, then PaymentService needs zero changes |
| 22 | developer | add a new fraud check without touching PaymentService | business rules can grow safely | Should | Given a new IFraudCheck class in the chain, when it is added, then PaymentService needs zero changes |
| 23 | developer | see every payment transition logged | debugging a stuck payment is possible | Must | Given any status change, when it happens, then a PaymentHistory row records it with a reason |
| 24 | developer | have every money movement in an audit trail | money movements are traceable | Must | Given a completed or refunded payment, when it happens, then an AuditLog row is written |
| 25 | customer | get a clear error for an invalid amount | I understand why my payment was rejected | Must | Given an amount outside MinAmount/MaxAmount, when I pay, then I get a specific rejection reason |

## Non-functional requirements (measurable)

1. A pay-a-bill request completes in under 2 seconds for a biller that answers within its timeout.
2. Biller timeout is configurable per Settings (`BillerTimeoutSeconds`, default 10s) without a redeploy.
3. The system supports at least 2 concurrent payments against the same wallet without allowing a negative balance (hard case 4).
4. Test coverage on `PayLink.Application` is at least 70% (see CI coverage report).
5. A failed notification is retried up to `NotificationMaxRetries` (default 3) times before being marked Undelivered.
6. All 8 hard cases in section 2.7 of the brief have one automated test each (see `tests/PayLink.Tests/HardCaseTests.cs`), and CI must keep them passing.

## Ambiguities found and decisions made

- **Velocity rule wording** ("more than 5 payments in 60 seconds blocks the account"): does the 6th request itself get blocked, or only the one after it? Decision: count payments *before* the current one; the 6th still succeeds, the 7th is rejected and triggers the block. Reasoning: the rule describes a pattern already observed, not the request that completes the pattern.
- **Completed -> Refunded**: the state diagram in section 2.5 marks Completed as final, but FR-27 (customer-requested refund) needs a payment to move out of Completed. Decision: added one extra, explicit arrow (Completed -> Refunded) on top of the base diagram, used only by the support-refund endpoint, never by the normal pay flow.
- **Biller timeout -> Unknown**: the brief does not say how a timeout is implemented. Decision: a `Task.WhenAny` race against `BillerTimeoutSeconds`; if the biller call is still running when the timeout fires, the payment becomes Unknown and a later `/callback` resolves it.
- **Concurrency protection (hard case 4)**: the brief does not specify locking strategy. Decision: a per-wallet in-process lock (`SemaphoreSlim`) around the balance-check-then-hold section. This protects a single Api instance; running several instances behind a load balancer would need a database-level lock instead (documented limitation).
- **Agent commission payout**: the brief says agents earn 40% of the fee but does not say where that money lives. Decision: agents get their own Wallet row (same table, `AgentId` instead of `CustomerId`), credited via a normal Transaction - consistent with "balances are never stored, always computed."
