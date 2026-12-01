---
title: "SSMS"
lang: en
track: mssql
kind: library
doc: overview
slug: ssms
part: 1
levels: [1, 2, 3, 4]
tags: [mssql,ssms,administration,execution-plan]
versions: "SSMS 22"
status: draft
updated: 2026-12-01
---

# SSMS

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The graphical environment for administering and developing SQL Server.

## Key ideas

- Object Explorer and the query editor.
- Execution plans.
- The Script button.

## Minimal example

```sql
SELECT name FROM sys.databases;
```

## When to use and when not

- ✅ Exploration and administration.
- ❌ Repeatable deployments with a mouse.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | connecting |
| [2. Advanced](advanced.en.md) | plans and administration |
| [3. Expert](expert.en.md) | gotchas |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5–6. Code and tests | `/learn mssql ssms level 6` |

## Related materials

- Alongside: [sqlcmd](../sqlcmd/overview.en.md)
- Next: [plans](../../modules/09-performance-plans/overview.en.md)
