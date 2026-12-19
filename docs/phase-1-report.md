# PayLink - Phase 1 Report

## 1. Requirements
26 user stories covering customers, agents and admins, with 6 measurable
non-functional requirements (throughput, availability, security, etc.) and
a list of ambiguities found in the brief with the decision made for each.
Full detail in `docs/requirements.md`.

## 2. Architecture
Layered Clean Architecture, 4 projects: Domain (no dependencies) ->
Application (business logic, depends only on Domain) -> Infrastructure
(EF Core, implements Application's interfaces) -> Api (ASP.NET Core
controllers, wires everything via DI).

**Why:** gives the dependency-inversion benefit microservices give (swap
Infrastructure or a biller adapter without touching business rules)
without the operational cost of running several services for a project
this size. Alternatives considered (microservices, single project with
folders only) and why they were rejected are in
`docs/adr/0001-architecture-style.md`.

Two further decisions:
- `docs/adr/0002-module-communication.md`: how modules talk to each other
  (direct call vs. event-driven), and where each is used.
- `docs/adr/0003-concurrency-control.md`: per-wallet locking to avoid
  double-spending.

## 3. Design diagrams
Mermaid source diagrams (not screenshots) in `docs/design/`:
- `use-case.md`
- `domain-class.md`
- `sequence-pay-a-bill.md`
- `sequence-refund.md`
- `state-diagram.md`
- `er-diagram.md`

## 4. Change-request analysis
`docs/change-request-electroco-v2.md` walks through a biller API migration
(ElectroCo v2) and shows the change stays inside `ElectroCoAdapter.cs`
only, confirming the Adapter pattern's isolation benefit.

## 5. Deployment plan
`docs/deployment-comparison.md` compares local Docker Compose against
cloud options, and documents the rollback plan.

## 6. Project skeleton
- Docker Compose skeleton (Api + SQL Server) with a two-command run path
  (see `README.md`).
- CI skeleton (`.github/workflows/ci.yml`): restore, build, test on every
  push/PR.

## 7. AI usage
`docs/prompt-log.md` records the prompts used so far and how the output
was judged, not just accepted.
