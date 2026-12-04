---
title: "Workflow syntax: basics"
lang: en
track: cicd
kind: module
doc: basics
slug: 05-workflow-syntax
part: 1
tags: [github-actions,expressions,contexts,concurrency,path-filters,workflow]
versions: "GitHub Actions, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Workflow syntax: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [03 · GitHub Actions basics](../03-github-actions-basics/basics.en.md). The workflows were checked with actionlint 1.7.12 and run locally with act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). The output shows act log lines (`[Workflow/job] | …`): on GitHub the log looks different, but the same steps run. Long paths are shortened to `…`.

## Expressions

`${{ <expression> }}` is evaluated by GitHub **before** the step runs; in `run` the result is substituted straight into the script text.

| What | Example |
|---|---|
| Literals | `true`, `null`, `42`, `'string'` (single quotes only; `''` inside is an escaped quote) |
| Property access | `github.ref`, `github.event.pull_request.number`, `matrix['python']` |
| Operators | `( )`, `[ ]`, `.`, `!`, `<`, `<=`, `>`, `>=`, `==`, `!=`, `&&`, `\|\|` |
| A missing property | an empty string, not an error |

## Contexts

| Context | What it contains |
|---|---|
| `github` | the event and the run: `event_name`, `ref`, `sha`, `actor`, `repository`, `event.*` |
| `env` | variables from the `env` keys of the workflow, job, step |
| `vars` | configuration variables of the repository, organization, environment ([06 · Secrets and environments](../06-secrets-and-environments/basics.en.md)) |
| `secrets` | secrets |
| `inputs` | `workflow_dispatch` and reusable workflow parameters |
| `job`, `runner` | job status, services; the runner's OS, architecture, temp folder |
| `steps` | `outputs`, `outcome`, `conclusion` of previous steps with an `id` |
| `strategy`, `matrix` | the settings and the current matrix combination |
| `needs` | `outputs` and `result` of the jobs in `needs` |

## Environment variables and the env context

```yaml
name: Expressions
on:
  workflow_dispatch:
    inputs:
      target:
        type: choice
        options: [staging, production]
        default: staging
      dry-run:
        type: boolean
        default: true
env:
  APP: shop
  LEVEL: workflow
jobs:
  demo:
    runs-on: ubuntu-latest
    env:
      LEVEL: job
    steps:
      - uses: actions/checkout@v7
      - name: Env precedence
        env:
          LEVEL: step
        run: echo "LEVEL=$LEVEL APP=$APP"
      - run: echo "LEVEL=$LEVEL"
      - name: Functions
        run: |
          echo "${{ format('{0}-{1}', env.APP, inputs.target) }}"
          echo "${{ startsWith(github.ref, 'refs/heads/') }}"
          echo "${{ contains(fromJSON('["staging", "production"]'), inputs.target) }}"
          echo "${{ join(fromJSON('[1, 2, 3]'), '+') }}"
          echo "${{ hashFiles('requirements-dev.txt') }}"
      - name: Ternary idiom
        run: echo "${{ inputs.dry-run && 'dry run' || 'real run' }}"
      - name: Boolean input
        if: inputs.dry-run
        run: echo "inputs.dry-run is true"
      - name: String input
        if: github.event.inputs.dry-run
        run: echo "github.event.inputs.dry-run is the string '${{ github.event.inputs.dry-run }}'"
      - name: Loose equality
        run: |
          echo "1 == '1': ${{ 1 == '1' }}"
          echo "'abc' == 'ABC': ${{ 'abc' == 'ABC' }}"
          echo "null == 0: ${{ null == 0 }}"
```

