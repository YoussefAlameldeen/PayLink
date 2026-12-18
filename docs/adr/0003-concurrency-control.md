# ADR 0003: In-process per-wallet lock for concurrent payments

## Status
Accepted

## Context
Hard case 4 requires that two payments from the same wallet, arriving at
the same moment, cannot both pass the balance check and overdraw the wallet.

## Options considered
1. **Database pessimistic lock** (`SELECT ... WITH (UPDLOCK)` / SQL `SERIALIZABLE` transaction) around the balance-check-then-hold section - correct across any number of Api instances, but adds SQL Server-specific code and a longer-held transaction.
2. **Optimistic concurrency** (a rowversion on Wallet, retry on conflict) - avoids locking, but needs retry logic and still allows one request to do wasted work before failing.
3. **In-process lock** (`SemaphoreSlim` keyed by wallet id, inside `PaymentService`) - zero extra infrastructure, easy to read and test, but only serializes requests handled by the *same* Api process.

## Decision
Option 3, as the minimum that satisfies hard case 4 for this project's deployment (a single Api instance per environment). This is called out directly in the code comment on `PaymentService._walletLocks` and in requirements.md's ambiguities list.

## Consequences
- If PayLink is ever scaled to multiple Api instances behind a load balancer, this lock stops being sufficient and must be replaced with option 1 or 2 before that deployment change ships.
