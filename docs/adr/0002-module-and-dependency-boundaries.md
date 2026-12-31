# ADR-0002 — Module and dependency boundaries

## Status

Accepted

## Date

2026-12-30 (recorded)

## Context

A consumer may need only stock management, while another may also need reservations.
An extension can depend on several capabilities and may need to influence an operation
in a prerequisite module. Making that prerequisite depend on each extension would make
optional functionality mandatory and could introduce cycles.

Reuse also raises an ownership question. For example, several modules may use a
reservation while the Reservations module remains responsible for its lifecycle.

## Decision

Keep core capabilities independently usable. Compose optional modules through explicit
prerequisites and preserve the ownership of each business concept. Review changes to
these boundaries, including dependencies introduced indirectly.

### Repository-level dependency boundaries

- Common must remain independent of domain systems, consumer applications and shared domain-specific components.
- Domain systems may selectively consume appropriate Common capabilities.
- Circular project dependencies are prohibited.
- Direct, transitive and runtime dependencies must be considered when evaluating architectural impact.
- New cross-system dependencies and material changes to established architectural boundaries require explicit architectural review and approval.
- Existing implementation patterns do not automatically establish mandatory architectural constraints.

### Domain system independence

- Domain systems should remain independently understandable and usable where practical.
- Each domain system retains ownership of its business concepts, rules and invariants.
- Integration between domain systems must be based on concrete business and technical requirements.
- Direct project references, contracts, adapters, application-level orchestration and integration events may be considered where appropriate.
- No universal integration mechanism, deployment model or bounded context structure is prescribed.
- Similar concepts across different domain systems do not automatically justify shared domain models.

### Core functionality

- Inventory.Core provides the independently usable minimum inventory management capability.
- Core must remain usable without requiring optional Inventory modules.
- Core retains ownership of fundamental inventory concepts, including `InventoryItem` and `Quantity`.
- Core must not acquire responsibilities solely because multiple extensions consume the same functionality.
- Core functionality should provide a stable foundation for optional extensions and consuming applications.
- Extensions may expose specialized consumer-facing operations without requiring consumers to directly access underlying Core operations.
- Independent usability does not imply mandatory independent deployment, execution or package distribution.

### Optional modules and composability

- Optional modules may introduce additional functionality, business rules and domain concepts.
- Optional modules may depend on Core and other explicitly identified prerequisite modules.
- An optional module may depend on multiple other modules when justified by its functional responsibilities.
- Underlying modules must not acquire mandatory reverse dependencies on their extensions.
- Modules retain ownership of their business concepts, behavior and invariants regardless of the number of consuming modules.
- Reuse does not automatically justify relocating domain concepts to Core or Shared.
- Module composition must preserve the business invariants and consistency guarantees of the selected configuration.
- Avoid unnecessary proliferation of modules for every possible combination of capabilities.

### Extension interaction

- Extensions may influence or extend underlying functionality through explicitly designed integration mechanisms.
- Select interaction mechanisms according to the required business behavior, timing, consistency and failure guarantees.
- Distinguish operations that require preconditions, authorization or atomic coordination from notifications that may occur after successful completion.
- Extension mechanisms must preserve the independent usability of their prerequisites.
- Avoid introducing speculative extension points without sufficiently established requirements.
- No universal requirement is established for policies, decorators, event-driven communication or application-level orchestration.

### Shared responsibilities

- Shared components may be introduced to encapsulate explicitly agreed concepts, definitions, validation rules or contracts with genuinely shared semantics.
- Shared components must have a clearly defined responsibility and ownership.
- Shared components should be introduced at the narrowest appropriate scope.
- Consuming domains retain ownership of their contextual business policies, requirements and decisions.
- Common must remain independent of Shared components.
- Shared components must not introduce unintended dependencies on their consumers.
- Dependencies on Shared components must respect the architectural boundaries of the consuming projects, including relevant transitive dependencies.
- Similarity and repeated usage alone do not establish a shared responsibility.
- Introducing a Shared component requires an explicit architectural assessment.
- No Shared project, Shared Kernel or mandatory Shared layer is introduced as part of Milestone 1.

