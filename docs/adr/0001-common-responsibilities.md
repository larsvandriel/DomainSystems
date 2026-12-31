# ADR-0001 — Common responsibilities

## Status

Accepted

## Date

2026-12-30 (recorded)

## Context

Domain systems, applications, games and tools can share technical capabilities such as
request dispatch, retries and transaction execution. Sharing a business model has a
different cost. A change to one domain's rules can force unrelated consumers to change.

A library also creates a maintenance commitment. Owning a contract can protect consumers
from changes in an external API, license or release policy. Owning its implementation
adds responsibility for defects, compatibility, security and verification.

## Decision

Common provides independently maintained, domain-independent technical building blocks.
Consumers select the capabilities they need. Each domain owns its business knowledge.

### Purpose and responsibilities

- Common provides reusable technical capabilities for domain systems and other consumers.
- Common may contain abstractions, concrete implementations and technology-specific integrations.
- Common must remain independent of domain-specific business knowledge.
- Domain-specific business models, business rules and invariants remain the responsibility of their respective domains.
- Similar concepts across different domains do not automatically justify shared implementations.
- Common components should support selective consumption without imposing unnecessary dependencies on their consumers.
- Common should avoid becoming an application framework that unnecessarily dictates the architecture of consuming systems.

### Reusability and abstraction

- Prefer abstractions derived from concrete technical needs.
- Use the rule of three as a design heuristic. There is no minimum number of consumers.
- Repeated implementations justify evaluating extraction without automatically requiring it.
- Earlier extraction is acceptable when the technical responsibility and expected benefits are sufficiently clear.
- Avoid premature generalization of domain-specific functionality.
- Evaluate existing solutions before introducing new abstractions.
- Introduce separate projects when they establish meaningful technical boundaries, isolate dependencies or support independent consumption.

### Technical ownership

- Maintain control over important technical contracts and their evolution where this provides meaningful architectural value.
- Internally maintained implementations are encouraged when justified by technical requirements, stability, ownership, maintainability or long-term project objectives.
- External implementations may be used behind project-owned abstractions when this provides meaningful isolation or replaceability.
- Avoid unnecessary wrappers that merely reproduce external APIs without providing additional architectural value.
- Consider the long-term maintenance obligations of internally developed implementations.
- Evaluate implementation ownership and contract ownership independently.

### External dependency management

- Prefer suitable existing .NET functionality and established Common capabilities.
- Prefer Microsoft-provided packages when they adequately satisfy the requirements.
- Third-party dependencies are permitted when justified by their technical and practical benefits.
- Evaluate significant dependencies for necessity, licensing, maintenance, compatibility, security, transitive dependencies, coupling and replaceability.
- Domain systems may directly consume appropriate external dependencies.
- External dependencies are not required to be routed through Common.
- The introduction of external dependencies must follow the approved change management and dependency governance requirements.

### Provider independence and extensibility

- Isolate provider-specific functionality where appropriate.
- Prefer provider-neutral abstractions when multiple implementations can share meaningful technical semantics.
- Provide generic implementations when technically feasible and functionally meaningful.
- Provider-specific implementations may extend or implement provider-neutral capabilities.
- Exclusively provider-specific functionality is permitted when no meaningful generic equivalent exists.
- Avoid artificial generic implementations that cannot provide the required technical guarantees.
- Avoid introducing additional providers solely to demonstrate theoretical extensibility.
- Prevent unnecessary provider-specific dependencies from leaking into provider-neutral consumers.

### Stability and reliability

- Treat stability, reliability and maintainability as primary quality attributes of Common.
- Preserve established behavioral guarantees unless changes are intentional and approved.
- Keep public APIs focused, understandable and appropriately scoped.
- Evaluate breaking changes explicitly, including their impact on existing consumers.
- Define predictable failure handling, cancellation behavior and resource lifetime expectations where applicable.
- Apply verification proportional to the technical risks and potential impact on consumers.
- Prioritize automated regression protection for shared technical guarantees in proportion to the risk and impact on consumers.
- Permit deliberate API improvements during development without prematurely imposing a formal backward compatibility or versioning policy.

### Independent and exploratory development

- Common may be developed independently of existing consumers.
- A sufficiently concrete anticipated use may justify developing a technical capability before it has an active consumer.
- Deliberate foundational development must have a recognizable technical purpose and proportionate maintenance costs.
- Implementations intended primarily for learning, experimentation or technical evaluation should generally remain outside the maintained DomainSystems codebase.
- Successful experiments may be integrated through the regular approved development workflow after evaluating their technical value, responsibility and maintainability.
- Inclusion in Common implies an ongoing commitment to stability, reliability, verification and maintenance.

## Considered alternatives

| Alternative | Reason for the decision |
|---|---|
| Put similar business concepts in Common | Similar names can hide different invariants. Shared semantics require an explicit ownership decision. |
| Require three existing consumers before extraction | A concrete anticipated need can justify foundational work, including a synchronous messaging capability before its first consumer. |
| Implement every dependency internally | Maintenance costs can outweigh control over the implementation. A stable contract may provide sufficient isolation. |
| Require a generic counterpart for every provider feature | Some provider guarantees have no portable equivalent. A generic API could promise behavior it cannot deliver. |
| Keep learning experiments in the maintained libraries by default | Consumers could come to depend on code with no established maintenance commitment. |

## Rationale

Separating technical reuse from domain ownership lets a consumer adopt one capability
without inheriting another system's business policies. Choosing contract ownership and
implementation ownership separately also gives consumers stability where it matters
while keeping the cost of replacing or maintaining dependencies visible.

## Consequences

- A change to a shared contract can affect several consumers. Review the impact on
  behavior, failure handling and compatibility, even when the API signature stays the same.
- SQL Server integrations can evolve alongside provider-neutral capabilities. Adding a
  second database provider requires an actual use case.
- A domain may keep a local concept even when another domain has a similar implementation.
- Common can evolve ahead of consumers. Its maintainers take on verification and support
  obligations as soon as a capability becomes part of the maintained library.
- This decision leaves packaging, release cadence and formal versioning policy open.

## Related artifacts

- [ADR-0002 — Module and dependency boundaries](0002-module-and-dependency-boundaries.md)
- [Architecture overview](../architecture/overview.md)

Source decision — M1-06.
