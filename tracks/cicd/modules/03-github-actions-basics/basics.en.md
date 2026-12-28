---
title: "GitHub Actions basics: basics"
lang: en
track: cicd
kind: module
doc: basics
slug: 03-github-actions-basics
part: 1
tags: [github-actions,workflow,runner,ci,yaml,github-token]
versions: "GitHub Actions (actions/checkout@v7, setup-python@v7), act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# GitHub Actions basics: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on [01 · What is CI/CD](../01-what-is-cicd/basics.en.md). The workflows were checked with actionlint 1.7.12 and run locally with act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). The output shows act log lines (`[Workflow/job] | …`): on GitHub the log looks different, but the same steps run. Long paths are shortened to `…`.

## What this module is about

The idea of a pipeline from [module 01](../01-what-is-cicd/basics.en.md) is written in GitHub Actions as a file in `.github/workflows/`: an event starts a workflow, it consists of jobs, jobs of steps and steps are executed by a runner. The module explains this structure, events and their filters, dependencies between jobs and ready-made actions; the through scenario models the choice of a workflow by an event and the order of jobs in Python to see the logic without running on GitHub. It builds on [module 02](../02-git-workflows/basics.en.md): the events `push`, `pull_request` and tags come from the repository and filters by branches depend on the branching scheme.

By the end of the module the reader can:

- read a workflow file and name its parts;
- set events with filters by branches and paths;
- link jobs with the dependency `needs`;
- explain why independent jobs run in parallel.

## Where workflows live

- Files `.github/workflows/*.yml` (or `.yaml`) in the repository; each file is a separate workflow.
- GitHub reads the workflow from the commit where the event happened. A manual run (`workflow_dispatch`) and a schedule (`schedule`) work only when the file is in the default branch.
- Results are on the repository's **Actions** tab and as checks on the commit and PR.

## Workflow structure

```yaml
name: Hello
on:
  push:
    branches: [main]
  workflow_dispatch:
    inputs:
      who:
        description: Who to greet
        type: string
        default: world
jobs:
  greet:
    runs-on: ubuntu-latest
    steps:
      - name: Greet
        env:
          WHO: ${{ inputs.who }}
        run: echo "Hello, ${WHO:-push}!"
      - name: Show context
        run: |
          echo "event=$GITHUB_EVENT_NAME ref=$GITHUB_REF_NAME"
          echo "os=$RUNNER_OS ci=$CI"
```

| Key | Meaning |
|---|---|
| `name` | the workflow name in the UI |
| `on` | trigger events and their filters |
| `jobs.<id>` | a job; `greet` is its identifier |
| `runs-on` | the runner label |
| `steps` | steps in order; `name` is the label in the log |
| `env` | environment variables of a step, job or workflow |
| `${{ … }}` | an expression, evaluated before the step runs |

```console
$ act push -W .github/workflows/hello.yml
[Hello/greet]   | Hello, push!
[Hello/greet]   ✅  Success - Main Greet
[Hello/greet]   | event=push ref=main
[Hello/greet]   | os=Linux ci=true
[Hello/greet]   ✅  Success - Main Show context
[Hello/greet] 🏁  Job succeeded
$ act workflow_dispatch -W .github/workflows/hello.yml --input who=Ann
[Hello/greet]   | Hello, Ann!
[Hello/greet]   | event=workflow_dispatch ref=main
[Hello/greet]   | os=Linux ci=true
[Hello/greet] 🏁  Job succeeded
```

The value of `inputs.who` is passed to the step through `env` rather than substituted straight into the script: this is safer (details in [14 · Pipeline security](../14-pipeline-security/overview.en.md)).

## Events

| Event | When | Common filters |
|---|---|---|
| `push` | a push to a branch or tag | `branches`, `tags`, `paths` |
| `pull_request` | PR activity: by default `opened`, `synchronize`, `reopened` | `branches` (targets), `paths`, `types` |
| `workflow_dispatch` | a manual run from the UI, CLI or API | `inputs` |
| `schedule` | on cron in UTC (a `timezone` can be set), no more often than every 5 minutes | — |
| `release`, `issues`, `workflow_run`, … | other GitHub events | `types` |

```yaml
on:
  push:
    branches: [main]
    paths: ["src/**", "tests/**"]
  schedule:
    - cron: "0 3 * * 1-5"   # 03:00 UTC on weekdays
```

