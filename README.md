# PayLink

Bill-payment/wallet backend, .NET 8, Clean Architecture.

## Run locally (Docker)
```
docker compose up --build
```
API at http://localhost:8080, Swagger at http://localhost:8080/swagger, a minimal UI at http://localhost:8080/.

## Run locally (no Docker)
Needs SQL Server LocalDB and the .NET 8 SDK.
```
dotnet ef database update --project src/PayLink.Infrastructure --startup-project src/PayLink.Api
dotnet run --project src/PayLink.Api
```

## Tests
```
dotnet test
```
`tests/PayLink.Tests` covers fee strategies, the payment state machine, and
one automated test per hard case from the brief's section 2.7.

## Project layout
- `src/PayLink.Domain` - entities, no dependencies
- `src/PayLink.Application` - business logic, design patterns, depends only on Domain
- `src/PayLink.Infrastructure` - EF Core, SQL Server
- `src/PayLink.Api` - controllers, DI wiring, minimal UI
- `tests/PayLink.Tests` - unit + hard-case tests
- `docs/` - requirements, design diagrams, ADRs, prompt log, deployment comparison, final report
