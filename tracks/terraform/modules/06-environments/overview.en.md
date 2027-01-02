---
title: "Environments"
lang: en
track: terraform
kind: module
doc: overview
slug: 06-environments
part: 2
levels: [1, 2, 3, 4]
tags: [terraform, environments, workspaces, state-isolation]
versions: "Terraform 1.17"
status: draft
updated: 2027-01-02
---

# Environments

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Environments are separate copies of infrastructure with separate state. They are told apart by workspaces or directories.

## Key ideas

- Every environment has its own state.
- Workspaces split state, not access or code.
- A separate directory is often chosen for prod.

## Minimal example

```bash
terraform workspace new prod
```

## When you need it

- ✅ Several copies of one infrastructure.
- ❌ Differently composed systems disguised as environments.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | workspaces and separate directories |
| [2. Advanced](advanced.en.md) | tfvars, access isolation |
| [3. Expert](expert.en.md) | repository structures, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn terraform 06-environments level 5` |
| 6. Tests | not generated yet — `/learn terraform 06-environments level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- Before: [04 · State](../04-state/overview.en.md)
- Next: [07 · Refactoring](../07-refactoring-and-import/overview.en.md)