## Jobs, steps and runners

- A workflow's jobs run **in parallel** by default, each on its own clean machine.
- The steps of one job run **in order** on one machine and share the working folder `$GITHUB_WORKSPACE`.
- The runner is chosen with the `runs-on` label:

| Label | What it is |
|---|---|
| `ubuntu-latest` | the latest stable Ubuntu image (currently 24.04) |
| `ubuntu-24.04`, `ubuntu-22.04`, `ubuntu-26.04` | a specific Ubuntu x64 version |
| `ubuntu-24.04-arm` | Ubuntu on arm64 |
| `windows-latest`, `macos-latest` | Windows and macOS |
| `ubuntu-slim` | a lightweight 1 vCPU runner (job limit — 15 minutes) |
| `self-hosted` and custom labels | your own machines |

For public repositories GitHub's standard runners are free with no minute limit.

## Ready-made actions

`uses: owner/repo@version` plugs in a ready-made action:

| Action | Purpose |
|---|---|
| `actions/checkout@v7` | get the repository code |
| `actions/setup-python@v7`, `setup-node@v7`, `setup-dotnet@v6` | install the needed language version |
| `actions/cache@v6` | dependency cache between runs |
| `actions/upload-artifact@v7`, `download-artifact@v8` | artifacts between jobs and for download |

Parameters are passed with `with:`. Without `checkout` the working folder is empty — the repository code is not there.

## Logs and status