```console
$ act workflow_dispatch -W .github/workflows/expr.yml --input dry-run=false --input target=production
[Expressions/demo]   | LEVEL=step APP=shop
[Expressions/demo]   | LEVEL=job
[Expressions/demo]   | shop-production
[Expressions/demo]   | true
[Expressions/demo]   | true
[Expressions/demo]   | 1+2+3
[Expressions/demo]   | 55295285d9184d4a89c9557643c7065ca0d46f50f1f6034ddc6bd92b603ef40c
[Expressions/demo]   | real run
[Expressions/demo]   | github.event.inputs.dry-run is the string 'false'
[Expressions/demo]   | 1 == '1': true
[Expressions/demo]   | 'abc' == 'ABC': true
[Expressions/demo]   | null == 0: true
[Expressions/demo] 🏁  Job succeeded
```

- `env` is declared at three levels; the closest level wins: step → job → workflow.
- In `run` the shell reads the variable: `$LEVEL`. In an expression — through the context: `${{ env.LEVEL }}`.
- The `Boolean input` step was skipped: `inputs.dry-run` is the boolean `false`. The `String input` step ran — explained in the [advanced theory](advanced.en.md#inputs-and-githubeventinputs).

## Functions

| Function | Result in the example |
|---|---|
| `format('{0}-{1}', env.APP, inputs.target)` | `shop-production` |
| `startsWith(github.ref, 'refs/heads/')` | `true`; there is also `endsWith` |
| `contains(fromJSON('["staging", "production"]'), inputs.target)` | `true` — search in an array; for strings — a substring search |
| `join(fromJSON('[1, 2, 3]'), '+')` | `1+2+3` |
| `hashFiles('requirements-dev.txt')` | SHA-256 of the files; the basis of cache keys ([04 · Build and test in CI](../04-build-and-test/advanced.en.md#actionscache-key-and-restore-keys)) |
| `toJSON(value)`, `fromJSON(text)` | JSON serialization and parsing |

Status functions for `if`: `success()` (implicit by default), `failure()`, `always()`, `cancelled()` — see [03 · GitHub Actions basics](../03-github-actions-basics/advanced.en.md#conditions-and-error-handling).

## Conditions

```yaml
steps:
  - if: github.event_name == 'push' && github.ref == 'refs/heads/main'
    run: echo "push to main"
  - if: contains(github.event.pull_request.labels.*.name, 'skip-e2e') == false
    run: echo "e2e tests"
```

- `if` can be written without `${{ }}`.
- `labels.*.name` is an **object filter**: an array of the `name` fields of all labels.

## Event filters

```yaml
on:
  push:
    branches: [main, "releases/**", "!releases/**-alpha"]
    tags: ["v*"]
    paths-ignore: ["docs/**", "**.md"]
  pull_request:
    paths: ["src/**", "tests/**", "requirements*.txt"]
```

| Filter | Meaning |
|---|---|
| `branches` / `branches-ignore` | the branch name (for `pull_request` — the target) by glob; `!` excludes; both keys together are not allowed |
| `tags` / `tags-ignore` | tag names |
| `paths` / `paths-ignore` | at least one changed file matched (or all matched with `-ignore`) |
| `branches` + `paths` | the workflow runs only if both are satisfied |

Glob: `*` — any characters except `/`, `**` — any characters including `/`.

## Common beginner mistakes

- ❌ `if: ${{ inputs.x }} == 'a'` → ✅ the whole expression inside the braces or without them.
- ❌ Double quotes in expressions → ✅ only `'single'` ones.
- ❌ `branches` and `branches-ignore` in one event → ✅ `branches` with `!` patterns.
- ❌ `${{ inputs.x }}` straight in `run` → ✅ through `env` (script injection is the topic of [14 · Pipeline security](../14-pipeline-security/overview.en.md)).

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [04 · Build and test in CI](../04-build-and-test/overview.en.md)

## Sources

- [GitHub Docs: Evaluate expressions in workflows and actions](https://docs.github.com/en/actions/reference/workflows-and-actions/expressions)
- [GitHub Docs: Contexts reference](https://docs.github.com/en/actions/reference/workflows-and-actions/contexts)
- [GitHub Docs: Workflow syntax — on.push.paths](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#onpushpull_requestpull_request_targetpathspaths-ignore)
- [GitHub Docs: Variables reference](https://docs.github.com/en/actions/reference/workflows-and-actions/variables)
