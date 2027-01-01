---
id: TD-002
status: open
category: open-question
systems: [inventory]
modules: [core, reservations]
areas: [stock, reservations, availability, consistency, business-rules, concurrency]
last_verified: 2027-01-01
verified_against: "3aea1b6a1f86bd8f9c92a2e9a4372669010b12f5"
---

# TD-002 — Undefined reservation coverage and shortage policies

## Description

Inventory Reservations currently checks the total reserved quantity
against recorded stock when creating or changing reservation quantities.

Inventory Core stock decreases, adjustments and stock counts do not
consult reservation capacity. These operations can reduce recorded
stock below the quantity reserved by existing reservations.

A shortage can be legitimate business behavior. Physical stock
discrepancies, damaged goods, delayed administrative processing and
other operational circumstances can leave existing reservations
insufficiently covered.

Different consumers may also require fundamentally different
reservation guarantees.

The expected behavior for reservation coverage, stock reductions,
shortage recovery and reservation fulfillment has not been fully
established.

The current implementation provides a particular combination of
business rules without establishing whether that combination is
appropriate for all supported consumer scenarios.

## Evidence

### Stock mutations

The following operations can change recorded stock independently
of reservation capacity.

- `Inventory.Core.Application`
  - `StockMutationService.DecreaseAsync`
  - `StockMutationService.AdjustAsync`
  - `DecreaseStockCommandHandler`
  - `AdjustStockCommandHandler`
  - `ApplyStockCountCommandHandler`

### Reservation management

The following operations evaluate or modify reservation quantities,
reservation capacity and fulfillment state.

- `Inventory.Reservations.Application`
  - `ReservationService.CreateReservationAsync`
  - `ReservationService.AdjustReservationAsync`
  - `ReservationService.CommitReservationAsync`

- `Inventory.Reservations.Domain`
  - `InventoryReservationCapacity`

Creating or changing a reservation quantity currently requires the
resulting total reserved quantity to remain within recorded stock.

Committing a reservation uses the Core stock decrease operation.

### Stock availability

The following components determine and expose stock availability.

- `Inventory.Reservations.Application`
  - `GetStockAvailabilityQueryHandler`
  - `GetCurrentStockAvailabilityQueryHandler`

- `Inventory.Reservations.Domain`
  - `InventoryStockAvailability.Create`

The overload used by the availability queries limits the returned
available quantity to a minimum of zero.

### Representative scenario

1. Establish a recorded stock quantity of 10.
2. Reserve a quantity of 8.
3. Decrease recorded stock by 5 without releasing reservations.

| Quantity | Before decrease | After decrease |
|---|---:|---:|
| Recorded stock | 10 | 5 |
| Reserved quantity | 8 | 8 |
| Mathematical availability | 2 | -3 |
| Reported available quantity | 2 | 0 |
| Reservation shortage | 0 | 3 |

The shortage can be derived from the recorded and reserved
quantities.

Reducing the reservation from 8 to 7 can subsequently be rejected
because the resulting reserved quantity still exceeds recorded
stock, even though the operation would reduce the shortage.

Committing the original reservation can produce a negative recorded
stock balance if the complete operation succeeds.

These observations are based on static implementation review.
Runtime behavior and concurrent execution have not been verified.

## Impact

Consumers cannot assume that existing reservations remain fully
covered after independent stock mutations.

The current behavior may be appropriate for some consumers and
unsuitable for others.

Unresolved reservation policies affect:

- Guarantees provided when creating a reservation.
- Protection of reserved quantities against other stock mutations.
- Processing of physical stock corrections.
- Stock availability reporting.
- Adjustment and cancellation of existing reservations.
- Full and partial reservation fulfillment.
- Recovery from existing shortages.
- Consistency across concurrent operations.
- Coordination between Inventory Core and optional extensions.

An available quantity of zero alone does not distinguish fully
reserved stock from an existing shortage.

Changes to reservation behavior may also affect existing consumer
expectations and public contracts.

## Business context

The owner identified several legitimate consumer scenarios during
the historical technical debt review.

| Scenario | Relevant business requirement |
|---|---|
| Warehouse stock discrepancies | Physical corrections may reveal insufficient stock for existing reservations. |
| Delayed warehouse administration | Recorded stock may temporarily differ from physically available stock. |
| Make-to-order production | Reservations may exceed current stock when future supply is expected. |
| Limited-capacity ticket sales | Strict capacity protection may be required to prevent overselling. |

A consumer may also require different behavior for individual
products, locations or operational contexts within the same
application.

These scenarios establish the need to evaluate different business
requirements. They do not establish mandatory support for every
scenario or a specific implementation.

## Potential approaches

Consider separating domain invariants from consumer-configurable
business policies.

Potential policy responsibilities include:

- Determining whether reservations may exceed recorded stock.
- Protecting reserved quantities against regular stock consumption.
- Handling shortages caused by physical stock corrections.
- Determining whether fulfillment requires sufficient stock.
- Supporting partial fulfillment where required.
- Permitting operations that reduce an existing shortage.
- Exposing shortages explicitly to consumers.

Strongly typed configuration and targeted business policy
extension points are possible implementation approaches.

Built-in behavior could support common business scenarios, while
justified extension points could accommodate consumer-specific
requirements.

The configuration mechanism, supported policy combinations,
selection scope and extension contracts remain undecided.

Additional capabilities such as partial fulfillment and future
availability calculations may require separate functional changes.

## Dependencies and constraints

- Preserve the independent usability of Inventory Core.
- Keep reservation-specific business knowledge within its owning
  module.
- Avoid introducing a dependency from Core on Reservations.
- Preserve domain invariants and internal consistency regardless
  of the selected business policies.
- Consider how extensions influence relevant operations exposed
  by their prerequisite modules.
- Evaluate whether consumers can bypass selected reservation
  guarantees through alternative operation paths.
- Consider concurrent stock and reservation mutations when
  defining consistency guarantees.
- Preserve transaction consistency when an operation affects
  multiple modules.
- Consider existing reservations and stock balances when changing
  business policies.
- Consider policy consistency across application instances that
  share persistent inventory data.

The general policy governing negative recorded stock balances
remains a separate concern. Both concerns may benefit from a
consistent configuration approach while retaining their respective
module responsibilities.

## Open questions

### Reservation guarantees

- What guarantees does a reservation provide?
- May newly created reservations exceed recorded stock?
- May regular stock consumption reduce the coverage of existing
  reservations?
- Should future supply influence reservation capacity?

### Shortage handling

- How should physical corrections affecting existing reservations
  be processed?
- Which operations should remain available during a shortage?
- Should a reservation reduction be permitted when it improves
  an existing shortage without fully resolving it?
- Should shortages be explicitly exposed to consumers?

### Fulfillment

- Should fulfillment require sufficient recorded stock?
- Should partial fulfillment be supported?
- Should fulfillment be deferred when insufficient stock exists?
- Under which circumstances may fulfillment produce a negative
  recorded stock balance?

### Configuration and consistency

- Which business rules should remain fixed domain invariants?
- Which behaviors should consumers be able to configure?
- At which level should business policies be selected?
- How should conflicting policy combinations be handled?
- How should policy changes affect existing inventory data?
- How should selected guarantees be enforced across concurrent
  operations and optional modules?

## Related artifacts

- ADR-0002 — Module and dependency boundaries
- TD-001 — Cross-context transaction coordination
