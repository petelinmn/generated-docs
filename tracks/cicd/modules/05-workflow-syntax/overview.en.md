---
title: "Workflow syntax"
lang: en
track: cicd
kind: module
doc: overview
slug: 05-workflow-syntax
part: 1
levels: [1, 2, 3, 4]
tags: [github-actions,expressions,contexts,concurrency,path-filters,workflow]
versions: "GitHub Actions, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# Workflow syntax

🌐 [Русский](overview.ru.md) · **English**

> The GitHub Actions expression language: where to get run data from, how to write conditions, connect jobs and not run anything unnecessary.

## In short

Everything dynamic in a workflow is an **expression** `${{ … }}`. Expressions read **contexts** (`github`, `env`, `inputs`, `matrix`, `needs`, `steps`, `secrets`, …), use operators and functions and are evaluated before a step or job runs. Conditions `if`, data passing between jobs, dynamic matrices and `concurrency` groups are built on them. The `branches`, `tags` and `paths` filters decide whether to run the workflow at all.

## Key ideas

- `if` is evaluated as an expression even without `${{ }}`, except expressions starting with `!`.
- Step-level `env` overrides the job, the job overrides the workflow.
- Comparison is loose: different types are converted to a number, strings compare case-insensitively.
- `&&`/`||` return an operand: `cond && 'a' || 'b'` is a ternary that breaks on an empty string.
- `inputs` keeps types, `github.event.inputs` holds only strings.
- `needs.<id>.result` and status functions decide the fate of dependent jobs.
- `concurrency` limits parallel runs, `paths` — running by changed files.

## Minimal example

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

Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Task | Tool |
|---|---|
| A step only for `main` | `if: github.ref == 'refs/heads/main'` |
| Do not run CI on documentation edits | `paths-ignore` (careful with required checks) |
| Cancel outdated PR runs | `concurrency` + `cancel-in-progress` |
| Deployments strictly one at a time | job-level `concurrency`, `queue: max` |
| The list of shards is computed by a script | a dynamic matrix via `fromJSON` |
| Complex logic of many conditions | a script in a step, not an expression in YAML |

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | expressions, contexts, environment variables, functions, event filters |
| [2. Advanced theory](advanced.en.md) | needs results, a dynamic matrix, inputs, concurrency, path filters and required checks |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cicd 05-workflow-syntax level 5` |
| 6. Tests | not created yet — `/learn cicd 05-workflow-syntax level 6` |

## Related materials

- Before: [04 · Build and test in CI](../04-build-and-test/overview.en.md), [03 · GitHub Actions basics](../03-github-actions-basics/overview.en.md)
- Next: [06 · Secrets and environments](../06-secrets-and-environments/overview.en.md)
- Required checks: [02 · Git for CI/CD](../02-git-workflows/overview.en.md)
- An aggregate check for a monorepo: [17 · Performance and monorepos](../17-performance-and-monorepos/advanced.en.md#an-aggregate-check)
- [actionlint](../../tools/actionlint/overview.en.md)
