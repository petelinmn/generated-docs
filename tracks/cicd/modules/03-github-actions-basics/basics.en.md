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
updated: 2026-12-04
---

# GitHub Actions basics: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [01 · What is CI/CD](../01-what-is-cicd/basics.en.md). The workflows were checked with actionlint 1.7.12 and run locally with act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). The output shows act log lines (`[Workflow/job] | …`): on GitHub the log looks different, but the same steps run. Long paths are shortened to `…`.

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

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [02 · Git for CI/CD](../02-git-workflows/overview.en.md)

## Sources

- [GitHub Docs: Workflow syntax](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax)
- [GitHub Docs: Events that trigger workflows](https://docs.github.com/en/actions/reference/workflows-and-actions/events-that-trigger-workflows)
- [GitHub Docs: GitHub-hosted runners](https://docs.github.com/en/actions/reference/runners/github-hosted-runners)
- [GitHub Docs: Billing for GitHub Actions](https://docs.github.com/en/billing/concepts/product-billing/github-actions)
