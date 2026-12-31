# Future ideas

## Purpose

Keep useful possibilities for DomainSystems visible until a concrete need warrants
investigation. Each entry describes a situation that could make the idea worthwhile.

## Interpretation

These ideas are non-binding. They establish no requirements, architectural decisions,
implementation commitments, priorities or delivery dates. The accepted ADRs linked
below describe the constraints that apply if an idea is explored.

When an idea becomes concrete, follow the applicable change and approval workflow.
Replace the entry with a reference to the resulting artifact or remove it when it
no longer adds context. Record existing technical problems in the
[technical debt register](technical-debt/README.md).

## Common and technical capabilities

### Additional persistence providers

A consumer using PostgreSQL could motivate a provider alongside SQL Server.
Which transaction, concurrency and retry guarantees could both providers support?
Which failure classifications would need provider-specific implementations?

## Domain systems and modules

### Inventory Locations

A game might track how much stock is in each location. An optional Locations
module could own location identity and placement rules while a consumer that
only needs stock totals continues to use Core alone.

### Reservations at a location

If consumers need to reserve stock at a particular location, explore composing
Reservations and Locations. Would the use case justify a separate extension,
or could existing module operations cover it? Consider what should happen when
reserved stock moves between locations.

## Shared concepts and responsibilities

Several domains might agree on the format of a postal code, VAT ID or company
registration number. Before sharing a definition, identify who owns it and which
rules really coincide. Two domains could recognize the same postal code format
while accepting different delivery destinations.

Any Shared component would require architectural assessment. Each consuming
domain retains its own business policies.

## Architectural exploration

### How extensions react to changes in Core

Consider a stock count that leaves less stock than an extension has reserved.
Would the extension need to constrain the operation, coordinate an update in the
same transaction or react after completion? The required timing and failure
behavior would guide the choice of mechanism. Core must remain usable on its own.

## Related documentation

- [Architecture overview](architecture/overview.md)
- [ADR-0001 — Common responsibilities](adr/0001-common-responsibilities.md)
- [ADR-0002 — Module and dependency boundaries](adr/0002-module-and-dependency-boundaries.md)
