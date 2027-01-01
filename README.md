# DomainSystems

DomainSystems is a monorepo of modular .NET libraries for applications, games and
tools. It provides reusable technical building blocks in **Common** and business
capabilities in domain systems such as **Inventory**.

[Build the libraries](#getting-started) · [Explore the architecture](docs/architecture/overview.md) · [Plan a change](#development-workflow)

## Project vision

Consumers should be able to select the capabilities they need. A game that tracks
stock totals can use Inventory Core alone. A game that holds stock for later use
can add Reservations. An application that only needs retry handling can use Common
without taking a dependency on Inventory.

The goal is to keep technical capabilities stable across consumers while allowing
each domain to evolve its own business rules.

## Repository structure

Choose a solution according to the work you want to do.

| Solution | Scope |
|---|---|
| [DomainSystems.slnx](DomainSystems.slnx) | All projects in the repository |
| [Common.slnx](src/Common/Common.slnx) | Common libraries |
| [Inventory.slnx](src/Systems/Inventory/Inventory.slnx) | Inventory modules and selected Common projects |

### Common

[Common](src/Common) groups technical libraries by capability. Examples include
request handling, results, caching, pagination, transactions and resilience.
Provider-specific integrations, such as SQL Server support, live alongside
provider-neutral capabilities. Business models and invariants belong to their
respective domains.

### Domain systems

[Inventory](src/Systems/Inventory) is the first domain system in the repository.

- [Core](src/Systems/Inventory/Core) owns items, quantities, stock adjustments,
  physical counts and stock history.
- [Reservations](src/Systems/Inventory/Reservations) builds on Core to manage
  reservations, reserved capacity and stock availability.

## Architecture

Inventory organizes each module into Domain, Application and Infrastructure
projects. Domain owns business behavior, Application coordinates use cases and
Infrastructure implements technical concerns such as persistence.

Start with the [architecture overview](docs/architecture/overview.md) for dependency
diagrams and a walkthrough of how committing a reservation affects stock. The
overview distinguishes the current implementation from approved architectural
decisions and identifies guarantees that still need investigation.

## Prerequisites

- A stable .NET SDK compatible with [global.json](global.json). It requests
  `11.0.100` with `latestFeature` roll-forward and excludes prerelease SDKs.
  The libraries target `net10.0`.
- Access to the NuGet packages required during restore. The repository manages
  package versions centrally in [Directory.Packages.props](Directory.Packages.props).

OpenSpec is used for change planning and review. Building the libraries only
requires the .NET tooling and project dependencies.

## Getting started

Run the following commands from the repository root. Start by checking which SDK
the .NET CLI selects for this repository.

```sh
dotnet --version
```

If SDK selection fails, compare `dotnet --list-sdks` with the policy in
[global.json](global.json).

### Restore dependencies

```sh
dotnet restore DomainSystems.slnx
```

### Build

```sh
dotnet build DomainSystems.slnx --no-restore
```

For a narrower build, substitute the same solution path in both commands, for
example `src/Systems/Inventory/Inventory.slnx`. Shared compiler settings in
[Directory.Build.props](Directory.Build.props) enable nullable reference types
and treat warnings as errors.

### Testing

The repository currently has no automated test projects. A successful build
checks compilation but provides no evidence that business rules or transaction
guarantees hold. For each change, verify the affected behavior where possible
and report any checks that could not be performed.

## Development workflow

Choose the workflow based on the impact of the change. Read-only exploration and
limited maintenance that preserves established behavior can proceed without an
OpenSpec change. A small bugfix may qualify if the expected behavior is clear.
Clarify uncertain requirements before implementing a change.

### Branching

Start independent work on a temporary branch from `development`. Integrate
reviewed changes through pull requests into `development`, then promote a
verified, stable baseline to `main` through a separate pull request. This
workflow also applies to documentation and direct maintenance.

See the [branching strategy](docs/development/branching.md) for branch names,
dependent work, experiments and integration rules.

### OpenSpec

Use the `spec-driven` schema for new or changed requirements, significant
architectural changes, material contract changes and changes to technical
guarantees. See the [project configuration](openspec/config.yaml).

1. Review the affected code, architectural decisions and relevant
   [technical debt](docs/technical-debt/README.md). Recheck findings before
   relying on them. Include relevant items in the proposal under **Known debt**.
2. Prepare the proposal, specification changes, design and tasks as applicable.
   Agree on scope and verification. Including a finding in the proposal does
   not authorize remediation.
3. Validate the change and obtain explicit authorization before implementation.
4. Verify the result against the approved change, update affected documentation
   and validate the final artifacts. Obtain explicit authorization before
   synchronizing specifications or archiving the change.

## Documentation

| Question | Start here |
|---|---|
| How should agents work in this repository? | [Development instructions](AGENTS.md) |
| How do the projects fit together? | [Architecture overview](docs/architecture/overview.md) |
| What belongs in Common? | [ADR-0001 — Common responsibilities](docs/adr/0001-common-responsibilities.md) |
| Which dependencies are allowed? | [ADR-0002 — Module and dependency boundaries](docs/adr/0002-module-and-dependency-boundaries.md) |
| How do I investigate or record a technical concern? | [Technical debt](docs/technical-debt/README.md) |
| Which possibilities remain open for exploration? | [Future ideas](docs/ideas.md) |

## Current development status

The repository contains libraries. A consuming application supplies the host and
runtime composition. The [OpenSpec specifications](openspec/specs) do not yet
cover existing Inventory behavior. When planning a change, distinguish observed
behavior from agreed requirements and check the [change history](openspec/changes)
for relevant decisions as the project evolves.
