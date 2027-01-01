---
id: TD-003
status: rejected
category: open-question
systems: [inventory]
modules: [core]
areas: [stock, quantity, business-rules]
last_verified: 2027-01-01
verified_against: "9af087d2d58c915b88b5e6195048488cd285a85f"
---

# TD-003 — Negative stock balances after stock decreases

## Description

The original historical finding questioned whether a stock
decrease should be permitted to produce a negative recorded
stock balance.

Inventory Core allows stock decreases to exceed the currently
recorded quantity while rejecting negative physical stock counts.

## Evidence

- `Inventory.Core.Domain`
  - `Quantity.Create`
  - `Quantity.Subtract`
  - `InventoryStock.ApplyDecrease`
  - `InventoryStock.Adjust`
  - `InventoryStock.Restore`

- `Inventory.Core.Application`
  - `StockMutationService.DecreaseAsync`
  - `StockMutationService.AdjustAsync`
  - `DecreaseStockCommandValidator`
  - `AdjustStockCommandValidator`
  - `ApplyStockCountCommandValidator`

- `Inventory.Core.Infrastructure`
  - `InventoryStockConfiguration`
  - `InventoryStockMapper`

A recorded stock balance of 5 followed by a decrease of 8
can produce a recorded stock balance of -3.

A physical stock count of -3 is rejected.

These observations are based on static implementation review.

## Impact

Negative recorded stock balances allow inventory operations
to continue when administrative processing temporarily lags
behind physical inventory movements.

Consumers requiring strict stock availability guarantees may
require additional business policies.

## Resolution

Rejected following historical decision review and clarification
of the intended business behavior.

Negative recorded stock balances are intentionally supported by
the existing Inventory Core behavior.

A recorded stock balance represents an administrative inventory
position and may temporarily differ from physically available
stock.

For example, warehouse picking may occur after replenishment
has physically taken place but before the corresponding inventory
movement has been recorded.

Physical stock counts must remain non-negative.

The absence of a general prohibition against negative recorded
stock balances does not constitute a defect or an established
technical limitation requiring remediation.

Consumer-configurable stock behavior remains a potential future
capability and requires separate assessment.

This decision does not establish that every consumer must permit
negative stock balances or that all operations involving negative
quantities behave correctly.

Reservation coverage and shortage handling remain separate
concerns.

## Related artifacts

- TD-002 — Undefined reservation coverage and shortage policies
