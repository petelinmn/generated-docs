---
title: "Refactoring and import"
lang: en
track: terraform
kind: module
doc: overview
slug: 07-refactoring-and-import
part: 2
levels: [1, 2, 3, 4]
tags: [terraform, refactoring, import, moved, removed, drift]
versions: "Terraform 1.17"
status: draft
updated: 2027-01-02
---

# Refactoring and import

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Code structure can be changed without touching real objects: that is what `moved`, `removed` and `import` are for.

## Key ideas

- Renaming without `moved` is deletion and creation.
- `removed` stops managing without deleting.
- `import` takes the existing under management.
- The goal of refactoring is a plan that changes no objects.

## Minimal example

```hcl
moved {
  from = terraform_data.web
  to   = terraform_data.frontend
}
```

## When you need it

- ✅ Tidying code and adopting manual resources.
- ❌ Changing objects themselves disguised as refactoring.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | moved, removed, import |
| [2. Advanced](advanced.en.md) | generating configuration, moving between modules |
| [3. Expert](expert.en.md) | drift, splitting state, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn terraform 07-refactoring-and-import level 5` |
| 6. Tests | not generated yet — `/learn terraform 07-refactoring-and-import level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- Before: [04 · State](../04-state/overview.en.md), [05 · Modules](../05-modules/overview.en.md)
- Next: [08 · Testing and policy](../08-testing-and-policy/overview.en.md)
