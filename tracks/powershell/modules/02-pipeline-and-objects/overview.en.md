---
title: "Pipeline and objects"
lang: en
track: powershell
kind: module
doc: overview
slug: 02-pipeline-and-objects
part: 1
levels: [1, 2, 3, 4]
tags: [powershell, pipeline, objects, where-object, select-object]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Pipeline and objects

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Objects with properties flow down the pipeline: no text parsing is needed.

## Key ideas

- `Where-Object` filters, `Select-Object` shapes.
- Objects pass one at a time.
- `Format-*` only at the very end.
- `Get-Member` shows what is inside.

## Minimal example

```powershell
$orders | Where-Object Status -eq 'Paid' | Sort-Object Qty
```

## When you need it

- ✅ Filtering and transforming command data.
- ❌ Millions of rows: slow, use a database or a dedicated tool.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | filtering, selecting, sorting, grouping, streaming |
| [2. Advanced](advanced.en.md) | calculated properties, formatting |
| [3. Expert](expert.en.md) | enumeration, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn powershell 02-pipeline-and-objects level 5` |
| 6. Tests | not generated yet — `/learn powershell 02-pipeline-and-objects level 6` |

## Related materials

- Before: [01](../01-powershell-basics/overview.en.md)
- Next: [03 · Language](../03-language/overview.en.md)
- [LINQ in C#](../../../csharp/overview.en.md), [SQL](../../../sql/overview.en.md)