### Domain layer independence

- Domain projects must remain independent of Application, Infrastructure, presentation and host-specific concerns.
- Domain projects should rely on appropriate .NET platform capabilities and explicitly justified domain dependencies.
- Domain projects must remain independent of Common and external technical libraries by default.
- Exceptions require explicit architectural justification and approval.
- Dependencies on Domain projects belonging to prerequisite modules are permitted when consistent with established module responsibilities.
- Domain-specific value objects and primitives remain the responsibility of their owning domain or module.
- Technical abstractions must not be introduced into Domain merely to standardize implementation across projects.
- Domain behavior must remain independently testable without requiring concrete persistence implementations, messaging transports or application hosts.

### Application and Infrastructure boundaries

- Application projects may depend on relevant Domain models, approved module interfaces, contracts and appropriate technical capabilities.
- Application projects must not directly depend on concrete Infrastructure projects.
- Application services coordinate use cases and interactions with the required domain and technical abstractions.
- Infrastructure projects may implement Application abstractions and depend on relevant Domain models and technical libraries.
- Infrastructure-specific implementation details should remain isolated from Domain and Application responsibilities.
- Cross-module Infrastructure dependencies require explicit evaluation of their impact on ownership, optionality, persistence and consistency.
- Introduce dedicated Contracts projects only when justified by a concrete integration or consumer boundary.

### Domain Events and technical event processing

- Domain Events representing intrinsic business transitions may originate within the owning Domain model.
- The meaning of a Domain Event belongs to the domain responsible for the underlying business occurrence.
- Domain Events should be representable independently of concrete messaging and transport infrastructure.
- Application and Infrastructure are responsible for the appropriate orchestration, dispatching, publication and technical processing of events.
- Application-level events may originate from application workflows where appropriate.
- Domain Events and Integration Events must be distinguished according to their responsibilities and intended consumers.
- The concrete event representation, collection and dispatching mechanisms remain subject to future design decisions.

### Existing implementations and architectural enforcement

- Preserve existing architectural boundaries unless an approved change explicitly modifies them.
- Evaluate existing deviations individually without automatically accepting or correcting them.
- Do not silently expand existing architectural deviations.
- Report material architectural conflicts and their implications.
- Architectural verification should target explicitly approved constraints.
- Architecture tests must not enforce incidental implementation patterns as permanent architectural requirements.
- Changes to existing project structures remain subject to the approved change management and authorization requirements.

## Considered alternatives

| Alternative | Reason for the decision |
|---|---|
| Provide Core only as an internal base for extensions | Consumers with basic stock requirements should be able to use Core alone. |
| Allow optional modules to depend exclusively on Core | Some capabilities genuinely require more than one prerequisite. |
| Move frequently used models into Core or a shared Domain project | The number of consumers does not determine who owns business behavior. |
| Give every Domain project access to Common primitives and event interfaces by default | This would impose technical dependencies on business models even when local types or .NET capabilities suffice. |
| Choose a single extension mechanism in advance | A precondition and a notification after commit require different timing and failure handling. |

## Rationale

Dependency direction protects the ability to select modules independently. Ownership
keeps changes to rules close to the domain that can explain them. These constraints
leave integration mechanisms open until the required guarantees are known.

For example, domains might agree on a postal code format while setting different
policies for accepting an address. Only the agreed definition would be a candidate
for sharing. The decision to accept an address stays with the consuming domain.

## Consequences

- An extension can offer its own operations without exposing every Core operation to
  the consumer. Its prerequisites still have to work without that extension.
- A proposed extension that must prevent an invalid operation needs a design that can
  enforce that condition in time. A notification after completion cannot prevent it.
- Cross-module persistence needs explicit review of consistency and failure behavior.
  A project reference alone cannot establish those guarantees.
- Existing references remain subject to individual assessment. This record authorizes
  no restructuring, new Shared component or change to runtime composition.
- Packaging, deployment, event dispatch and transaction coordination remain open.

## Related artifacts

- [ADR-0001 — Common responsibilities](0001-common-responsibilities.md)
- [Architecture overview](../architecture/overview.md)

Source decision — M1-07.
