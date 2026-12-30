---
title: "Files, text and data"
lang: en
track: powershell
kind: module
doc: overview
slug: 06-files-text-and-data
part: 2
levels: [1, 2, 3, 4]
tags: [powershell, csv, json, regex, encoding, rest]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Files, text and data

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

`Import-Csv`, `ConvertFrom-Json` and `Invoke-RestMethod` turn formats into objects; each has its traps.

## Key ideas

- CSV loses types.
- `ConvertTo-Json` has a depth.
- PowerShell 7 writes UTF-8 without BOM.
- A REST array may arrive as one object.

## Minimal example

```powershell
Import-Csv orders.csv | ConvertTo-Json -Depth 5
```

## When you need it

- ✅ Reports, configuration, API calls.
- ❌ Gigabyte files through `Get-Content` without streaming.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | CSV, JSON, regex, encodings, REST |
| [2. Advanced](advanced.en.md) | streaming reads, XML |
| [3. Expert](expert.en.md) | large files, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn powershell 06-files-text-and-data level 5` |
| 6. Tests | not generated yet — `/learn powershell 06-files-text-and-data level 6` |

## Related materials

- Before: [05](../05-errors-and-debugging/overview.en.md)
- Next: [07 · Modules and testing](../07-modules-and-testing/overview.en.md)
