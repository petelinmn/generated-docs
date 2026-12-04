---
title: "Workflow syntax: expert"
lang: en
track: cicd
kind: module
doc: expert
slug: 05-workflow-syntax
part: 1
tags: [github-actions,expressions,contexts,concurrency,path-filters,workflow]
versions: "GitHub Actions, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Workflow syntax: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The workflows were checked with actionlint 1.7.12 and run locally with act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). The output shows act log lines (`[Workflow/job] | …`): on GitHub the log looks different, but the same steps run. Long paths are shortened to `…`.

## Reference

### Operators and type coercion

| Rule | Value |
|---|---|
| Precedence (from high) | `( )`, `[ ]`, `.`, `!`, comparisons `<` `<=` `>` `>=`, `==` `!=`, `&&`, `\|\|` |
| `&&`, `\|\|` | return an operand, not a boolean |
| Falsy values | `false`, `0`, `-0`, `''`, `null` |
| Comparing different types | both are converted to a number |
| `null` → | `0` |
| boolean → | `true` → `1`, `false` → `0` |
| string → | the number from its JSON form; an empty string → `0`; otherwise `NaN` |
| array, object → | `NaN`; equal only as the same instance |
| `NaN` in `<`, `>`, `<=`, `>=` | always `false` |
| strings | compared case-insensitively |
| `steps.*.outputs.*` | always strings; for numbers — `fromJSON()` |

### Functions

| Function | Purpose |
|---|---|
| `contains(search, item)` | a substring in a string or an element in an array; case-insensitive |
| `startsWith`, `endsWith` | prefix and suffix; case-insensitive |
| `format(str, v0, v1, …)` | `{0}`; braces are doubled: `{{` |
| `join(array, sep)` | join an array; `sep` defaults to `,` |
| `toJSON`, `fromJSON` | JSON both ways; `fromJSON` turns a string into a number or boolean |
| `hashFiles(path, …)` | SHA-256 of files in `GITHUB_WORKSPACE`; empty if nothing matched |
| `success()`, `failure()`, `always()`, `cancelled()` | status; only in `if` |

### Where contexts are available (part of the table)

| Key | Contexts | Functions |
|---|---|---|
| `run-name`, `concurrency` (workflow) | `github`, `inputs`, `vars` | — |
| `env` (workflow) | `github`, `secrets`, `inputs`, `vars` | — |
| `jobs.<id>.if` | `github`, `needs`, `vars`, `inputs` | status |
| `jobs.<id>.concurrency` | `github`, `needs`, `strategy`, `matrix`, `inputs`, `vars` | — |
| `jobs.<id>.steps.if` | `github`, `needs`, `strategy`, `matrix`, `job`, `runner`, `env`, `vars`, `steps`, `inputs` | status, `hashFiles` |
| `jobs.<id>.steps.run`, `env`, `with` | everything, including `secrets` | `hashFiles` |

### Filters and concurrency

| What | Value |
|---|---|
| `branches` with `branches-ignore`, `paths` with `paths-ignore` | not allowed in one event |
| Pattern order | matters: a `!pattern` after a match excludes, a positive one after an exclusion brings it back |
| Push > 1,000 commits, diff timeout | a workflow with `paths` always runs |
| Diff > 3,000 files | if the matching files are not in the first 3,000 — it does not run |
| `concurrency.group` | case-insensitive; shared by all workflows of the repository |
| `concurrency.queue` | `single` (default) or `max` (up to 100 pending) |
| Order in a group | FIFO by the time waiting started |

## Internals

1. On an event GitHub selects workflows by `on` and filters; a workflow skipped by a filter creates neither a run nor a check.
2. Workflow-level expressions (`run-name`, `concurrency`, `env`) are evaluated when the run is created, so `needs`, `matrix`, `steps` are not there.
3. `jobs.<id>.if` is evaluated when all `needs` are finished, **before** the matrix is expanded — hence no `matrix` and `env`.
4. The implicit condition without a status function is `success() && (your condition)`. A status function in the condition disables the implicit `success()`.
5. Before a step the runner evaluates `if`, then `env`, `with` and the `run` text; substitution into `run` is textual, before the shell starts.
6. `concurrency` is handled by the queue service: with `cancel-in-progress` the running run gets cancelled, otherwise the new one becomes pending, and the previous pending one is cancelled (with `queue: single`).

