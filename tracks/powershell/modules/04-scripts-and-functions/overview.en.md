---
title: "Scripts and functions"
lang: en
track: powershell
kind: module
doc: overview
slug: 04-scripts-and-functions
part: 1
levels: [1, 2, 3, 4]
tags: [powershell, functions, parameters, validation, scope]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Scripts and functions

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A function with `param` and attributes behaves like a cmdlet: validates input and accepts the pipeline.

## Key ideas

- Validation is declared with attributes.
- `begin`/`process`/`end` handle the pipeline.
- Everything not captured goes to output.
- Assignment in a function creates a local variable.

## Minimal example

```powershell
function Get-Total {
  param([Parameter(Mandatory)][int]$Qty)
  $Qty * 2
}
```

## When you need it

- ✅ Reusable code.
- ❌ A one-off console line.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | param, validation, pipeline input, function output, scopes |
| [2. Advanced](advanced.en.md) | comment-based help, splatting |
| [3. Expert](expert.en.md) | CmdletBinding, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn powershell 04-scripts-and-functions level 5` |
| 6. Tests | not generated yet — `/learn powershell 04-scripts-and-functions level 6` |

## Related materials

- Before: [03](../03-language/overview.en.md)
- Next: [05 · Errors](../05-errors-and-debugging/overview.en.md)
