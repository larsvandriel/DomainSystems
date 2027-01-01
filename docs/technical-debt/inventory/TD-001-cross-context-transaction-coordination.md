---
id: TD-001
status: open
category: architectural-risk
systems: [inventory]
modules: [core, reservations]
areas: [persistence, transactions, consistency, dependency-injection, resilience]
last_verified: 2027-01-01
verified_against: "100ada55deab8d5b68ee981e101f8d2bb8d4ffd4"
---

# TD-001 — Cross-context transaction coordination

## Description

Committing an inventory reservation involves a single business
operation that prepares changes across Inventory Core and
Inventory Reservations.

The participating repositories use separate Entity Framework Core
DbContexts.

The existing standard transaction infrastructure does not demonstrate
how changes across both contexts are persisted and committed within
a single atomic consistency boundary.

The current single-context implementations remain valid candidates
for consumers that require only one DbContext.

## Required behavior

The following business requirement was confirmed during the
historical technical debt review.

Committing an inventory reservation must atomically persist:

- The inventory stock update.
- The corresponding stock mutation history.
- The reservation status transition.
- The release of reservation capacity.

All four changes must be committed successfully together.

A failed operation must not leave partially persisted business
changes. Pending transactional changes must be rolled back when
the operation fails before successful completion.

This requirement is independent of the selected persistence
architecture and transaction coordination mechanism.

## Evidence

### Application orchestration

[CommitReservationCommandHandler](../../../src/Systems/Inventory/Reservations/Inventory.Reservations.Application/Reservations/CommitReservation/CommitReservationCommandHandler.cs)
executes the reservation operation through
[IResilientTransactionExecutor](../../../src/Common/Persistence/Common.Persistence.Resilience/Execution/IResilientTransactionExecutor.cs).

[ReservationService.CommitReservationAsync](../../../src/Systems/Inventory/Reservations/Inventory.Reservations.Application/Reservations/Services/ReservationService.cs#L156)
invokes the [Core stock mutation service](../../../src/Systems/Inventory/Core/Inventory.Core.Application/Stock/Services/StockMutationService.cs),
releases reservation capacity and commits the reservation domain model.

### Persistence boundaries

[InventoryStockRepository](../../../src/Systems/Inventory/Core/Inventory.Core.Infrastructure/Persistence/Repositories/InventoryStockRepository.cs)
and [InventoryMutationRepository](../../../src/Systems/Inventory/Core/Inventory.Core.Infrastructure/Persistence/Repositories/InventoryMutationRepository.cs)
use [InventoryDbContext](../../../src/Systems/Inventory/Core/Inventory.Core.Infrastructure/Persistence/InventoryDbContext.cs).

[InventoryReservationRepository](../../../src/Systems/Inventory/Reservations/Inventory.Reservations.Infrastructure/Persistence/Repositories/InventoryReservationRepository.cs)
and [InventoryReservationCapacityRepository](../../../src/Systems/Inventory/Reservations/Inventory.Reservations.Infrastructure/Persistence/Repositories/InventoryReservationCapacityRepository.cs)
use [InventoryReservationDbContext](../../../src/Systems/Inventory/Reservations/Inventory.Reservations.Infrastructure/InventoryReservationDbContext.cs).

The repositories prepare changes within their respective contexts.

### Transaction infrastructure

[TransactionExecutor](../../../src/Common/Persistence/Common.Persistence.Transactions/Execution/TransactionExecutor.cs)
receives a single `ITransactionManager` and `IUnitOfWork`.

The standard [`EfUnitOfWork<TDbContext>`](../../../src/Common/Persistence/Common.Persistence.EntityFrameworkCore/EfUnitOfWork.cs)
implementation invokes `SaveChangesAsync` on a single injected DbContext.

The standard [`EfTransactionManager<TDbContext>`](../../../src/Common/Persistence/Common.Persistence.EntityFrameworkCore/EfTransactionManager.cs)
implementation starts a transaction through its injected DbContext.

[`AddCommonPersistenceEntityFrameworkCore<TDbContext>`](../../../src/Common/Persistence/Common.Persistence.EntityFrameworkCore/DependencyInjection/ServiceCollectionExtensions.cs)
registers `IUnitOfWork` and `ITransactionManager` using unkeyed
`TryAddScoped` registrations.

Registering both DbContexts through the existing defaults does not
independently establish coordinated persistence or transaction
participation.

### Verification limitations

The finding was verified through static source inspection.

No complete Inventory runtime composition demonstrating coordinated
persistence was identified during the review.

No partial database commit has been reproduced through runtime or
integration testing.

## Impact

Depending on runtime composition, the application could report
success while persisting only part of the intended operation.

Potential consequences include:

- Stock decreases without corresponding reservation updates.
- Committed reservations without corresponding stock decreases.
- Incorrect reservation capacity.
- Incorrect stock availability.
- Inconsistent stock mutation history.
- Duplicate stock changes during retries.

## Potential approaches

### Preferred direction

Investigate retaining separate DbContexts for independently
maintained Inventory modules while providing reusable transaction
coordination capabilities through Common.

A shared relational database with separate DbContexts and optionally
separate database schemas is the preferred initial scenario.

This direction may preserve module independence, existing persistence
implementations and selective consumption of technical capabilities.

Evaluate whether existing transaction abstractions can support
coordinated persistence without unnecessary changes to application
handlers or single-context consumers.

### Alternative approaches

- A composable DbContext supporting optional module configurations.
- A composite unit of work combined with coordinated transaction
  participation.
- Other transaction coordination mechanisms that satisfy the
  required atomicity guarantee.

### Decision status

The preferred technical direction is non-binding.

The database topology, transaction coordination mechanism and
concrete implementation remain subject to future investigation
and explicit approval.

## Dependencies and constraints

- Inventory owns the business consistency requirements.
- Inventory composition determines the participating modules and
  persistence components.
- Common may provide reusable, domain-independent technical
  coordination capabilities.
- Consumers determine which technical capabilities they require.
- Common must remain independent of Inventory business knowledge.
- Inventory Core must remain independently usable.
- Optional modules must not introduce mandatory reverse dependencies.
- Existing single-context consumers must be considered when
  evaluating changes to shared transaction infrastructure.
- Evaluate provider independence and provider-specific requirements
  according to the guarantees that can actually be supported.

## Open questions

- How should participating DbContexts share transaction and
  connection ownership?
- How should multiple persistence participants be registered
  and resolved?
- Can the existing transaction abstractions and participant model
  support the required coordination?
- How should transaction retries and uncertain commit outcomes
  be handled?
- Which database topologies must be supported?
- How should transaction coordination behave when optional modules
  are added or removed?

## Verification considerations

Future verification should cover:

- Successful persistence of all participating business changes.
- Rollback when a participating persistence operation fails.
- Concurrency conflicts affecting either DbContext.
- Retry behavior and prevention of duplicate business effects.
- Independent operation of single-context consumers.
- Inventory Core operation without optional modules.

Use appropriate integration tests to verify actual relational
transaction behavior.

## Related artifacts

- [ADR-0001 — Common responsibilities](../../adr/0001-common-responsibilities.md)
- [ADR-0002 — Module and dependency boundaries](../../adr/0002-module-and-dependency-boundaries.md)
- [Architecture overview — Persistence and transactions](../../architecture/overview.md#persistence-and-transactions)
- Historical references — CX-INV-008, CX-INV-017, D23
