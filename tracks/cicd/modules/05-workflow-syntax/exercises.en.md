---
title: "Exercises: Workflow syntax"
lang: en
track: cicd
kind: module
doc: exercises
slug: 05-workflow-syntax
part: 1
tags: [github-actions,expressions,contexts,concurrency,path-filters,workflow]
versions: "GitHub Actions, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Exercises: Workflow syntax

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Run workflows in your own test repository or locally with act.

## 1. 🟢 env levels and the ternary idiom

**Task:** set `LEVEL` at three levels; the first step overrides it, the second does not. The third step prints `branch` if the run is on a branch, otherwise `not a branch`.

**Expected result:** `LEVEL=step`, `LEVEL=job`, `branch`.

<details><summary>Hint</summary>

`startsWith(github.ref, 'refs/heads/')`, the `&& … || …` idiom.

</details>

<details><summary>Solution</summary>

```yaml
name: Env levels
on: workflow_dispatch
env:
  LEVEL: workflow
jobs:
  demo:
    runs-on: ubuntu-latest
    env:
      LEVEL: job
    steps:
      - env:
          LEVEL: step
        run: echo "LEVEL=$LEVEL"
      - run: echo "LEVEL=$LEVEL"
      - run: echo "${{ startsWith(github.ref, 'refs/heads/') && 'branch' || 'not a branch' }}"
```

</details>

## 2. 🟡 Plan, tests, report

**Task:** the `plan` job computes the shard list `unit`, `api`, `ui`; `test` runs a matrix over it without fail-fast; `report` always runs except on cancellation and prints the results of `plan` and `test`; `deploy` — only on `main` and when the tests succeed.

**Expected result:** when the `ui` shard fails: `plan=success test=failure`, `deploy` is skipped.

<details><summary>Hint</summary>

`$GITHUB_OUTPUT`, `fromJSON`, `${{ !cancelled() }}`, `needs.<id>.result`.

</details>

<details><summary>Solution</summary>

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

</details>

## 3. 🟡 Filters and cancelling outdated runs

**Task:** the workflow runs on pushes to `main`, `releases/**` (except `-alpha`) and tags `v*`, ignores documentation-only changes; on PRs — only when code, tests or dependencies change. A new push to a PR cancels the old run, a push to `main` does not.

**Expected result:** no actionlint findings; `cancel-in-progress` is true only for `pull_request`.

<details><summary>Hint</summary>

a `!` pattern after a positive one, `cancel-in-progress` with an expression, `github.workflow` in the group.

</details>

<details><summary>Solution</summary>

```yaml
name: Triggers
on:
  push:
    branches: [main, "releases/**", "!releases/**-alpha"]
    tags: ["v*"]
    paths-ignore: ["docs/**", "**.md"]
  pull_request:
    paths: ["src/**", "tests/**", "requirements*.txt"]
concurrency:
  group: ${{ github.workflow }}-${{ github.ref }}
  cancel-in-progress: ${{ github.event_name == 'pull_request' }}
jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - run: echo "ref=$GITHUB_REF"
```

</details>

## 4. 🔴 Two flags without traps

**Task:** a boolean `dry-run` parameter: print `dry run` when `true` and `real run` when `false`, with two steps with `if`.

**Expected result:** `--input dry-run=false` → only `real run`; `--input dry-run=true` → only `dry run`.

<details><summary>Hint</summary>

The `inputs` context, not `github.event.inputs`; negation goes inside `${{ }}`.

</details>

<details><summary>Solution</summary>

```yaml
name: Flags
on:
  workflow_dispatch:
    inputs:
      dry-run:
        type: boolean
        default: true
jobs:
  demo:
    runs-on: ubuntu-latest
    steps:
      - if: inputs.dry-run
        run: echo "dry run"
      - if: ${{ !inputs.dry-run }}
        run: echo "real run"
```

</details>
