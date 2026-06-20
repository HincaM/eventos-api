# Skill: Architecture (DDD + Hexagonal + CQRS)

## Layers

* Domain — entities, value objects, aggregates, domain services, domain events. No external dependencies.
* Application — use cases (commands/queries), application services, repository contracts (ports). Depends only on Domain.
* Infrastructure — repository implementations, DbContext, external service adapters. Implements ports.
* Presentation (Eventos.Api) — endpoints. Depends on Application/Infrastructure via DI.

## DDD Rules

* Business rules belong to the Domain.
* Aggregates enforce consistency and protect invariants.
* Favor value objects over primitives.
* Design around business concepts, not database tables.
* Infrastructure must not leak into the Domain.

## Hexagonal Rules

* Always define inbound ports (use case interfaces) and outbound ports (repository/external service contracts) in Application.
* Infrastructure implements ports; never the other way around.
* No repository implementations in Application.
* No framework dependencies in Domain.
* No direct database access from Presentation.

## CQRS Rules

* Commands modify state; Queries read state and must not change it.
* Dependency flow: Handler -> Application Service -> Repository.
* Handlers only: receive request, invoke application service, return result.
* Handlers must not: access repositories/DbContext directly, implement business logic, execute SQL.
* Business logic lives in Domain and Application Services, never in handlers or endpoints.
