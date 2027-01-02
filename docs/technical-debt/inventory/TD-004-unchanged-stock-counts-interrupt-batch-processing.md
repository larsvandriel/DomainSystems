---
id: TD-004
status: open
category: defect
systems: [inventory]
modules: [core]
areas: [stock, stock-counts, adjustments, mutation-history, transactions]
last_verified: 2027-01-01
verified_against: "61a2315e863ccfa5cbedc5b2721cebf248b8af7e"
---

# TD-004 — Unchanged stock counts interrupt batch processing

## Description

A valid physical stock count that matches the currently recorded
quantity can cause an unexpected exception and interrupt the
processing of a stock count batch.

`ApplyStockCountCommandHandler` delegates every stock count line
to `StockMutationService.AdjustAsync`.

This operation implements explicit stock adjustment behavior and
attempts to create an adjustment mutation even when the normalized
counted quantity equals the recorded quantity.

The domain mutation factory correctly rejects adjustment mutations
that do not represent a quantity change.

The stock count workflow does not distinguish between a physical
observation that confirms the recorded quantity and an observation
that requires an actual stock correction.

### Expected behavior

A valid stock count that matches the recorded quantity must complete
successfully without creating an adjustment mutation.

An unchanged count must not interrupt the processing of other
valid stock count lines.

When a stock record is initialized through a first count of zero,
the initialization must be preserved without creating an additional
adjustment mutation.

Explicit stock adjustments retain their existing requirement that
the recorded quantity must change.

## Evidence

- `Inventory.Core.Application`
  - `ApplyStockCountCommandValidator`
  - `ApplyStockCountCommandHandler`
  - `AdjustStockCommandHandler`
  - `StockMutationService.AdjustAsync`
  - `StockMutationService.GetOrCreateStockAsync`
  - `StockMutationService.SaveStockAndMutationsAsync`

- `Inventory.Core.Domain`
  - `InventoryStock.Create`
  - `InventoryStock.Adjust`
  - `InventoryStock.ApplyMutation`
  - `InventoryMutation.CreateAdjustment`

- `Common.Persistence.Transactions`
  - `TransactionExecutor`

A representative sequence based on the current implementation:

1. Establish a recorded stock quantity of 10.
2. Submit a valid stock count line containing a quantity of 10
   in the same unit.
3. Normalize the counted quantity.
4. Delegate the count to the explicit stock adjustment operation.
5. Attempt to create an adjustment mutation with equal previous
   and new quantities.
6. Encounter an `InvalidOperationException`.

A representative batch may contain the following quantities.

| Item | Recorded | Counted | Difference |
|---|---:|---:|---:|
| A | 100 | 95 | -5 |
| B | 50 | 53 | +3 |
| C | 20 | 20 | 0 |
| D | 75 | 70 | -5 |

Processing item C can interrupt the batch before item D is
processed and cause the transaction executor to attempt a rollback.

The same condition can occur when a missing stock record is
initialized at zero and the first counted quantity is also zero.

Equivalent quantities expressed in different supported units
may produce the same condition after normalization.

These observations are based on static implementation review.
Runtime behavior and database rollback have not been verified.

## Impact

A correct physical stock observation can prevent an otherwise
valid batch from completing successfully.

Valid stock corrections within the same batch may remain
uncommitted.

Consumers may be forced to retrieve and filter existing inventory
quantities before submitting physical counts, introducing
unnecessary complexity and potential concurrency issues.

Initial stock registration through a first count of zero can
also be affected.

## Business context

The owner confirmed that explicit stock adjustments and physical
stock counts represent different business operations.

An explicit stock adjustment requires a change to the recorded
quantity.

A physical stock count establishes an observed quantity and may
confirm that the existing recorded quantity is correct.

Inventory mutations represent actual changes to recorded stock,
with stock initialization as a distinct lifecycle event.

The existing initialization approach establishes a stock balance
of zero before applying subsequent mutations.

Representative expected mutation history:

| Scenario | Initial mutation | Adjustment mutation |
|---|---|---|
| First count of 0 | null to 0 | None |
| First count of 10 | null to 0 | 0 to 10 |
| Existing stock of 10, count of 10 | None | None |
| Existing stock of 10, count of 8 | None | 10 to 8 |

An unchanged physical observation does not require an inventory
mutation.

## Potential approaches

- Distinguish physical stock count processing from explicit
  stock adjustment processing.
- Treat unchanged quantities as successful no-ops for existing
  stock records.
- Preserve required stock initialization and its initial mutation
  when processing a first count of zero.
- Reuse applicable stock retrieval, quantity normalization,
  mutation and persistence functionality.
- Avoid unnecessary persistence operations for unchanged
  existing stock.

A dedicated stock count operation within the existing application
service is a possible implementation approach.

The concrete implementation remains subject to separate assessment.

## Dependencies and constraints

- Preserve the existing semantics of explicit stock adjustments.
- Preserve the domain invariant that adjustment mutations require
  an actual quantity change.
- Preserve validation of non-negative physical stock counts.
- Compare quantities following applicable unit normalization.
- Preserve the distinction between stock initialization and
  subsequent stock mutations.
- Preserve transaction consistency for batch operations.
- Avoid unnecessary inventory mutations, database updates and
  concurrency token changes.
- Preserve rollback behavior for genuine processing failures.

## Related considerations

Recording physical stock observations independently of inventory
mutations is a potential future capability.

An optional stock counting extension could support count history,
count sessions, audit requirements and reconciliation.

Stock movements occurring between a physical observation and its
administrative processing can also affect the validity of a count.

Potential future strategies include stock movement restrictions,
snapshot validation and time-based reconciliation.

Handling unchanged counts does not independently establish a
guarantee that submitted physical observations remain current.

These considerations require separate assessment and do not
automatically expand the scope of this defect.

## Related artifacts

- ADR-0002 — Module and dependency boundaries
- TD-003 — Negative stock balances after stock decreases
