# DomainSystems development instructions

## Scope

These instructions apply throughout the repository. Start with the requested
outcome, authorized scope and review checkpoints. Check the working tree before
editing. Preserve unrelated work, including untracked files.

## Project context and references

DomainSystems contains reusable .NET libraries. Common supplies technical
capabilities. Domain systems such as Inventory own business behavior.

- Use the [README](README.md) for solution selection, prerequisites and build commands.
- Consult the [architecture overview](docs/architecture/overview.md) and relevant
  accepted ADRs when assessing ownership, dependencies or technical guarantees.
- Use [global.json](global.json), [Directory.Build.props](Directory.Build.props),
  [Directory.Packages.props](Directory.Packages.props), [.editorconfig](.editorconfig)
  and project files for SDK, build, dependency and formatting settings.
- For OpenSpec work, consult the [project configuration](openspec/config.yaml),
  relevant [specifications](openspec/specs) and applicable [change artifacts](openspec/changes).

## Language and terminology

Write code, comments, documentation, specifications, plans, tests and commit
messages in English. Preserve established domain terminology, identifiers,
database names and API contracts unless an approved change explicitly alters them.

## Architectural responsibilities

### Common

Follow [ADR-0001](docs/adr/0001-common-responsibilities.md). Keep Common independent
of domain knowledge, Shared components and consumers. Support selective use.
Prefer existing .NET and Common capabilities and suitable Microsoft packages.
Evaluate external dependencies, ownership costs and the impact on consumers.
Isolate provider-specific details where meaningful. Treat the rule of three as
guidance. A concrete anticipated need can justify earlier development.

### Domain systems and modules

Follow [ADR-0002](docs/adr/0002-module-and-dependency-boundaries.md). Keep Inventory
Core usable on its own. Extensions may depend on explicitly justified prerequisites.
Never require a prerequisite to depend on its extensions. Preserve invariants and
consistency guarantees of the selected combination.

Keep business concepts with their owning module even when several modules use them.
Assess semantics, ownership, scope and dependency impact before introducing a
Shared component. Distinguish operations requiring coordination before completion
from notifications that can follow it.

### Dependency boundaries

- Consider direct, transitive and runtime dependencies. Project cycles are prohibited.
  Obtain explicit architectural approval for new cross-system dependencies and
  material boundary changes.
- Keep Domain independent of Application, Infrastructure, presentation and hosts.
  Domain may depend on justified prerequisite domains. Dependencies on Common
  or external technical libraries require explicit justification and approval.
- Keep Application independent of concrete Infrastructure projects. Evaluate
  cross-module Infrastructure references for ownership, optionality and consistency.
- Keep the meaning of Domain Events with the owning domain. Separate technical
  dispatch and publication from domain behavior. Distinguish Integration Events
  by their purpose and intended consumers.

## Authority and existing implementation patterns

Use specifications for established requirements, accepted ADRs for architectural
decisions and code and verification evidence for current behavior. Distinguish
facts, observations, assumptions and recommendations. Repeated patterns, history
and [future ideas](docs/ideas.md) alone do not establish requirements.

Report material conflicts and their implications. Investigate and clarify them
before relying on a disputed interpretation. Evaluate existing deviations
individually. Do not silently extend or correct them.

## Change management

Classify work by impact, regardless of its label or size.

| Activity | Workflow |
|---|---|
| Read-only investigation or design discussion | Explore without creating an OpenSpec change. |
| Limited, well-defined, independently verifiable maintenance preserving requirements, behavior, contracts and guarantees | Direct maintenance within authorized scope. |
| Limited bugfix restoring clear, established behavior | Direct maintenance when no significant technical decision is needed. |
| New or changed requirements, business rules or invariants | OpenSpec change. |
| Significant architectural changes, material contract changes or changes to technical guarantees | OpenSpec change, including when described as a bugfix. |

Clarify uncertain behavior or material impact before implementation. Missing
specifications alone do not require retrospective specification work. Apply the
same authorization and verification principles to direct maintenance.

## Authorization and collaboration

1. **Explore.** Investigate within the assignment. Exploration alone grants no
   permission to create a change or edit files.
2. **Prepare.** Once authorized, use the standard `spec-driven` schema. Prepare
   the requested artifacts together by default. Respect artifact dependencies
   when only selected artifacts are requested. For step-by-step review, stop
   after each artifact until the owner authorizes the next.
