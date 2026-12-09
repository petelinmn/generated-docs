---
title: "Packaging and publishing"
lang: en
track: python
kind: module
doc: overview
slug: 16-packaging
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [packaging,pyproject,wheel,uv,dependencies,pypi,semver]
versions: "Python 3.12+, uv 0.13 (examples: Python 3.15)"
status: draft
updated: 2026-12-09
---

# Packaging and publishing

🌐 [Русский](overview.ru.md) · **English**

> How to turn Python code into an installable package: `pyproject.toml`, building a wheel and an sdist, dependencies, versions and publishing — using uv as the example.

## In short

A **package** (distribution) is an archive installed with `pip install` or `uv add`. It is described by `pyproject.toml`: the name, version, dependencies, entry points and the build backend. A build produces a **wheel** (a ready-to-install archive) and an **sdist** (the sources). A lock file pins exact versions for a reproducible environment, and publishing uploads the archives to PyPI.

## Key ideas

- Project metadata goes in the `[project]` table (PEP 621), the backend in `[build-system]`.
- `uv build` → `dist/*.whl` and `dist/*.tar.gz`.
- `[project.scripts]` creates console commands.
- Dependency ranges go in `dependencies`, exact versions in `uv.lock`.
- Extras are for users, dependency groups are for development.
- A version on PyPI is immutable.

## Minimal example

```toml
[project]
name = "greet"
version = "0.1.0"
description = "Add your description here"
readme = "README.md"
requires-python = ">=3.15"
dependencies = []

[project.scripts]
greet = "greet:main"

[build-system]
requires = ["uv_build>=0.13.12,<0.14.0"]
build-backend = "uv_build"
```

```console
$ uv build
Building source distribution...
Building wheel from source distribution...
Successfully built dist\greet-0.1.0.tar.gz
Successfully built dist\greet-0.1.0-py3-none-any.whl
```

## When to use and when not

| Situation | What is needed |
|---|---|
| A library for other projects | a package with `pyproject.toml`, published to PyPI or an internal index |
| An application or a service | `pyproject.toml` + `uv.lock`; publishing is optional — often it is a Docker image |
| A one-off script with dependencies | metadata inside the script (PEP 723) |
| Code inside one repository | modules and packages are enough ([04](../04-modules-and-packages/overview.en.md)) |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | `pyproject.toml`, wheel and sdist, building with uv, installing and entry points, the package version |
| [2. Advanced theory](advanced.en.md) | version specifiers, extras and dependency groups, the lock file, package data, versioning, publishing |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | examples and [exercise solutions](code/solutions/) |
| [6. Tests](code/tests/) | `uv run pytest` checks |

## Related materials

- Before: [04 · Modules and packages](../04-modules-and-packages/overview.en.md), [01 · Environment](../01-environment/overview.en.md)
- Next: [17 · Data model and internals](../17-data-model-internals/overview.en.md)
- Analogues: [C#: NuGet and assemblies](../../../csharp/modules/01-dotnet-platform/overview.en.md), [JavaScript: modules](../../../javascript/modules/09-modules/overview.en.md)
- [Go packages and modules](../../../golang/modules/06-packages-and-modules/overview.en.md)
