---
title: "CI for a Python project"
lang: en
track: cicd
kind: recipe
doc: overview
slug: ci-for-python-app
part: 2
levels: [1, 2, 3, 4]
tags: [cicd, github-actions, python, uv, pytest, ruff]
versions: "uv 0.13.13, Python 3.15 and 3.14, actionlint 1.7.12"
status: draft
updated: 2026-12-07
---

# CI for a Python project

🌐 [Русский](overview.ru.md) · **English**

> A pipeline for a uv-based Python project: a reproducible environment, linting, types, tests with coverage on several Python versions.

## In short

The whole environment is described by `pyproject.toml` and `uv.lock`, so CI and the developer run the same commands. The commands below ran on a small project with uv 0.13.13 and the workflows passed actionlint; they were not run on GitHub.

## Key ideas

- `uv sync --locked` fails when the lock file is outdated.
- Development tools go into the `dev` group, not into package dependencies.
- Linting and types are a fast separate job.
- A matrix checks every supported Python version.
- Publishing without a long-lived token goes through OIDC.

## Minimal example

```bash
uv sync --locked
uv run ruff check
uv run pytest
```

## When to use and when not

| Situation | Solution |
|---|---|
| A uv project | this workflow |
| A pip and requirements project | `actions/setup-python` with `cache: pip` |
| A database is needed | a service container |
| An application image is needed | image to GHCR |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | a minimal workflow with uv and pytest |
| [2. Advanced theory](advanced.en.md) | lock file, ruff, types, coverage, reports, version matrix |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cicd ci-for-python-app level 5` |
| 6. Tests | not created yet — `/learn cicd ci-for-python-app level 6` |

## Related materials

- [04 · Build and test](../../modules/04-build-and-test/overview.en.md)
- [09 · Quality gates](../../modules/09-quality-gates/overview.en.md)
- [Python packaging and uv](../../../python/modules/16-packaging/overview.en.md)
- [pytest](../../../python/modules/12-testing-pytest/overview.en.md)
- [pre-commit](../../tools/pre-commit/overview.en.md)
