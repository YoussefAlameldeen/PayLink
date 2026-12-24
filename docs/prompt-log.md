# AI prompt log

Entries are in the order they happened. "Verdict" says what we did with the AI's first answer.

| # | Prompt (summarized) | AI's first answer | Verdict |
|---|---|---|---|
| 1 | Explain whether the design patterns were chosen freely or required | Confirmed the 5 implemented patterns map to section 3.4 of the brief, but flagged that "Factory" (also suggested for billers) was never literally built - only a resolver/dictionary | **Accepted the gap as correctly identified**; resolver/dictionary kept as-is since it satisfies the same need without an extra class hierarchy |
| 2 | Build fraud checks as Chain of Responsibility | Correctly chained blocked-account -> velocity -> daily-limit checks | **Accepted**, then verified live: 6 rapid payments completed, the 7th was rejected and the account was blocked for 10 minutes in the real database |
| 3 | Interpret "more than 5 payments in 60 seconds blocks the account" | Implemented velocity count as "payments before this one", so the 6th still succeeds and the 7th is the one rejected | **Accepted as a reasonable reading**, documented explicitly as a resolved ambiguity (not a certainty) in requirements.md |
| 4 | Credit agent commissions | Commission was being recorded in the `Commissions` table but never actually paid into any wallet - agents had no wallet at all | **Fixed.** Added `AgentId` to `Wallet` (nullable alongside `CustomerId`), migration applied, commission now credited as a real `Transaction`, verified live (2.5 EGP fee -> 1.00 EGP agent balance) |
