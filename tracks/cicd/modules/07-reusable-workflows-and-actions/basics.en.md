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
updated: 2026-12-28
---

# Reuse: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on [05 · Workflow syntax](../05-workflow-syntax/basics.en.md) and [06 · Secrets and environments](../06-secrets-and-environments/basics.en.md). The workflows were checked with actionlint 1.7.12 and run locally with act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). The output shows act log lines (`[Workflow/job] | …`): on GitHub the log looks different, but the same steps run. Long paths are shortened to `…`.

## What this module is about

When twenty repositories contain copies of one workflow a bug fix turns into twenty edits. GitHub Actions offers two ways of reuse: a reusable workflow (a whole workflow with `workflow_call`) and a composite action (a set of steps). The module explains how they differ, how input parameters and secrets are passed and why the version of the called code must be pinned; the through scenario models input validation, the granularity of the log and a moved tag in Python. It builds on [module 05](../05-workflow-syntax/basics.en.md) (expressions and contexts) and [module 06](../06-secrets-and-environments/basics.en.md) (secrets that are passed to the called workflow).

By the end of the module the reader can:

- choose between a reusable workflow and a composite action;
- describe input parameters with requiredness and a default;
- explain the difference in the run log;
- pin the version of the called code.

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

## An analogy: a document template and a macro

A reusable workflow is a contract template as a whole: you substitute the parties and the sum and get a ready document with all sections. A composite action is a macro "insert a signature": it replaces one paragraph inside a document. If a template by the link "latest version" is edited by someone all contracts change without your knowledge; a link to a specific edition does not allow this.

```mermaid
flowchart LR
  A[repo A: uses ci.yml python=3.13] --> W[reusable workflow]
  B[repo B: uses ci.yml python=3.12 coverage=90] --> W
  W --> S[steps with inputs substituted]
```

## A scenario: inputs, the log and versions

The class `Reusable` models a reusable workflow: declared `inputs` (required or with a default) and steps into which they are substituted. The method `call` rejects unknown and missing required parameters. Then the log for a workflow and a composite action is compared and at the end a moved version tag is modeled. The script `reuse.py` uses only the standard library (Python 3.13):

```python
from dataclasses import dataclass, field

@dataclass
class Reusable:
    """A model of a reusable workflow: declared inputs, then steps that use them."""
    inputs: dict                      # name -> {"required": bool, "default": ...}
    steps: list = field(default_factory=list)

    def call(self, **given):
        unknown = set(given) - set(self.inputs)
        if unknown:
            raise ValueError(f"unexpected inputs: {sorted(unknown)}")
        resolved = {}
        for name, spec in self.inputs.items():
            if name in given:
                resolved[name] = given[name]
            elif spec.get("required"):
                raise ValueError(f"missing required input: {name}")
            else:
                resolved[name] = spec.get("default")
        return [step.format(**resolved) for step in self.steps]

ci = Reusable(
    inputs={"python": {"required": True}, "coverage": {"default": 80}},
    steps=["setup python {python}", "pytest --cov-fail-under={coverage}"],
)
print("repo A:", ci.call(python="3.13"))
print("repo B:", ci.call(python="3.12", coverage=90))
for bad in ({}, {"python": "3.13", "typo": 1}):
    try: ci.call(**bad)
    except ValueError as e: print("rejected:", e)

# Granularity in the log: workflow steps are visible one by one, a composite action is one step.
def log_as_workflow(steps): return [f"step: {s}" for s in steps]
def log_as_composite(name, steps): return [f"step: {name}"]
print("workflow log :", log_as_workflow(ci.call(python="3.13")))
print("composite log:", log_as_composite("ci-action", ci.call(python="3.13")))

# Versions: a moving tag changes what callers run; a commit SHA does not.
registry = {"v1": "steps-v1", "sha-3f2a": "steps-v1"}
print("before:", registry["v1"], registry["sha-3f2a"])
registry["v1"] = "steps-v2-with-a-bug"          # the tag was moved by the author
print("after tag moved:", registry["v1"], "|", registry["sha-3f2a"])
```

```text
repo A: ['setup python 3.13', 'pytest --cov-fail-under=80']
repo B: ['setup python 3.12', 'pytest --cov-fail-under=90']
rejected: missing required input: python
rejected: unexpected inputs: ['typo']
workflow log : ['step: setup python 3.13', 'step: pytest --cov-fail-under=80']
composite log: ['step: ci-action']
before: steps-v1 steps-v1
after tag moved: steps-v2-with-a-bug | steps-v1
```

### Walkthrough

- Parameters: repository A passed only the required `python` and `coverage` took the default `80`; repository B overrode both. The missing `python` and the extra `typo` were rejected at once — real GitHub validates inputs the same way and the error is visible before the steps run.
- The log: in a reusable workflow each step is visible separately (two lines) and in a composite action there is one step `ci-action` inside of which steps are not expanded. A detailed log is more convenient for debugging; a composite action is more compact but hides details.
- Versions: after the tag `v1` was moved to a new edition all callers that use it got code with a bug (`steps-v2-with-a-bug`) while the one pinned to a commit hash remained the same. Pinning by hash protects from unexpected changes and the price is manual updating.

## When to use what

| Way | Suits | Does not suit, better |
|---|---|---|
| a reusable workflow | a whole process: build, tests, release, secrets are needed | one or two steps: a composite action |
| a composite action | a repeating set of steps inside a job | a process with several jobs and OS |
| copying a file | once, without development | several repositories with shared development |
| a link to the tag `@v1` | a trusted author, convenience of updates | a third-party author and a critical release: a commit hash |

Comparison: in GitLab shared code is connected via `include` and `extends` templates ([module 12](../12-gitlab-ci/basics.en.md)), in Jenkins via shared libraries. Version pinning and the risks of third-party actions are covered in [pipeline security](../14-pipeline-security/basics.en.md).

## Try it yourself

1. Call `ci.call(python="3.13", coverage=0)`. Will the default be substituted?
2. What changes if the tag `v1` is moved to a safe edition?
3. When does the log of a composite action hinder debugging?

<details>
<summary>Answers</summary>

1. No: `0` is a passed value so the step will have `--cov-fail-under=0`. The default is substituted only when the parameter is absent.
2. All callers by the tag will automatically get the fix and those pinned to a hash will not. This is the reverse side of pinning: updating is done manually.
3. When one of the inner steps failed: the log shows only the outer step and details have to be looked for in the expanded output or in the action source.

</details>

## Summary

- A reusable workflow is connected instead of a job and takes input parameters and secrets; a composite action instead of a step.
- Input parameters are declared: required and with a default and extra ones are rejected.
- The version of the called code is pinned: a tag is convenient and a commit hash is reliable.

**Next:** steps called ordinary commands; how to build container images and publish them is in the module [Containers in CI](../08-containers-in-ci/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- Job outputs: [03 · GitHub Actions basics](../03-github-actions-basics/advanced.en.md#the-job-graph-and-outputs)

## Sources

- [GitHub Docs: Reuse workflows](https://docs.github.com/en/actions/how-tos/reuse-automations/reuse-workflows)
- [GitHub Docs: Reusing workflow configurations](https://docs.github.com/en/actions/reference/workflows-and-actions/reusing-workflow-configurations)
- [GitHub Docs: Metadata syntax for GitHub Actions](https://docs.github.com/en/actions/reference/workflows-and-actions/metadata-syntax)
