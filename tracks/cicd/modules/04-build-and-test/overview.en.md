---
title: "Build and test in CI"
lang: en
track: cicd
kind: module
doc: overview
slug: 04-build-and-test
part: 1
levels: [1, 2, 3, 4]
tags: [ci,github-actions,matrix,caching,artifacts,test-reports,pytest]
versions: "GitHub Actions (setup-python@v7, cache@v6, upload-artifact@v7, download-artifact@v8), Python 3.12–3.14, pytest 9.2, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# Build and test in CI

🌐 [Русский](overview.ru.md) · **English**

> How to turn "works on my machine" into a check on every commit: setting up the environment, tests on several versions, a dependency cache and reports that stay after the run.

## In short

A typical CI job: get the code, install the needed language version, install dependencies, run linters and tests, save reports. A **matrix** (`strategy.matrix`) runs the same job on several versions or OSes. A **cache** speeds up dependency installation between runs, **artifacts** keep a run's results: reports, builds, logs.

## Key ideas

- CI steps are the same as locally, only on a clean machine: everything needed is installed explicitly.
- A matrix is one job over many combinations; `include` adds values and combinations, `exclude` removes them.
- `fail-fast` defaults to `true` — it cancels the other matrix jobs at the first failure.
- A cache lives by key; a key from the lock-file hash creates a new entry when dependencies change.
- A cache is a speed-up without guarantees, an artifact is a run's result.
- Reports are uploaded with `if: always()`: they are needed most when the tests failed.

## Minimal example

```yaml
name: Build and test
on:
  push:
    branches: [main]
  pull_request:
defaults:
  run:
    shell: bash
jobs:
  test:
    runs-on: ubuntu-latest
    timeout-minutes: 15
    strategy:
      fail-fast: false
      matrix:
        python: ["3.12", "3.13"]
        include:
          - python: "3.13"
            coverage: true
    steps:
      - uses: actions/checkout@v7
      - uses: actions/setup-python@v7
        with:
          python-version: ${{ matrix.python }}
          cache: pip
          cache-dependency-path: requirements-dev.txt
      - run: pip install -r requirements-dev.txt
      - run: pytest -q --junitxml=report-${{ matrix.python }}.xml
      - if: matrix.coverage
        run: pytest -q --cov=price --cov-report=term
      - if: always()
        uses: actions/upload-artifact@v7
        with:
          name: report-${{ matrix.python }}
          path: report-${{ matrix.python }}.xml
          retention-days: 7
```

Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Situation | What to use |
|---|---|
| A library supports several language versions | a version matrix |
| An application runs on one version | one job, no matrix |
| Installing dependencies takes minutes | a cache (`setup-*` with `cache:` or `actions/cache`) |
| A result is needed by a person or the next job | an artifact |
| A short string must be passed between jobs | `outputs`, not an artifact ([03 · GitHub Actions basics](../03-github-actions-basics/advanced.en.md#the-job-graph-and-outputs)) |

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | a typical CI job, project and tests, a version matrix, pip cache, artifacts |
| [2. Advanced theory](advanced.en.md) | include/exclude, fail-fast, actions/cache and restore-keys, artifacts between jobs, test reports |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cicd 04-build-and-test level 5` |
| 6. Tests | not created yet — `/learn cicd 04-build-and-test level 6` |

## Related materials

- Before: [03 · GitHub Actions basics](../03-github-actions-basics/overview.en.md)
- Next: [05 · Workflow syntax](../05-workflow-syntax/overview.en.md)
- Image layer cache: [Docker: registries and CI](../../../docker/modules/11-registries-and-ci/overview.en.md)
- Next: [17 · Performance and monorepos](../17-performance-and-monorepos/overview.en.md) — the critical path, shards, flaky tests
- [CI for a .NET application](../../recipes/ci-for-dotnet-app/overview.en.md)
- [CI for a Python project](../../recipes/ci-for-python-app/overview.en.md)