3. **Implement.** Require explicit implementation authorization. Approval of a
   proposal, specification or design alone is insufficient. Support manual,
   agent-led and collaborative work. Leave owner-assigned work to the owner.
4. **Complete.** Obtain explicit authorization before synchronizing main
   specifications and before archiving. Apply the Git permissions below
   independently of OpenSpec approvals.

Honor advance authorization for multiple phases without repeated confirmation.
Decide routine details within scope. Obtain renewed approval before expanding
scope, making structural or architectural changes outside that authorization,
adopting material trade-offs or deviating significantly from approved artifacts.
Revise affected plans within authorization when the original objective still applies.

## Version control and branching

Follow the [branching strategy](docs/development/branching.md). Check the active
branch, staged, unstaged and untracked changes before switching or creating a
branch. Stop and report uncertainty about isolation, local work or divergence.

- You may inspect Git state and history and fetch without pruning. When needed,
  fast-forward a clean local `development` or `main` only from its verified
  counterpart on `origin` using `--ff-only`. Check for local commits first.
- Within authorized work requiring edits, use a suitable temporary branch.
  You may create or switch to one within scope. Report its name, base, intended
  target and the reason for any departure from the default `development` base.
- Require explicit authorization for staging, committing, pushing, opening pull
  requests, merging and deleting branches locally or remotely. Commit approval
  covers staging the approved changes. Check the branch and staged diff before
  committing and the destination before pushing. Use pull requests for all
  integration into `development` and `main`.
- Other state changes require explicit authorization, including stashing,
  discarding or moving work, cherry-picking, rebasing, resetting, rewriting
  history, force-pushing, pruning and managing permanent branches.

Honor narrower task restrictions and review checkpoints. Authorization for one
operation covers subsequent operations only when explicitly included.

## Technical debt

Follow the [technical debt register](docs/technical-debt/README.md).

- During exploration and proposal preparation, search relevant active records,
  including deferred items and accepted risks. Check affected prerequisites and
  consumers. Recheck evidence against current code before relying on it.
- When relevant debt exists, include **Known debt** in the proposal with IDs,
  impact and proposed handling. The owner controls priority and inclusion.
  Discovery, registration and proposal inclusion do not authorize remediation.
- Without permission to write records, collect findings for review. With permission,
  create or revise records within scope and report affected IDs. Promptly flag
  material risks to ongoing work.
- Avoid worsening existing debt. Explain new limitations and increased risks
  and obtain explicit approval. Only the owner can accept material residual risk.
  Reassess accepted risks when their conditions change.
- In reviews, flag new, worsened or newly relevant findings. Avoid repeating
  unrelated, unchanged issues. For approved remediation, verify the outcome,
  update affected records and archive closed items within the authorized work.

## Implementation expectations

Keep changes focused, incremental and reviewable. Follow applicable conventions
and central dependency management. Avoid speculative features, unnecessary
abstractions and unrelated refactoring. Check affected consumers when changing
shared behavior or public contracts.

## Verification

Plan checks during preparation. Select evidence proportional to the affected
behavior, consumers, risks and guarantees.

- Review the actual changes, including new files, for correctness and scope.
  For code changes, run relevant builds, static analysis and applicable tests.
- Cover meaningful behavior and business invariants with appropriate automated
  tests. Expect regression tests for meaningful bugfixes. Trivial corrections
  without behavioral impact need no artificial tests.
- Report missing test infrastructure. Introduce it incrementally through approved
  work. Its absence is no permanent exemption from automated testing.
- For OpenSpec changes, validate applicable artifacts before implementation
  and again before archive. Check implementation compliance before archiving,
  preferably with OpenSpec Verify or an equivalent deliberate manual review.
  Structural validation alone cannot demonstrate correct runtime behavior.

## Documentation maintenance

Update affected documentation within the approved change. Keep build instructions
in the README, current structure in the architecture overview and durable decisions
in ADRs. Preserve accepted rationale when superseding a decision. Keep established
behavior in specifications and proposed changes in change artifacts. Link to the
primary source and check affected references.

## Completion and reporting

Report changes, checks performed, results, skipped checks and remaining limitations.
Distinguish introduced failures from demonstrated pre-existing failures. Do not
claim a successful check without evidence.

Resolve introduced failures and unmet requirements or obtain approval for a scope
revision. Obtain informed owner acceptance of outstanding verification limitations
before completion. Accepted limitations remain limitations.
