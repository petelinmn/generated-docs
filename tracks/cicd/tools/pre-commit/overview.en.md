---
title: "pre-commit"
lang: en
track: cicd
kind: library
doc: overview
slug: pre-commit
part: 2
levels: [1, 2, 3, 4]
tags: [cicd, pre-commit, git-hooks, linting, quality-gates]
versions: "pre-commit 4.7.0, pre-commit-hooks 6.0.0"
status: draft
updated: 2026-12-07
---

# pre-commit

🌐 [Русский](overview.ru.md) · **English**

> A git hook manager: checks listed in one configuration file run before a commit, on the changed files.

## In short

pre-commit puts one script into `.git/hooks` and takes the set of checks from `.pre-commit-config.yaml`. Each hook source is pinned to a revision and gets an isolated environment. Hooks are local and bypassed with `--no-verify`, so the same checks are repeated in CI. All runs below used pre-commit 4.7.0.

## Key ideas

- The configuration lives in the repository, so checks are shared.
- A normal run looks only at staged files.
- A hook that changed a file counts as failed.
- `rev` pins the version of the checks.
- A local hook is a convenience, not a protection.

## Minimal example

```bash
pip install pre-commit
pre-commit install
pre-commit run --all-files
```

## When to use and when not

| Task | Tool |
|---|---|
| Quick checks before committing | pre-commit |
| Checks mandatory for everyone | CI and branch protection |
| Long-running tests | CI, not a hook |
| Workflow checking | [actionlint](../actionlint/overview.en.md) as a hook or a step |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | configuration, install, run |
| [2. Advanced theory](advanced.en.md) | local hooks, filters, stages, CI |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cicd pre-commit level 5` |
| 6. Tests | not created yet — `/learn cicd pre-commit level 6` |

## Related materials

- [02 · Git workflows](../../modules/02-git-workflows/overview.en.md)
- [09 · Quality gates](../../modules/09-quality-gates/overview.en.md)
- [15 · Supply chain](../../modules/15-supply-chain/overview.en.md)
- [actionlint](../../tools/actionlint/overview.en.md)
- [Linux shell basics](../../../linux/modules/03-shell-basics/overview.en.md)
