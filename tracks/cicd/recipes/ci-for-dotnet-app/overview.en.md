---
title: "CI for a .NET application"
lang: en
track: cicd
kind: recipe
doc: overview
slug: ci-for-dotnet-app
part: 2
levels: [1, 2, 3, 4]
tags: [cicd, github-actions, dotnet, testing, code-coverage, nuget]
versions: ".NET SDK 11.0.100, xunit.v3 4.0.3, actionlint 1.7.12"
status: draft
updated: 2026-12-07
---

# CI for a .NET application

🌐 [Русский](overview.ru.md) · **English**

> A pipeline for a .NET solution: reproducible restore, build, tests with a report and coverage, package publishing.

## In short

The recipe grows from four commands to a team-ready pipeline: lock files, format checking, warnings as errors, test artifacts and a coverage threshold. The `dotnet` commands ran on a small solution with SDK 11.0.100 and the workflows passed actionlint; the workflows themselves were not run on GitHub.

## Key ideas

- CI runs the same commands as a developer.
- `restore` → `build --no-restore` → `test --no-build`: each job is done once.
- A lock file stops dependencies from changing silently.
- Test results are kept even when tests fail.
- Publishing is a separate workflow with separate permissions.

## Minimal example

```bash
dotnet restore --locked-mode
dotnet build -c Release --no-restore
dotnet test -c Release --no-build
```

## When to use and when not

| Situation | Solution |
|---|---|
| One service or library | this workflow |
| Many repositories | a reusable workflow |
| Tests that need a database | service containers or Testcontainers |
| Deployment after the build | image to GHCR and rollout |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | a minimal workflow: restore, build, test |
| [2. Advanced theory](advanced.en.md) | lock files, format, warnings, reports, coverage, caching |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cicd ci-for-dotnet-app level 5` |
| 6. Tests | not created yet — `/learn cicd ci-for-dotnet-app level 6` |

## Related materials

- [04 · Build and test](../../modules/04-build-and-test/overview.en.md)
- [07 · Reusable workflows](../../modules/07-reusable-workflows-and-actions/overview.en.md)
- [09 · Quality gates](../../modules/09-quality-gates/overview.en.md)
- [Unit testing in C#](../../../csharp/modules/16-testing-unit/overview.en.md)
- [actionlint](../../tools/actionlint/overview.en.md)