## Gotchas

### `if` starts with `!`

```yaml
jobs:
  report:
    if: !cancelled()
```

```console
$ actionlint .github/workflows/bang.yml
.github/workflows/bang.yml:5:9: string should not be empty [syntax-check]
  |
5 |     if: !cancelled()
  |         ^~~~~~~~~~~~
```

In YAML `!` starts a tag, and the value becomes empty. The correct form: `if: ${{ !cancelled() }}`.

### matrix and env in a job condition

```yaml
jobs:
  test:
    if: matrix.os == 'linux'
    strategy:
      matrix:
        os: [linux]
```

```console
$ actionlint .github/workflows/jobif.yml
.github/workflows/jobif.yml:5:9: context "matrix" is not allowed here. available contexts are "github", "inputs", "needs", "vars". see https://docs.github.com/en/actions/learn-github-actions/contexts#context-availability for more details [expression]
  |
5 |     if: matrix.os == 'linux'
  |         ^~~~~~~~~
```

A job condition is evaluated before the matrix is expanded. A matrix condition goes on steps, or the combination is removed with `exclude`.

### The ternary idiom and an empty string

```yaml
name: Pitfall
on: workflow_dispatch
jobs:
  demo:
    runs-on: ubuntu-latest
    env:
      FLAG: "false"
    steps:
      - name: Empty string in the ternary idiom
        run: echo "suffix=[${{ true && '' || 'fallback' }}]"
      - name: A string "false" is truthy
        if: env.FLAG
        run: echo "env.FLAG is the non-empty string '$FLAG', so the step runs"
      - name: Compare explicitly
        if: env.FLAG == 'true'
        run: echo "not printed"
      - name: Number coercion
        run: |
          echo "'1.0' == 1: ${{ '1.0' == 1 }}"
          echo "'' == 0: ${{ '' == 0 }}"
```

```console
$ act workflow_dispatch -W .github/workflows/pitfall.yml
[Pitfall/demo]   | suffix=[fallback]
[Pitfall/demo]   | env.FLAG is the non-empty string 'false', so the step runs
[Pitfall/demo]   | '1.0' == 1: true
[Pitfall/demo]   | '' == 0: true
[Pitfall/demo] 🏁  Job succeeded
```

- `true && '' || 'fallback'` gives `fallback`: `''` is falsy, and `||` takes the right operand. The idiom `a && b || c` works only if `b` is truthy.
- `if: env.FLAG` with `FLAG: "false"` is true: a non-empty string. Compare explicitly: `env.FLAG == 'true'`.
- `'1.0' == 1` and `'' == 0` are true because of the conversion to a number.

### Case-insensitive comparison

