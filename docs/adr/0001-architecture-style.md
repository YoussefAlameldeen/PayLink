# ADR 0001: Layered Clean Architecture, not microservices

## Status
Accepted

## Context
Section 3 of the brief asks for a clear architecture and allows evolving
toward event-driven/service-based pieces later. The team is small (one
developer) and the project is time-boxed.

## Options considered
1. **Microservices** - one deployable per bounded context (Payments, Notifications, Reconciliation). Best isolation, but needs service discovery, network calls, distributed tracing - too much overhead for the project's size and timeline.
2. **Single project, folders only** - fastest to start, but nothing stops Infrastructure code (EF Core) leaking into business logic, which the brief explicitly warns against.
3. **Layered Clean Architecture, 4 projects** (Domain, Application, Infrastructure, Api) - Application depends only on Domain; Infrastructure implements Application's interfaces; Api wires it together. One deployable, but enforced boundaries at compile time.

## Decision
Option 3. It gives the dependency-inversion benefit microservices give (swap Infrastructure, or a biller adapter, without touching business rules) without the operational cost of running several services for a project this size.

## Consequences
- Notifications (Observer) and Reconciliation are already decoupled enough from PaymentService that each could become its own service later with no change to the business logic itself - only to how it is invoked (event bus instead of a direct method call). See ADR 0002.
