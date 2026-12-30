---
title: "Pipeline and objects: advanced"
lang: en
track: powershell
kind: module
doc: advanced
slug: 02-pipeline-and-objects
part: 1
tags: [powershell, pipeline, objects, where-object, select-object]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Pipeline and objects: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Three ways to iterate

| Way | Feature |
|---|---|
| `ForEach-Object` | streaming, `-Begin`/`-Process`/`-End` |
| `foreach` | faster, the collection in memory |
| `.ForEach()` | a collection method |

## ExpandProperty

`Select-Object Name` gives an object, `-ExpandProperty Name` the value itself.

## Own objects

`[pscustomobject]@{ … }` is the main way to return a structured result.

## Common mistakes

- ❌ `$result += $item` in a loop over thousands: the array is copied each time.

## Related materials

- [C#](../../../csharp/overview.en.md)

## Sources

- [ForEach-Object](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/foreach-object)
- [Select-Object](https://learn.microsoft.com/powershell/module/microsoft.powershell.utility/select-object)