`'abc' == 'ABC'` is `true` (the example from the [basics](basics.en.md#environment-variables-and-the-env-context)). Expressions cannot check exact case — a step with a script is needed.

### Shared concurrency groups

The group `${{ github.ref }}` in two workflows is one group: a CI run cancels a linter run on the same branch. Add `${{ github.workflow }}`. And `cancel-in-progress: true` without a condition also cancels checks of `main` commits — some commits stay unchecked.

### `paths` and required checks

Details are in the [advanced theory](advanced.en.md#path-filters-and-required-checks): a PR that touched only documentation waits forever for a skipped required check.

## Trade-offs and alternatives

- **A `paths` filter in `on` or at the job level:** `on` saves the whole run but breaks required checks; the job level (detecting changed files in a separate job) is more complex, but the check always exists.
- **Logic in expressions or in a script:** expressions are visible in the graph and skip jobs without a runner, but are weakly typed; a script is testable and clear, but starts a runner.
- **`cancel-in-progress` or a queue:** cancelling saves minutes on PRs; deployments need a queue, otherwise a cancelled deploy can leave the environment in an intermediate state.
- **A dynamic or a static matrix:** a dynamic one is more precise (only affected packages), but adds a `plan` job and makes debugging harder.

## Interview questions

<details><summary>1. Where can `if` be written without `${{ }}`?</summary>

In `jobs.<id>.if` and `steps[*].if` the value is always evaluated as an expression, so the braces can be omitted. The exception is an expression starting with `!`: in YAML it is a tag, so `${{ !cancelled() }}` is needed.

→ [expert](expert.en.md#if-starts-with-)

</details>

<details><summary>2. What is the precedence of `env` at different levels?</summary>

A step overrides the job, the job overrides the workflow: in the example `LEVEL=step`, then `LEVEL=job`.

→ [basics](basics.en.md#environment-variables-and-the-env-context)

</details>

<details><summary>3. How does `inputs` differ from `github.event.inputs`?</summary>

The `inputs` context keeps types (a boolean stays a boolean), in `github.event.inputs` all values are strings. `if: github.event.inputs.dry-run` is true even for `'false'`.

→ [advanced](advanced.en.md#inputs-and-githubeventinputs)

</details>

<details><summary>4. How does the `cond && 'a' || 'b'` idiom work and where does it break?</summary>

`&&` and `||` return an operand, not a boolean. If `'a'` is an empty string (a falsy value), the result is always `'b'`.

→ [expert](expert.en.md#the-ternary-idiom-and-an-empty-string)

</details>

<details><summary>5. How are values of different types compared?</summary>

Loose equality: with different types both are converted to a number (`null` → 0, `true` → 1, `''` → 0, a string as a JSON number or NaN). Strings are compared case-insensitively.

→ [expert](expert.en.md#reference)

</details>

<details><summary>6. How to run a job even if a dependency failed, but not on cancellation?</summary>

`if: ${{ !cancelled() }}` or `if: always()`. The first does not run the job if the run was cancelled.

→ [advanced](advanced.en.md#needs-results-and-status-functions)

</details>

<details><summary>7. What values does `needs.<id>.result` have?</summary>

`success`, `failure`, `cancelled`, `skipped`.

→ [advanced](advanced.en.md#needs-results-and-status-functions)

</details>

<details><summary>8. How to build a matrix computed at run time?</summary>

A job writes a JSON array to `$GITHUB_OUTPUT` and exposes it via `outputs`; the next job sets `matrix.<key>: ${{ fromJSON(needs.plan.outputs.x) }}`.

→ [advanced](advanced.en.md#a-dynamic-matrix)

</details>

<details><summary>9. Why can `matrix` not be used in `jobs.<id>.if`?</summary>

A job condition is evaluated before the matrix is expanded; only `github`, `needs`, `vars`, `inputs` are available there. A matrix condition goes on steps.

→ [expert](expert.en.md#matrix-and-env-in-a-job-condition)

</details>

<details><summary>10. What is dangerous about a `paths` filter for required checks?</summary>

If a workflow is skipped because of the filter, its check stays Pending, and a PR with a required check cannot be merged.

→ [advanced](advanced.en.md#path-filters-and-required-checks)

</details>

<details><summary>11. What does `concurrency` with `cancel-in-progress: true` do?</summary>

At most one run of the group executes; a new run cancels the running one. Without `cancel-in-progress` the new one waits, and an older pending one is replaced by the newer.

→ [advanced](advanced.en.md#concurrency)

</details>

<details><summary>12. How to queue deployments instead of cancelling them?</summary>

`concurrency.queue: max` — up to 100 pending runs in FIFO order. Combined with `cancel-in-progress: true` it is a validation error.

→ [advanced](advanced.en.md#concurrency)

</details>

<details><summary>13. Why can a concurrency group `${{ github.ref }}` cancel runs of another workflow?</summary>

Group names are shared across the repository. `github.workflow` is added to the name.

→ [expert](expert.en.md#shared-concurrency-groups)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- Next: [06 · Secrets and environments](../06-secrets-and-environments/overview.en.md)
- Step conditions and status functions: [03 · GitHub Actions basics](../03-github-actions-basics/advanced.en.md#conditions-and-error-handling)

## Sources

- [GitHub Docs: Expressions — operators and comparisons](https://docs.github.com/en/actions/reference/workflows-and-actions/expressions#operators)
- [GitHub Docs: Contexts reference — context availability](https://docs.github.com/en/actions/reference/workflows-and-actions/contexts#context-availability)
- [GitHub Docs: Workflow syntax — on.push.paths](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#onpushpull_requestpull_request_targetpathspaths-ignore)
- [GitHub Docs: Control the concurrency of workflows and jobs](https://docs.github.com/en/actions/how-tos/write-workflows/choose-when-workflows-run/control-workflow-concurrency)
- [actionlint: checks](https://github.com/rhysd/actionlint/blob/main/docs/checks.md)