- Each step is an expandable log block; a failed step is highlighted.
- The job result is published as a **check** on the commit and PR — required checks refer to it ([02 · Git for CI/CD](../02-git-workflows/advanced.en.md#branch-protection)).
- A failed run can be re-run completely or only its failed jobs.

## Common beginner mistakes

- ❌ Forgetting `actions/checkout` → ✅ the first step of almost any job.
- ❌ Expecting a file from job A to appear in job B → ✅ artifacts or `outputs`.
- ❌ Putting a workflow outside `.github/workflows/` → ✅ GitHub simply will not see it.
- ❌ `workflow_dispatch` in a feature branch and no button → ✅ the file must be in the default branch.
- ❌ YAML indentation errors → ✅ actionlint before committing.

## An analogy: a delivery service dispatch

A dispatcher reacts to a call (an event), chooses a suitable scenario (a workflow), hands work to crews (jobs) and they do it by items (steps) on their vehicles (runners). Crews that do not depend on each other work simultaneously and the crew "delivery" leaves only after "packing" and "checking".

```mermaid
flowchart LR
  E[event: push to main] --> W[workflow]
  W --> T[job test]
  W --> L[job lint]
  T --> D[job deploy]
  L --> D
```

## A scenario: choosing a workflow and the order of jobs

A workflow is represented by a dictionary repeating the structure of YAML: the block `on` with events and filters, the jobs `test`, `lint` and `deploy` with dependencies `needs`. The function `triggers` checks whether an event starts the workflow; `run` executes jobs in layers in the order of dependencies and skips dependents after a failure. Path filtering via `fnmatch` is simplified: real GitHub patterns are described in the syntax documentation. The script `engine.py` uses only the standard library (Python 3.13):

```python
from fnmatch import fnmatch
from graphlib import TopologicalSorter

# A workflow as data, mirroring the YAML structure of a real file.
workflow = {
    "on": {"push": {"branches": ["main"], "paths": ["src/*", "tests/*"]},
           "pull_request": {"branches": ["main"]}},
    "jobs": {
        "test":   {"needs": [], "steps": [("checkout", True), ("pytest", True)]},
        "lint":   {"needs": [], "steps": [("checkout", True), ("ruff", True)]},
        "deploy": {"needs": ["test", "lint"], "steps": [("publish", True)]},
    },
}

def triggers(wf, event, branch, changed):
    """Does this event start the workflow? (fnmatch is a simplification of GitHub globs)"""
    rule = wf["on"].get(event)
    if rule is None:
        return False
    if branch not in rule.get("branches", [branch]):
        return False
    paths = rule.get("paths")
    return paths is None or any(fnmatch(f, p) for f in changed for p in paths)

def run(wf, failing=()):
    """Run jobs in dependency order; a failed step skips the rest, dependents are skipped."""
    deps = {name: set(job["needs"]) for name, job in wf["jobs"].items()}
    ts = TopologicalSorter(deps); ts.prepare()
    result = {}
    while ts.is_active():
        layer = sorted(ts.get_ready())            # these jobs may run in parallel
        print("  layer:", layer)
        for name in layer:
            if any(result[d] != "success" for d in deps[name]):
                result[name] = "skipped"
            else:
                result[name] = "success"
                for step, _ in wf["jobs"][name]["steps"]:
                    if step in failing:
                        result[name] = "failure"
                        break
            ts.done(name)
    return result

print("push src:", triggers(workflow, "push", "main", ["src/app.py"]))
print("push docs only:", triggers(workflow, "push", "main", ["README.md"]))
print("push other branch:", triggers(workflow, "push", "dev", ["src/app.py"]))
print("PR to main:", triggers(workflow, "pull_request", "main", ["README.md"]))
print("green:", run(workflow))
print("red:", run(workflow, failing={"pytest"}))
```

```text
push src: True
push docs only: False
push other branch: False
PR to main: True
  layer: ['lint', 'test']
  layer: ['deploy']
green: {'lint': 'success', 'test': 'success', 'deploy': 'success'}
  layer: ['lint', 'test']
  layer: ['deploy']
red: {'lint': 'success', 'test': 'failure', 'deploy': 'skipped'}
```

### Walkthrough

- Events: a `push` to `main` changing `src/app.py` starts the workflow (`True`) while only `README.md` does not match the `paths` filter (`False`), just like a `push` to the branch `dev`. `pull_request` has no path filter so a README change in a PR still starts the checks (`PR to main: True`).
- Layers: `lint` and `test` do not depend on each other and fell into one layer (`layer: ['lint', 'test']`) — on GitHub they run in parallel on different runners; `deploy` waits for both. This speeds up the pipeline: the time of a layer equals the longest job.
- Failure: when the step `pytest` fails the job `test` gets `failure` and `deploy` gets `skipped`. Without green dependencies publishing does not begin.

## When to use what

| Decision | Suits | Does not suit, better |
|---|---|---|
| several jobs | independent checks, different OS | steps depend heavily on shared files: one job |
| `needs` | publishing after checks | independent checks: in parallel |
| a `paths` filter | a monorepo, documentation separately | a required PR check: the filter may skip it |
| a ready action (`uses`) | a typical operation: checkout, cache | a trivial command: `run` is simpler |

Comparison: GitLab CI/CD builds the same graph through `stages` and `needs` ([module 12](../12-gitlab-ci/basics.en.md)); Jenkins describes it in a `Jenkinsfile`. All systems divide work into independent units and an order of dependencies. An example of a real file and its checking for errors are in the sections below and in [module 04](../04-build-and-test/basics.en.md).

## Try it yourself

1. Change `deploy` so that it depends only on `test` and cause a failure in the step `ruff`. What happens to `deploy`?
2. Call `triggers` for the event `workflow_dispatch` which is not in `on`. What is returned?
3. Why should a required PR check not be limited with a `paths` filter?

<details>
<summary>Answers</summary>

1. `deploy` will run (`success`) although `lint` failed: a dependency describes what the pipeline checks. All jobs the release depends on must be listed in `needs`.
2. `False`: a workflow is started only by events from the block `on`. A manual run requires adding `workflow_dispatch`.
3. If the filter skips the changes the required check will not start and the PR will stay waiting: GitHub waits for a status that will not come.

</details>

## Summary

- A workflow is a file in `.github/workflows/`; an event starts it, jobs run on runners and steps inside a job in order.
- Filters `branches` and `paths` limit runs.
- `needs` sets the order and independent jobs run in parallel.
- A failed step stops a job and dependent jobs are skipped.

**Next:** the structure is clear; how to build and check a real project — dependencies, a version matrix, a cache — is in the module [Build and test](../04-build-and-test/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [02 · Git for CI/CD](../02-git-workflows/overview.en.md)

## Sources

- [GitHub Docs: Workflow syntax](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax)
- [GitHub Docs: Events that trigger workflows](https://docs.github.com/en/actions/reference/workflows-and-actions/events-that-trigger-workflows)
- [GitHub Docs: GitHub-hosted runners](https://docs.github.com/en/actions/reference/runners/github-hosted-runners)
- [GitHub Docs: Billing for GitHub Actions](https://docs.github.com/en/billing/concepts/product-billing/github-actions)
