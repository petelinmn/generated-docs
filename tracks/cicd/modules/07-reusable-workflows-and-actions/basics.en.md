---
title: "Reuse: basics"
lang: en
track: cicd
kind: module
doc: basics
slug: 07-reusable-workflows-and-actions
part: 2
tags: [github-actions,reusable-workflows,composite-actions,javascript-actions,docker-actions,workflow]
versions: "GitHub Actions (workflow_call, node24 actions), act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Reuse: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [05 · Workflow syntax](../05-workflow-syntax/basics.en.md) and [06 · Secrets and environments](../06-secrets-and-environments/basics.en.md). The workflows were checked with actionlint 1.7.12 and run locally with act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). The output shows act log lines (`[Workflow/job] | …`): on GitHub the log looks different, but the same steps run. Long paths are shortened to `…`.

## Two ways to reuse

| | Reusable workflow | Composite action |
|---|---|---|
| What it is | a workflow with `on: workflow_call` | `action.yml` with `runs.using: composite` |
| Where it is called | `jobs.<id>.uses` — instead of a job | `steps[*].uses` — instead of a step |
| Contains | jobs with their own `runs-on` | only steps, no jobs |
| Secrets | takes `secrets` | does not; values come through `inputs` |
| Log | each step separately | one step, even with several inside |
| Nesting | up to 10 levels of workflows | up to 10 composite actions in one workflow |
| Marketplace | cannot be published | can be |

## A reusable workflow

The called file `.github/workflows/test-python.yml`:

```yaml
name: Reusable tests
on:
  workflow_call:
    inputs:
      python:
        type: string
        default: "3.13"
    secrets:
      api-token:
        required: false
    outputs:
      summary:
        description: Test summary
        value: ${{ jobs.test.outputs.summary }}
jobs:
  test:
    runs-on: ubuntu-latest
    outputs:
      summary: ${{ steps.run.outputs.summary }}
    steps:
      - id: run
        env:
          API_TOKEN: ${{ secrets.api-token }}
          APP: ${{ env.APP }}
        run: |
          echo "python=${{ inputs.python }} token-set=${{ secrets.api-token != '' }} APP='$APP'"
          echo "summary=python ${{ inputs.python }} ok" >> "$GITHUB_OUTPUT"
```

| Key | Meaning |
|---|---|
| `on.workflow_call.inputs` | parameters: `type` — `boolean`, `number` or `string`, `default`, `required` |
| `on.workflow_call.secrets` | expected secrets; `required: true` only checks that the secret is passed |
| `on.workflow_call.outputs` | the value is taken from `jobs.<id>.outputs` of the called workflow |

The caller workflow:

```yaml
name: CI
on: workflow_dispatch
env:
  APP: shop
jobs:
  test:
    strategy:
      matrix:
        python: ["3.12", "3.13"]
    uses: ./.github/workflows/test-python.yml
    with:
      python: ${{ matrix.python }}
    secrets:
      api-token: ${{ secrets.API_TOKEN }}
  report:
    needs: test
    runs-on: ubuntu-latest
    steps:
      - run: echo "summary=${{ needs.test.outputs.summary }}"
```

```console
$ act workflow_dispatch -W .github/workflows/ci.yml --secret API_TOKEN=s3cr3t-value
[test-1/Reusable tests/test]   | python=3.12 token-set=true APP=''
[test-2/Reusable tests/test]   | python=3.13 token-set=true APP=''
[test-1/Reusable tests/test] 🏁  Job succeeded
[test-2/Reusable tests/test] 🏁  Job succeeded
[CI/report]   | summary=python 3.13 ok
[CI/report] 🏁  Job succeeded
```

- The caller's `test` job has no `runs-on` and `steps` — the called workflow sets them.
- `strategy.matrix` on the calling job is allowed: two versions — two calls.
- A call from another repository: `uses: org/ci-templates/.github/workflows/test-python.yml@v1`.

## A composite action

The file `.github/actions/greet/action.yml`:

```yaml
name: Greet
description: Print a greeting and return it as an output
inputs:
  who:
    description: Who to greet
    required: false
    default: world
outputs:
  greeting:
    description: The greeting text
    value: ${{ steps.make.outputs.greeting }}
runs:
  using: composite
  steps:
    - id: make
      shell: bash
      env:
        WHO: ${{ inputs.who }}
      run: echo "greeting=Hello, $WHO!" >> "$GITHUB_OUTPUT"
    - shell: bash
      run: echo "${{ steps.make.outputs.greeting }}"
```

Usage:

```yaml
name: Actions
on: workflow_dispatch
jobs:
  demo:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - id: greet
        uses: ./.github/actions/greet
        with:
          who: Ann
      - run: echo "composite output=${{ steps.greet.outputs.greeting }}"
      - id: js
        uses: ./.github/actions/hello-js
        with:
          who: Bob
      - run: echo "js output length=${{ steps.js.outputs.length }}"
```

```console
$ act workflow_dispatch -W .github/workflows/actions.yml
[Actions/demo]   | Hello, Ann!
[Actions/demo]   | composite output=Hello, Ann!
[Actions/demo]   | Hello, Bob! (node v24.23.0)
[Actions/demo]   | js output length=27
[Actions/demo] 🏁  Job succeeded
```

- Required `action.yml` keys: `name`, `description`, `runs`.
- In a composite every step with `run` requires `shell`.
- An action output is declared in `outputs` and takes its value from a step (`value: ${{ steps.make.outputs.greeting }}`).
- The local action `./.github/actions/greet` is read from the working folder — `actions/checkout` is needed first.

## Common beginner mistakes

- ❌ `runs-on` on a job that calls a reusable workflow → ✅ the called workflow sets the runner.
- ❌ Expecting the caller workflow's `env` to be visible inside the called one → ✅ pass it through `inputs`.
- ❌ `run` without `shell` in a composite → ✅ `shell: bash` on every step.
- ❌ A local action without checkout → ✅ `actions/checkout` before `uses: ./…`.
- ❌ Referencing someone's action with `@main` → ✅ a version tag or SHA.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Job outputs: [03 · GitHub Actions basics](../03-github-actions-basics/advanced.en.md#the-job-graph-and-outputs)

## Sources

- [GitHub Docs: Reuse workflows](https://docs.github.com/en/actions/how-tos/reuse-automations/reuse-workflows)
- [GitHub Docs: Reusing workflow configurations](https://docs.github.com/en/actions/reference/workflows-and-actions/reusing-workflow-configurations)
- [GitHub Docs: Metadata syntax for GitHub Actions](https://docs.github.com/en/actions/reference/workflows-and-actions/metadata-syntax)
