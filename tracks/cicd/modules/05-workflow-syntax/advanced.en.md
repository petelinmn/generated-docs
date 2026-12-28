---
title: "Workflow syntax: advanced"
lang: en
track: cicd
kind: module
doc: advanced
slug: 05-workflow-syntax
part: 1
tags: [github-actions,expressions,contexts,concurrency,path-filters,workflow]
versions: "GitHub Actions, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# Workflow syntax: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basics](basics.en.md). The workflows were checked with actionlint 1.7.12 and run locally with act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). The output shows act log lines (`[Workflow/job] | …`): on GitHub the log looks different, but the same steps run. Long paths are shortened to `…`.

## needs results and status functions

```yaml
name: Pipeline
on: workflow_dispatch
jobs:
  plan:
    runs-on: ubuntu-latest
    outputs:
      shards: ${{ steps.plan.outputs.shards }}
    steps:
      - id: plan
        run: echo 'shards=["unit", "api", "ui"]' >> "$GITHUB_OUTPUT"
  test:
    needs: plan
    runs-on: ubuntu-latest
    strategy:
      fail-fast: false
      matrix:
        shard: ${{ fromJSON(needs.plan.outputs.shards) }}
    steps:
      - run: |
          echo "testing ${{ matrix.shard }}"
          if [ "${{ matrix.shard }}" = ui ]; then exit 1; fi
  report:
    needs: [plan, test]
    if: ${{ !cancelled() }}
    runs-on: ubuntu-latest
    steps:
      - run: echo "plan=${{ needs.plan.result }} test=${{ needs.test.result }}"
  deploy:
    needs: test
    if: github.ref == 'refs/heads/main'
    runs-on: ubuntu-latest
    steps:
      - run: echo "deploying"
```

```console
$ act workflow_dispatch -W .github/workflows/pipeline.yml
[Pipeline/plan]   ⚙  ::set-output:: shards=["unit", "api", "ui"]
[Pipeline/plan] 🏁  Job succeeded
[Pipeline/test-1]   | testing unit
[Pipeline/test-2]   | testing api
[Pipeline/test-3]   | testing ui
[Pipeline/test-3]   ❌  Failure - Main echo "testing ui"
[Pipeline/report]   | plan=success test=failure
[Pipeline/report] 🏁  Job succeeded
Error: Job 'test' failed
```

- `needs.<id>.result` is `success`, `failure`, `cancelled` or `skipped`. A matrix job has a single result: one failed shard — `failure`.
- `report` ran although `test` failed: the `!cancelled()` condition replaces the implicit `success()`. Without a status function in the condition, a dependent job is skipped when any ancestor fails.
- `deploy` was skipped: its implicit condition is the success of `test`, and `github.ref == …` is joined to it with "and".
- In act a matrix job prints `Job failed` lines for all shards, even successful ones; on GitHub green shards stay green.

| Job condition | When it runs |
|---|---|
| (none) | all `needs` succeeded |
| `always()` | always, even when the run is cancelled |
| `!cancelled()` | if the run is not cancelled |
| `failure()` | if any ancestor failed |
| `needs.test.result == 'failure'` | only together with a status function, for example `always() && needs.test.result == 'failure'` |

## A dynamic matrix

The `plan` job writes a JSON array to `$GITHUB_OUTPUT`, the `test` job expands it with `fromJSON`. This way the list of shards, monorepo packages or environments is computed by a script at run time. Limits: the result has the same 256-job limit, and an empty array gives a matrix error — it is guarded with `if: needs.plan.outputs.shards != '[]'`.

## inputs and github.event.inputs

In the example from the [basics](basics.en.md#environment-variables-and-the-env-context) with `--input dry-run=false`:

| Expression | Value | `if` |
|---|---|---|
| `inputs.dry-run` | boolean `false` | false — the step was skipped |
| `github.event.inputs.dry-run` | the string `'false'` | a non-empty string — true, the step ran |
| `inputs.dry-run && 'dry run' \|\| 'real run'` | `real run` | — |

The rule: in new workflows read parameters only from `inputs`. It also works in reusable workflows (`workflow_call`).

## Concurrency

```yaml
concurrency:
  group: ${{ github.workflow }}-${{ github.ref }}
  cancel-in-progress: ${{ github.event_name == 'pull_request' }}
```

| Key | Behavior |
|---|---|
| `group` | the group name; at most one run or job of the group executes at a time |
| no `cancel-in-progress` | a new run waits; there can be only one pending — an older pending one is cancelled (`queue: single` by default) |
| `cancel-in-progress: true` | a new run cancels the running one |
| `queue: max` | up to 100 pending in FIFO order, extra ones are cancelled |

Here for PRs a new push cancels an outdated run, while pushes to `main` wait for each other — every `main` commit is checked.

Deployments one at a time, with nothing lost:

```yaml
jobs:
  deploy:
    runs-on: ubuntu-latest
    concurrency:
      group: production
      queue: max
    steps:
      - run: echo "deploying $GITHUB_SHA"
```

- `concurrency` exists at the workflow and job level; for deployments — at the job level so tests are not blocked.
- `queue: max` together with `cancel-in-progress: true` is a validation error.
- `queue` is recent: actionlint 1.7.12 does not know it yet:

```console
$ actionlint .github/workflows/deploy.yml
.github/workflows/deploy.yml:10:7: unexpected key "queue" for "concurrency" section. expected one of "cancel-in-progress", "group" [syntax-check]
```

act does not implement `concurrency` — the behavior can be checked only on GitHub.

## Path filters and required checks

- A workflow skipped because of `paths`/`paths-ignore` or `branches` **does not create a check**. If that check is required in branch protection, it stays **Pending**, and the PR cannot be merged.
- Workarounds: do not make such a workflow required; filter at the job level (`if` on the result of a job that detects changed files) — a job with the skipped status counts as a successful check; or a separate "summary" job that always runs and checks `needs.*.result`.
- The list of changed files: for a PR — a three-dot diff with the base branch, for a push — a two-dot diff between the old and new commit. With a push of more than 1,000 commits or a diff timeout the workflow always runs.

## Related materials

- Next: [expert theory](expert.en.md)
- Branch protection and required checks: [02 · Git for CI/CD](../02-git-workflows/advanced.en.md#branch-protection)
- The matrix: [04 · Build and test in CI](../04-build-and-test/advanced.en.md#matrix-include-and-exclude)

## Sources

- [GitHub Docs: Workflow syntax — `jobs.<job_id>.needs`](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#jobsjob_idneeds)
- [GitHub Docs: Control the concurrency of workflows and jobs](https://docs.github.com/en/actions/how-tos/write-workflows/choose-when-workflows-run/control-workflow-concurrency)
- [GitHub Docs: Workflow syntax — concurrency](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#concurrency)
- [GitHub Docs: Contexts reference — needs](https://docs.github.com/en/actions/reference/workflows-and-actions/contexts#needs-context)
