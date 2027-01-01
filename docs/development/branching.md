# Branching strategy

DG-001 uses a simplified Git Flow to keep parallel work isolated and give
consumers a stable baseline. The arrows show the usual direction of integration.

```mermaid
flowchart LR
    Child["Dependent work or spike"] -->|If adopted| Work["Temporary branch"]
    Work -->|Pull request| Dev["development"]
    Dev -->|Stabilization pull request| Main["main"]
```

## Permanent branches

- `development` contains completed, reviewed changes. Keep it buildable and
  ready for integration testing. Keep unfinished work on temporary branches.
- `main` contains the latest approved, verified and stabilized baseline.
  Promote from `development` at an approved milestone, stabilization or release
  boundary. Promotion alone neither publishes packages nor assigns a major version.

Integrate into either branch exclusively through explicitly authorized pull
requests. Never commit or push directly to either branch, including for
documentation. Retain both branches after integration. Deleting or replacing
either requires a separately approved change to this strategy.

## Choosing a temporary branch

Use a concise English name with a lowercase kebab-case description. Choose
the prefix by the primary purpose of the work, including technical debt work.

| Prefix | Purpose | Example |
|---|---|---|
| `feature/` | New functionality or technical capability | `feature/inventory-locations` |
| `fix/` | Defect correction | `fix/reservation-capacity-calculation` |
| `docs/` | Documentation or project knowledge | `docs/historical-technical-debt-review` |
| `chore/` | Maintenance, configuration or tooling | `chore/update-microsoft-dependencies` |
| `refactor/` | Structural change preserving behavior | `refactor/transaction-execution` |
| `test/` | Dedicated testing work | `test/reservation-consistency` |
| `spike/` | Exploratory investigation | `spike/multi-context-transactions` |

Align the description with the OpenSpec change identifier where practical.
Issue numbers, ticket identifiers and milestone prefixes are optional.

### Base and integration target

| Work | Start from | Default target |
|---|---|---|
| Independent work, even if discovered on another branch | Current `development` | `development` |
| Work requiring unintegrated changes from a temporary branch | That parent branch | The parent branch |
| Isolated experiment | `development` or the branch under investigation | Original base, only if adopted |

Check for an existing suitable branch first. The active branch alone is
insufficient reason to create a dependent branch. Keep branch hierarchies
shallow. Before changing targets, review the entire diff against the new
target, including inherited changes. A temporary branch targeting `main`
directly falls outside the normal workflow.

Keep unrelated activities separate so each can pause and resume independently.
Git worktrees are optional. Reassess upstream changes on long-running branches,
especially changes to Common that may affect multiple consumers.

### Experiments

Use a spike to explore alternatives within the authorized scope. An experiment
creates no obligation to adopt its approach. Reuse successful work after
explicit approval, review against architectural decisions and normal
verification. Rewriting the experiment from scratch is optional.

## Working safely

Before creating or switching branches, check the active branch and inspect
staged, unstaged and untracked files. Uncommitted changes can follow a switch.
If isolation is uncertain, stop, report the risk and request instructions.
Preserve local work. Never automatically commit, stash, move, overwrite,
discard or revert it to make a switch possible.

Refresh remote information with `git fetch --no-prune origin`. Before starting
work from `development`, check it against `origin/development`. Apply the same
check to `main` when relevant. With a clean working tree and a verified remote,
update a behind-only local branch using an explicit fast-forward, for example
`git merge --ff-only origin/development` while on `development`. Stop and report
unexpected local commits, divergence or an uncertain upstream.

## Review and integration

1. Keep commits cohesive and use clear English messages. Verify the branch
   and staged diff before committing. Exclude unrelated work. Check the remote
   and destination before pushing a temporary branch.
2. Review the full diff against the intended target. Keep the pull request
   focused on one objective. Describe impact, verification results and
   limitations. Reference relevant OpenSpec changes, technical debt and ADRs.
   Pull requests between temporary branches are optional when the scope and
   integration path are clear. Merging still requires explicit authorization.
3. Prefer merge commits to preserve ancestry and individual commits. Squash
   and rebase merges require an explicitly justified and approved exception.
4. After promoting `development` to `main`, compare both history and content.
   A merge commit on `main` can leave identical trees with different tips.
   Leave those tips alone. Bring actual changes unique to `main` back into
   `development` through an approved pull request.
5. After integration or explicit abandonment, verify the branch identity,
   integration result, remaining work and dependent branches before cleanup.
   Confirm that deletion is safe. Obtain explicit authorization for each
   local and remote deletion, which may be granted together.

## OpenSpec and agent authorization

Use the [development workflow](../../README.md#development-workflow) to decide
whether the impact requires an OpenSpec change. Branches and changes need no
one-to-one mapping. Merging does not synchronize specifications or archive a
change. OpenSpec approvals and operations grant no Git permissions.

Follow the [agent permissions](../../AGENTS.md#version-control-and-branching)
for local preparation and explicit approval boundaries. The owner may authorize
several operations in advance. Respect the scope and any review checkpoints.
Permission to open a pull request alone never includes permission to merge it.
