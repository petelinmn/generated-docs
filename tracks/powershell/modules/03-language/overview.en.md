---
title: "The language"
lang: en
track: powershell
kind: module
doc: overview
slug: 03-language
part: 1
levels: [1, 2, 3, 4]
tags: [powershell, variables, types, collections, strings, operators]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# The language

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The language is dynamically typed over .NET; surprises come from type conversion and collections.

## Key ideas

- Double quotes interpolate, single quotes do not.
- The left operand's type drives the operation.
- Comparisons ignore case by default.
- A one-element array is unrolled.

## Minimal example

```powershell
$stock = @{ Sencha = 12 }
"Sencha: $($stock['Sencha'])"
```

## When you need it

- ✅ Automation scripts.
- ❌ Computation needing strict typing.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | variables, strings, types, collections, operators, branching |
| [2. Advanced](advanced.en.md) | casting, StringBuilder, lists |
| [3. Expert](expert.en.md) | array unrolling, decimal, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn powershell 03-language level 5` |
| 6. Tests | not generated yet — `/learn powershell 03-language level 6` |

## Related materials

- Before: [02](../02-pipeline-and-objects/overview.en.md)
- Next: [04 · Scripts and functions](../04-scripts-and-functions/overview.en.md)
