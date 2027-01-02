---
title: "At scale"
lang: en
track: terraform
kind: module
doc: overview
slug: 10-at-scale
part: 3
levels: [1, 2, 3, 4]
tags: [terraform, state-splitting, performance, provider-upgrades]
versions: "Terraform 1.17"
status: draft
updated: 2027-01-02
---

# At scale

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The more resources in one state, the slower the plan and the wider the effect of a mistake. A configuration is split by life cycles and owners.

## Key ideas

- One state is one blast radius.
- Split by rate of change and teams.
- `-target` is an emergency tool.
- Provider versions are upgraded deliberately.

## Minimal example

```bash
terraform plan -replace=terraform_data.reports
```

## When you need it

- ✅ A plan takes long, several teams get in each other's way.
- ❌ Splitting a project of ten resources.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | a slow plan, -target and -replace, splitting state |
| [2. Advanced](advanced.en.md) | links between parts, provider upgrades |
| [3. Expert](expert.en.md) | performance, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn terraform 10-at-scale level 5` |
| 6. Tests | not generated yet — `/learn terraform 10-at-scale level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- Before: [06 · Environments](../06-environments/overview.en.md), [07 · Refactoring](../07-refactoring-and-import/overview.en.md)
- Next: [11 · Alternatives](../11-alternatives/overview.en.md)
