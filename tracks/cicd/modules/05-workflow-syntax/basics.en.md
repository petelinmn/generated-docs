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
updated: 2026-12-28
---

# Workflow syntax: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on [03 · GitHub Actions basics](../03-github-actions-basics/basics.en.md). The workflows were checked with actionlint 1.7.12 and run locally with act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). The output shows act log lines (`[Workflow/job] | …`): on GitHub the log looks different, but the same steps run. Long paths are shortened to `…`.

## What this module is about

A static list of commands cannot tell a branch, an event and the result of previous steps so the same check cannot be applied both to a PR and to a release. GitHub Actions has expressions `${{ … }}`, contexts (`github`, `env`, `matrix`, `secrets` and others), functions and `if` conditions for this. The module explains them and shows how they are evaluated; the through scenario implements a small expression evaluator in Python with substitution, comparison, status functions and an empty string for unknown keys. It builds on [module 03](../03-github-actions-basics/basics.en.md) (workflow structure) and [module 04](../04-build-and-test/basics.en.md) where `${{ matrix.python }}` and cache keys already occurred.

By the end of the module the reader can:

- substitute context values into commands and keys;
- write `if` conditions with status functions;
- explain why an unknown property gives an empty string;
- remember that string comparison ignores case.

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

## An analogy: a form with fill-in fields

A letter form has fields "Dear {name}": before sending they are replaced with the recipient's data (contexts) and the paragraph "If you are a customer since 2020…" is printed only if a condition (`if`) holds. A typo in the field name does not cause an error but leaves an empty place so it is easy to miss.

```mermaid
flowchart LR
  T["text with ${{ ... }}"] --> E[evaluator]
  C[contexts: github, env, matrix] --> E
  S[job status] --> E
  E --> R[substituted string or true/false]
```

## A scenario: an expression evaluator

`CTX` is a set of contexts. `lookup` looks up a value by path and returns an empty string for unknown properties. `value` parses a literal, a function call or a path, `evaluate` handles `==`, `!=` and `&&` and `interpolate` substitutes values instead of `${{ … }}`. This is a small model: the real expression language is richer (`||`, `!`, `format`, `hashFiles`, `fromJSON`). The script `expr.py` uses only the standard library (Python 3.13):

```python
import re

CTX = {
    "github": {"ref": "refs/heads/main", "event_name": "push", "actor": "ann"},
    "matrix": {"python": "3.13", "os": "ubuntu"},
    "env": {"LEVEL": "info"},
}

def lookup(path, ctx):
    cur = ctx
    for part in path.split("."):
        cur = cur.get(part, "") if isinstance(cur, dict) else ""   # unknown -> empty string
    return cur

def value(token, ctx, status):
    token = token.strip()
    if token.startswith("'") and token.endswith("'"):
        return token[1:-1]
    m = re.fullmatch(r"(\w+)\((.*)\)", token)
    if m:
        name, raw = m.groups()
        args = [value(a, ctx, status) for a in raw.split(",")] if raw.strip() else []
        funcs = {
            "startsWith": lambda s, p: str(s).lower().startswith(str(p).lower()),   # case-insensitive
            "contains": lambda s, p: str(p).lower() in str(s).lower(),
            "success": lambda: status == "success",
            "failure": lambda: status == "failure",
            "always": lambda: True,
        }
        return funcs[name](*args)
    return lookup(token, ctx)

def same(a, b):
    # GitHub compares strings ignoring case
    return str(a).lower() == str(b).lower() if isinstance(a, str) and isinstance(b, str) else a == b

def evaluate(expr, ctx, status="success"):
    """Supports: a == b, a != b, function calls, and && (a tiny subset of GitHub expressions)."""
    result = True
    for part in expr.split("&&"):
        if "==" in part:
            a, b = part.split("==")
            ok = same(value(a, ctx, status), value(b, ctx, status))
        elif "!=" in part:
            a, b = part.split("!=")
            ok = not same(value(a, ctx, status), value(b, ctx, status))
        else:
            ok = bool(value(part, ctx, status))
        result = result and ok
    return result

def interpolate(text, ctx):
    return re.sub(r"\$\{\{\s*(.*?)\s*\}\}", lambda m: str(value(m.group(1), ctx, "success")), text)

print(interpolate("py ${{ matrix.python }} on ${{ matrix.os }}, level ${{ env.LEVEL }}", CTX))
print("unknown key:", repr(interpolate("[${{ github.nothing }}]", CTX)))
print("main push:", evaluate("github.ref == 'refs/heads/main' && github.event_name == 'push'", CTX))
print("PR event:", evaluate("github.event_name == 'pull_request'", CTX))
print("branch prefix:", evaluate("startsWith(github.ref, 'refs/heads/')", CTX), "| case-insensitive:", evaluate("contains(github.actor, 'ANN')", CTX))
for status in ("success", "failure"):
    print(status, "-> default step runs:", evaluate("success()", CTX, status), "| cleanup always():", evaluate("always()", CTX, status), "| on failure:", evaluate("failure()", CTX, status))
print("case ignored:", evaluate("github.actor == 'ANN'", CTX))
```

