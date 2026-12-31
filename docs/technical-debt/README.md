# Technical debt

Use this register to find known problems before designing a change and to preserve
evidence for later decisions. Each independently manageable finding has one Markdown
file. That file owns its status, evidence, impact and resolution.

- **Preparing a change?** Start with [OpenSpec integration](#openspec-integration).
- **Found a problem?** Check [discovery and authorization](#discovery-and-authorization)
  before using the [record template](#record-template).
- **Closing an item?** Follow [resolution and archive](#resolution-and-archive).

## Scope and classification

Record an existing limitation, a demonstrated defect or a concrete uncertainty
about existing behavior. Use the [categories](#categories) below to distinguish
what has been verified from what still needs investigation.

A missing feature, an unimplemented historical intention or a possible improvement
does not by itself establish debt. Put relevant future possibilities in
[Future ideas](../ideas.md). Keep prioritization and delivery planning separate.
No scores, estimates, assignees, deadlines or manually maintained indexes are required.

## Directory structure

Choose the directory according to who owns the underlying problem. Create directories
under `docs/technical-debt/` only when needed.

| Directory | Responsibility |
|---|---|
| `common/` | Technical building blocks maintained in Common |
| `inventory/` | Inventory behavior and interactions between Inventory modules |
| `<system>/` | Concerns owned by another domain system as it is introduced |
| `cross-cutting/` | Repository-wide concerns or issues spanning systems without a single responsible system |
| `archive/` | Closed records from any area |

For example, a retry defect in Common discovered through Inventory belongs in
`common/`. Identify affected consumers in the record. A coordination problem
between Inventory Core and Reservations belongs in `inventory/`.

## Identifiers and file naming

Use `TD-XXX-short-descriptive-title.md`, with the same repository-wide identifier
in the filename, front matter and heading. Search active and archived files before
assigning the next unused number. Keep the ID through every rename, move,
reclassification and resolution. Never reuse an ID for an unrelated finding.

**TD-001 through TD-013 are reserved** for historical candidates awaiting individual
review. Reservation does not mean acceptance. Numbering for unrelated findings
starts at **TD-014**.

## Registration requirements

Search for an existing record before creating one. Refer to related records by ID
and keep the evidence for each finding in its primary file.

Include the metadata, a descriptive title and three sections:

- **Description** — What happens, under which conditions, and what remains uncertain?
- **Evidence** — Where can another reader check the observation or reproduce it?
- **Impact** — Which consumers or guarantees are affected, and how?

Use additional sections from the template when relevant. Keep open questions and
their answers with the finding. Link to an ADR for a durable architectural decision.
Possible approaches remain suggestions until approved. A complete fix plan is optional.

## Evidence and verification

Separate observed facts, assumptions, possible consequences and open questions.
Reference relevant projects, methods, configuration, tests or reproduction steps.
For a defect, identify the established expectation as well as the observed deviation.

Recheck the current implementation before using a finding to make a material
requirements, design or implementation decision. Explain any limits on verification,
including relevant uncommitted changes. Update verification metadata only after
actually checking the evidence. Editing the record alone does not count.

## Metadata

Use YAML front matter at the beginning of each file.

| Field | Content |
|---|---|
| `id` | Permanent identifier, such as `TD-XXX` with the assigned number |
| `status` | Current disposition of the remaining finding |
| `category` | Classification supported by the evidence |
| `systems` | Affected systems, for example `[inventory]` |
| `modules` | Affected modules, for example `[core, reservations]` |
| `areas` | Technical search terms, for example `[persistence, transactions]` |
| `last_verified` | Date of the last actual check in `YYYY-MM-DD` format, or `null` if unknown |
| `verified_against` | Commit identifying the inspected state, or `null` if no commit represents it accurately |

Use empty lists where no relevant system, module or area has been identified.

## Categories

| Category | Use when |
|---|---|
| `technical-debt` | An existing technical compromise or limitation has a maintenance or operational cost. |
| `defect` | Verified behavior differs from established expected behavior. |
| `architectural-risk` | A design or dependency creates a plausible risk requiring assessment or mitigation. |
| `verification-gap` | Evidence for an existing behavior or guarantee is missing or insufficient. |
| `open-question` | An unresolved question about existing behavior has concrete technical consequences. |

## Status and lifecycle

| Status | Meaning | Location |
|---|---|---|
| `open` | Awaiting assessment or resolution | Active |
| `deferred` | Deliberately postponed | Active |
| `in-progress` | Being addressed within authorized work | Active |
| `accepted-risk` | Owner explicitly accepted the residual risk under recorded conditions | Active |
| `resolved` | Resolution sufficiently verified | Archive |
| `rejected` | Finding reviewed and rejected with a reason | Archive |
| `superseded` | Another record replaces this one | Archive |

For partial fixes, describe progress, update the remaining impact and choose the
status that describes the outstanding issue. Keep the record active while work
or an accepted risk remains.

## Risk acceptance

Only the owner can explicitly accept a material residual risk. Record the decision,
rationale, conditions and triggers for reassessment. Keep the record visible in
active searches even if no work is planned. Reconsider acceptance when consumers,
requirements, assumptions or operating conditions change materially. Agents cannot
extend acceptance to new circumstances on their own.

## Discovery and authorization

Within authorized work, agents may investigate findings and gather evidence.

- Without permission to write records, group proposed additions and revisions for
  review. Report material threats to the validity, safety or feasibility of ongoing
  work promptly.
- With prior permission, create or update records within that permission and
  report the affected IDs and changes during review.
- Distinguish investigation, creation, revision, inclusion in scope, implementation
  and risk acceptance. The owner may authorize several activities together.
  Registration alone grants no permission to implement a fix.

## OpenSpec integration

During exploration and proposal preparation, search relevant active records,
including deferred items and accepted risks. Check the responsible system, its
prerequisites, relevant Common libraries and cross-cutting concerns. Search both
metadata and text. Scale the investigation to the proposed change.

Recheck relevant evidence. When existing debt is relevant, include a **Known debt**
section in the proposal. Omit the section when no relevant findings are identified.
For each item, give its ID, relevance and proposed handling. Distinguish proposed
handling from an approved decision.

| Action | Meaning |
|---|---|
| Include | Explicitly include remediation in the approved scope. |
| Keep open | Retain the finding without expanding this change. |
| Handle separately | Address it independently. |
| Revise | Update the record in light of new evidence. |
| Accept risk | Obtain explicit owner acceptance under documented conditions. |
| Reject | Record the reason for rejecting the finding. |

The owner controls scope and priority. Relevant debt can remain open while a
change proceeds. Explain material trade-offs, new limitations and increased risks
and obtain explicit approval before adopting them. Consider alternatives that
avoid creating or worsening debt.

## Implementation and verification

For approved remediation, cover the design implications, implementation, appropriate
automated tests, regression protection, residual limitations and record maintenance.
Use dedicated tasks where useful. Verify the claimed outcome against the evidence.
OpenSpec artifact validation alone cannot demonstrate that the issue is resolved.

During code review, avoid repeating unrelated, unchanged findings as new issues.
Highlight findings that become relevant, worsen, invalidate the design or exceed
accepted conditions. Report new out-of-scope findings separately under the
[registration permissions](#discovery-and-authorization).

## Resolution and archive

Record the outcome and update the status before moving a closed file to
`docs/technical-debt/archive/`. Preserve the ID, evidence and decision history.

- For `resolved`, describe the fix, verification results and remaining limitations.
- For `rejected`, explain why the finding was dismissed.
- For `superseded`, reference the replacement record.

Repair affected relative links and active references after moving a file.
Preserve previous outcomes if a closed finding needs renewed investigation.
The OpenSpec change archive has a separate purpose and location.

## Record template

Copy the block into the responsible directory, replace the placeholders and remove
unused optional sections. Complete the applicable outcome sections as the record evolves.

```markdown
---
id: TD-XXX
status: open
category: technical-debt
systems: []
modules: []
areas: []
last_verified: null
verified_against: null
---

# TD-XXX — Short descriptive title

## Description

## Evidence

## Impact

## Potential approaches

## Dependencies and constraints

## Open questions

## Related artifacts

## Progress

## Risk acceptance

## Resolution
```

## Related documentation

- [Architecture overview](../architecture/overview.md)
- [Common responsibilities](../adr/0001-common-responsibilities.md)
- [Module and dependency boundaries](../adr/0002-module-and-dependency-boundaries.md)
