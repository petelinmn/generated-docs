---
title: "GitHub Actions basics"
lang: en
track: cicd
kind: module
doc: overview
slug: 03-github-actions-basics
part: 1
levels: [1, 2, 3, 4]
tags: [github-actions,workflow,runner,ci,yaml,github-token]
versions: "GitHub Actions (actions/checkout@v7, setup-python@v7), act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# GitHub Actions basics

🌐 [Русский](overview.ru.md) · **English**

> GitHub Actions is the CI/CD system built into GitHub: YAML workflows run on repository events on GitHub's runners or your own machines.

## In short

A **workflow** is a YAML file in `.github/workflows/`. The `on` key sets the **events** (push, pull request, schedule, manual run), `jobs` are **jobs** that run in parallel by default on separate **runners**. A job consists of **steps**: ready-made **actions** (`uses:`) and shell commands (`run:`).

## Key ideas

- The workflow is taken from the commit where the event happened: change the YAML — the pipeline changes.
- Jobs are parallel; order is set by `needs`, data between jobs — `outputs` and artifacts.
- Every job is a clean machine: files do not move between jobs by themselves.
- A step fails on a non-zero exit code; after that only steps with `if: failure()` or `always()` run.
- Data between steps — through the `GITHUB_OUTPUT`, `GITHUB_ENV`, `GITHUB_PATH` files.
- The default shell on Linux is `bash -e` **without** `pipefail`.

## Minimal example

```yaml
name: CI
on:
  push:
    branches: [main]
  pull_request:
jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - uses: actions/setup-python@v7
        with:
          python-version: "3.13"
      - run: python -m unittest -v
```

Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Situation | GitHub Actions |
|---|---|
| Code on GitHub, CI/CD needed | the natural choice |
| Repository automation: labels, releases, notifications | yes, GitHub events are directly available |
| Code on GitLab or Bitbucket | better the built-in CI of those platforms |
| Long heavy tasks (hours) | own runners or another system: a job is limited to 6 hours |

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | workflows, events, jobs and steps, runners, actions, logs |
| [2. Advanced theory](advanced.en.md) | the job graph, outputs, environment files, workflow commands, conditions, the shell |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cicd 03-github-actions-basics level 5` |
| 6. Tests | not created yet — `/learn cicd 03-github-actions-basics level 6` |

## Related materials

- Before: [01 · What is CI/CD](../01-what-is-cicd/overview.en.md), [02 · Git for CI/CD](../02-git-workflows/overview.en.md)
- Publishing images: [Docker: registries and CI](../../../docker/modules/11-registries-and-ci/overview.en.md)
- Step shell: [Linux: Bash scripting](../../../linux/modules/09-bash-scripting/overview.en.md)
- Next: [04 · Build and test in CI](../04-build-and-test/overview.en.md), [05 · Workflow syntax](../05-workflow-syntax/overview.en.md), [06 · Secrets and environments](../06-secrets-and-environments/overview.en.md)
- The GitLab counterpart: [12 · GitLab CI/CD](../12-gitlab-ci/overview.en.md)
- Your own machines for jobs: [16 · Self-hosted runners](../16-self-hosted-runners/overview.en.md)
- [act](../../tools/act/overview.en.md)
