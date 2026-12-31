# Architecture overview

DomainSystems contains .NET libraries for consumers that need technical capabilities,
inventory management or both. A consumer that tracks stock can use Inventory Core.
A consumer that also holds stock for later use can add Reservations.

## Purpose

Use this overview to find the code behind a capability and to understand which
dependencies a change might affect. The **approved direction** comes from the
[architecture decisions](#architecture-decision-records). **Current implementation**
describes the source tree. An observed pattern alone does not establish a requirement.

## Project architecture

**Approved direction.** Common owns technical capabilities. Domain systems own business
concepts, rules and invariants. Consumers select the capabilities they need.

Arrows point from consumer to dependency. Solid arrows summarize current project
references. Dashed arrows illustrate possible uses by an external consumer. The
consumer is conceptual and the boxes do not represent deployment units.

```mermaid
flowchart LR
    Client["Consumer application, game or tool"]
    subgraph Inventory
        Reservations["Reservations"]
        Core["Core"]
        Reservations --> Core
    end
    Common["Common technical libraries"]
    Core --> Common
    Reservations --> Common
    Client -.-> Core
    Client -.-> Reservations
    Client -.-> Common
```

A module-level arrow to Common means that some projects use selected libraries.
The Domain projects have no direct Common project references.

## Repository structure

| Entry point | What to look for |
|---|---|
| [DomainSystems.slnx](../../DomainSystems.slnx) | All library projects |
| [Common.slnx](../../src/Common/Common.slnx) | Technical building blocks grouped by capability |
| [Inventory.slnx](../../src/Systems/Inventory/Inventory.slnx) | Core and Reservations, each with Domain, Application and Infrastructure projects |
| [Directory.Build.props](../../Directory.Build.props) | Shared build settings and target framework |
| [Directory.Packages.props](../../Directory.Packages.props) | Central package versions |

## Common

### Responsibilities

**Approved direction.** A capability belongs in Common when its purpose is technical
and consumers can use it without inheriting another domain's business rules.
[ADR-0001](../adr/0001-common-responsibilities.md) describes the criteria for
extraction, ownership and maintenance.

### Technical capabilities

**Current implementation.** Start with the area that owns the technical concern.

| Area | Examples |
|---|---|
| [Foundation](../../src/Common/Foundation), [Results](../../src/Common/Results) | Optional values, result types and problem reporting |
| [Messaging](../../src/Common/Messaging) | Request handling, pipelines, event contracts, inbox and outbox support |
| [Persistence](../../src/Common/Persistence) | Concurrency, transactions, resilient execution and Entity Framework Core integrations |
| [Resilience](../../src/Common/Resilience) | Retry support and transient failure detection |
| [Caching](../../src/Common/Caching), [Collections](../../src/Common/Collections), [Pagination](../../src/Common/Pagination) | Caching, registry and paging capabilities |

### Provider-specific integrations

The [SQL Server persistence integration](../../src/Common/Persistence/Common.Persistence.EntityFrameworkCore.SqlServer)
includes duplicate key conflict detection. The [SQL Server resilience integration](../../src/Common/Resilience/Common.Resilience.SqlServer)
detects transient failures. These are examples of isolating provider knowledge.
Whether a portable equivalent is useful depends on the guarantees a consumer needs.

## Domain systems

### Domain ownership

**Approved direction.** Each domain owns the meaning of its concepts and the policies
that govern them. Similar validation rules in two domains may warrant investigation.
Sharing requires agreement on semantics, scope, ownership and dependencies.
There is no mandatory Shared layer.

### Core functionality

Inventory Core owns the minimum stock management capability. It must remain usable
without optional extensions. Independent use does not require separate deployment,
an executable host or a particular package layout.

### Optional modules

An extension can depend on Core and several justified prerequisites. It retains
ownership of its own behavior even when multiple modules consume it. A prerequisite
must remain usable without its extensions. The selected combination must preserve
the applicable business invariants and consistency guarantees.

## Inventory

### Inventory Core

**Current implementation.** [Core](../../src/Systems/Inventory/Core) owns
`InventoryItem`, `Quantity`, `InventoryStock` and `InventoryMutation`. Application
code handles stock increases, decreases, adjustments, counts and stock queries.
[StockMutationService](../../src/Systems/Inventory/Core/Inventory.Core.Application/Stock/Services/StockMutationService.cs)
loads or creates stock and passes stock changes and pending mutations to repositories.

### Reservations

[Reservations](../../src/Systems/Inventory/Reservations) uses Core items and quantities.
It owns the reservation lifecycle, reserved capacity and stock availability model.
Its use cases include reserving, adjusting, releasing, cancelling, expiring and
committing reservations, as well as searching reservations and querying availability.

### Current module relationships

The diagram shows **direct project references between the six Inventory projects**.
Each arrow corresponds to a `ProjectReference` in the source project. References
to Common and external packages are omitted. Arrows do not describe call order.

```mermaid
flowchart TB
    subgraph Reservations
        RI["Infrastructure"]
        RA["Application"]
        RD["Domain"]
        RI --> RA
        RI --> RD
        RA --> RD
    end
    subgraph Core
        CI["Infrastructure"]
        CA["Application"]
        CD["Domain"]
        CI --> CA
        CA --> CD
    end
    RI --> CI
    RA --> CA
    RA --> CD
    RD --> CD
```

The cross-module references originate in
[Reservations.Domain](../../src/Systems/Inventory/Reservations/Inventory.Reservations.Domain/Inventory.Reservations.Domain.csproj),
[Reservations.Application](../../src/Systems/Inventory/Reservations/Inventory.Reservations.Application/Inventory.Reservations.Application.csproj)
and [Reservations.Infrastructure](../../src/Systems/Inventory/Reservations/Inventory.Reservations.Infrastructure/Inventory.Reservations.Infrastructure.csproj).
Core has no reverse project reference to Reservations.

## Architectural layers

**Approved direction.** [ADR-0002](../adr/0002-module-and-dependency-boundaries.md)
defines the boundaries and the process for evaluating exceptions.

### Domain

Domain owns business behavior and value objects. It must remain testable without a
host, database or transport. Dependencies on a prerequisite module's Domain are
permitted when justified. Common and external technical library dependencies require
explicit architectural justification and approval.

### Application

Application coordinates use cases using Domain models, interfaces and technical
capabilities. It must remain independent of concrete Infrastructure projects.

### Infrastructure

Infrastructure supplies technical implementations of Application abstractions.
The Inventory projects use Entity Framework Core contexts, persistence entities,
mappers and repositories. Cross-module Infrastructure dependencies need explicit
evaluation of ownership, optionality and consistency.

## Dependency boundaries

Evaluate direct, transitive and runtime dependencies. Circular project dependencies
are prohibited. New cross-system dependencies and material boundary changes require
architectural review and approval. The existing Reservations-to-Core Infrastructure
reference is evidence of current coupling. It grants no general permission to add
similar references.

## Current implementation patterns

The following examples describe the current code. They do not prescribe a universal
slice layout, pipeline order, event mechanism or transaction strategy.

### Domain modeling

The model uses Domain-Driven Design patterns. For example,
[InventoryStock](../../src/Systems/Inventory/Core/Inventory.Core.Domain/Models/InventoryStock.cs)
keeps the stock quantity and pending mutations together.
[Quantity](../../src/Systems/Inventory/Core/Inventory.Core.Domain/Models/Quantity.cs)
checks units during arithmetic. [InventoryReservationCapacity](../../src/Systems/Inventory/Reservations/Inventory.Reservations.Domain/Models/InventoryReservationCapacity.cs)
rejects releasing more than the reserved quantity. These local checks alone cannot
guarantee consistency across concurrent operations.

### Use case organization

Inventory Application projects group requests, handlers and validators by use case,
a Vertical Slice Architecture pattern. Shared application services coordinate work
across slices. Follow [CommitReservation](../../src/Systems/Inventory/Reservations/Inventory.Reservations.Application/Reservations/CommitReservation)
to see how one operation crosses the module boundary.

### Validation and pipelines

The commit request validator rejects an empty reservation identifier. Common's
[ValidationBehavior](../../src/Common/Messaging/Common.Messaging.Async/Pipelines/ValidationBehavior.cs)
aggregates request validation results and can return a failure before invoking the
handler. The effective pipeline depends on runtime registration. Separately,
[InventoryReservation](../../src/Systems/Inventory/Reservations/Inventory.Reservations.Domain/Models/InventoryReservation.cs)
guards lifecycle operations such as expiration.

### Messaging and events

Common provides synchronous and asynchronous request handling, a
[Domain Event interface](../../src/Common/Messaging/Common.Messaging.Abstractions/Events/Domain/IDomainEvent.cs)
and an [Integration Event contract](../../src/Common/Messaging/Common.Messaging.Integration.Contracts/IIntegrationEvent.cs).
Their availability does not establish event publication or delivery guarantees for Inventory.

Under ADR-0002, the owning domain defines the meaning of a business occurrence.
Application and Infrastructure coordinate technical processing. A stock mutation
record alone is insufficient evidence of an event dispatched to another consumer.

### Persistence and transactions

The reservation commit path illustrates where to investigate consistency.

1. [CommitReservationCommandHandler](../../src/Systems/Inventory/Reservations/Inventory.Reservations.Application/Reservations/CommitReservation/CommitReservationCommandHandler.cs)
   asks an `IResilientTransactionExecutor` to execute an `IReservationService` operation.
2. [ReservationService.CommitReservationAsync](../../src/Systems/Inventory/Reservations/Inventory.Reservations.Application/Reservations/Services/ReservationService.cs)
   checks the reservation and capacity, calls Core to decrease stock, commits the
   domain reservation and requests capacity and reservation updates.
3. Core persists through [InventoryDbContext](../../src/Systems/Inventory/Core/Inventory.Core.Infrastructure/Persistence/InventoryDbContext.cs).
   Reservations uses [InventoryReservationDbContext](../../src/Systems/Inventory/Reservations/Inventory.Reservations.Infrastructure/InventoryReservationDbContext.cs).
   The domain method `Commit()` changes reservation state. The database commit
   occurs separately in the transaction infrastructure.

### Resilience

Common's [ResilientTransactionExecutor](../../src/Common/Persistence/Common.Persistence.Resilience/Execution/ResilientTransactionExecutor.cs)
creates a service scope per attempt and resolves the service and transaction executor.
[TransactionExecutor](../../src/Common/Persistence/Common.Persistence.Transactions/Execution/TransactionExecutor.cs)
begins a transaction, invokes the operation, prepares participants, saves through an
injected unit of work and commits on success. It also handles rollback on failure.

## Known limitations and open architectural questions

| Observation | What remains to be established |
|---|---|
| Reservation commit touches two contexts. The Common executor saves through one injected unit of work. | How does runtime composition enlist both contexts, and what happens if one write fails or an attempt is retried? Atomicity across both contexts is unverified. |
| Core can change stock independently. Reservations maintains separate capacity. | Which guarantees apply when a count falls below reserved stock, or a reservation expires before capacity is updated? |
| Extensions may need to influence prerequisite operations. | Which interactions must run before completion, which need atomic coordination, and which can use later notifications? |
| Source references show module dependencies. | Which runtime registrations and integration checks demonstrate independent Core use and the guarantees of each selected module combination? |

These questions require evidence and, where behavior is undecided, an explicit
decision. They do not establish defects or authorize changes.

## Architecture Decision Records

- [ADR-0001 — Common responsibilities](../adr/0001-common-responsibilities.md)
- [ADR-0002 — Module and dependency boundaries](../adr/0002-module-and-dependency-boundaries.md)

## Related documentation

Use the [Common source tree](../../src/Common) and [Inventory source tree](../../src/Systems/Inventory)
to check implementation details against the decisions above.
