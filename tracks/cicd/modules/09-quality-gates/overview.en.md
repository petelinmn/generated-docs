---
title: "Quality gates"
lang: en
track: cicd
kind: module
doc: overview
slug: 09-quality-gates
part: 2
levels: [1, 2, 3, 4]
tags: [ci,quality-gates,linting,code-coverage,sast,codeql,dependabot,dependency-scanning]
versions: "GitHub Actions, ruff 0.17.6, pytest-cov 7.1, codeql-action@v4, dependency-review-action@v5, act 0.2.99"
status: draft
updated: 2026-12-28
---

# Quality gates

🌐 [Русский](overview.ru.md) · **English**

> Automatic checks that keep code with style errors, insufficient coverage, vulnerabilities and outdated dependencies out of the main branch.

## In short

A **quality gate** is a CI check that a PR must pass to be merged. The usual set: a linter and a formatter, tests with a coverage threshold, static application security testing (SAST, for example CodeQL), dependency checks (dependency review, a vulnerability audit) and automatic dependency updates (Dependabot, Renovate). Required checks in branch protection make them blocking.

## Key ideas

- A gate blocks only if its check is required in branch protection.
- The linter, formatter and tests are fast and run on every PR; heavy analyses also run on a schedule.
- A coverage threshold protects against a decrease, it does not prove quality.
- Output in annotation format (`--output-format=github`) shows errors right in the PR diff.
- CodeQL looks for vulnerable data flows; dependency review — vulnerable and license-forbidden dependencies in a PR.
- Dependabot and Renovate open update PRs themselves — including for actions.

## Minimal example

```yaml
name: Quality gates
on:
  push:
    branches: [main]
  pull_request:
permissions:
  contents: read
jobs:
  lint:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - uses: actions/setup-python@v7
        with:
          python-version: "3.13"
      - run: pip install ruff==0.17.6
      - run: ruff check --output-format=github .
      - run: ruff format --check .
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - uses: actions/setup-python@v7
        with:
          python-version: "3.13"
      - run: pip install -r requirements-dev.txt
      - run: pytest -q --cov=price --cov-report=term-missing --cov-fail-under=90
```

Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Check | When |
|---|---|
| A linter, a formatter | always: cheap and ends style debates |
| A coverage threshold | when tests already exist; the threshold is slightly below the current level |
| CodeQL | code in a supported language, especially with user input |
| Dependency review | a public repository or an Advanced Security license |
| Dependabot / Renovate | any project with dependencies |

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | a linter, a formatter, a coverage threshold, required checks |
| [2. Advanced theory](advanced.en.md) | SAST with CodeQL, dependency review in PRs, Dependabot and Renovate |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cicd 09-quality-gates level 5` |
| 6. Tests | not created yet — `/learn cicd 09-quality-gates level 6` |

## Related materials

- Before: [04 · Build and test in CI](../04-build-and-test/overview.en.md), [08 · Containers in CI](../08-containers-in-ci/overview.en.md)
- Required checks: [02 · Git for CI/CD](../02-git-workflows/overview.en.md)
- Image security: [Docker: image optimization and security](../../../docker/modules/08-image-optimization-and-security/overview.en.md)
- Next: [10 · Releases and versioning](../10-releases-and-versioning/overview.en.md)
- [actionlint](../../tools/actionlint/overview.en.md)
- [pre-commit](../../tools/pre-commit/overview.en.md)
- [CI for a .NET application](../../recipes/ci-for-dotnet-app/overview.en.md)
- [CI for a Python project](../../recipes/ci-for-python-app/overview.en.md)
- Application security: [Secure development](../../../application-security/modules/14-secure-sdlc/overview.en.md)