```text
py 3.13 on ubuntu, level info
unknown key: '[]'
main push: True
PR event: False
branch prefix: True | case-insensitive: True
success -> default step runs: True | cleanup always(): True | on failure: False
failure -> default step runs: False | cleanup always(): True | on failure: True
case ignored: True
```

### Walkthrough

- Substitution: `${{ matrix.python }}` was replaced with `3.13` and `${{ env.LEVEL }}` with `info`. The unknown `github.nothing` caused no error but gave an empty string (`'[]'`): a typo in a name quietly turns into an empty value so names must be checked against the documentation of contexts.
- Conditions: a `push` to `main` gives `True` and the event `pull_request` gives `False`. String comparison does not distinguish case (`case ignored: True`): `ann` and `ANN` are considered equal as in real expressions. `startsWith` and `contains` are also case-insensitive.
- Status: in `success` a step without `if` runs and on `failure` is skipped (`default step runs: False`); `always()` runs in both cases so it is used for cleanup and sending reports. `failure()` is true only after a failure.

## When to use what

| Construct | Suits | Does not suit, better |
|---|---|---|
| `${{ … }}` in `run` | values that do not depend on a user | data from PR/issue (`github.event.*`): pass through `env` |
| `if:` on a step | skip a step by a condition | complex logic: move to a script |
| `always()` | cleanup, reports | a step that must not run on cancellation: `if: success() \|\| failure()` |
| `matrix.*` | matrix values | values missing from the matrix: an empty string |

Comparison: in GitLab CI conditions are set through `rules:` ([module 12](../12-gitlab-ci/basics.en.md)) and in Jenkins by Groovy code. Substituting values directly into `run` is dangerous for data from a PR: they turn into commands ([pipeline security, module 14](../14-pipeline-security/basics.en.md)).

## Try it yourself

1. Evaluate `github.actor == 'ANN'`. What does the comparison return?
2. Evaluate `evaluate("failure()", CTX, "success")`. When is this condition true?
3. Why is the typo `${{ github.evnt_name }}` dangerous?

<details>
<summary>Answers</summary>

1. `True`: strings are compared ignoring case. For a case-sensitive check another way is needed (for example a command in `run`).
2. `False`: the function is true only when a previous step failed. It is needed for failure notifications.
3. There is no error: the key will give an empty string, the condition `== 'push'` will become false and the step will quietly be skipped while the build looks green.

</details>

## Summary

- Expressions `${{ … }}` substitute context values and evaluate conditions.
- An unknown property gives an empty string and not an error.
- String comparisons ignore case.
- `success()`, `failure()`, `always()` control steps by the result of previous ones.

**Next:** values are not only open ones: passwords and tokens require separate storage — in the module [Secrets and environments](../06-secrets-and-environments/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [04 · Build and test in CI](../04-build-and-test/overview.en.md)

## Sources

- [GitHub Docs: Evaluate expressions in workflows and actions](https://docs.github.com/en/actions/reference/workflows-and-actions/expressions)
- [GitHub Docs: Contexts reference](https://docs.github.com/en/actions/reference/workflows-and-actions/contexts)
- [GitHub Docs: Workflow syntax — on.push.paths](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#onpushpull_requestpull_request_targetpathspaths-ignore)
- [GitHub Docs: Variables reference](https://docs.github.com/en/actions/reference/workflows-and-actions/variables)
