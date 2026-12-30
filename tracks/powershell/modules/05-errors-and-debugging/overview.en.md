---
title: "Errors and debugging"
lang: en
track: powershell
kind: module
doc: overview
slug: 05-errors-and-debugging
part: 2
levels: [1, 2, 3, 4]
tags: [powershell, error-handling, try-catch, exit-code, debugging]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Errors and debugging

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Many cmdlet errors do not stop execution and do not reach `catch` unless `-ErrorAction Stop` is given.

## Key ideas

- Two kinds of errors.
- `-ErrorAction Stop` makes an error catchable.
- External programs report by exit code.
- An error record is an object.

## Minimal example

```powershell
try { Get-Item ./x -ErrorAction Stop }
catch { $_.Exception.Message }
```

## When you need it

- ✅ Any unattended script.
- ❌ `SilentlyContinue` to "quieten" things.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | terminating and non-terminating, try/catch, exit codes, ErrorVariable |
| [2. Advanced](advanced.en.md) | ErrorActionPreference, debugging |
| [3. Expert](expert.en.md) | ErrorRecord, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn powershell 05-errors-and-debugging level 5` |
| 6. Tests | not generated yet — `/learn powershell 05-errors-and-debugging level 6` |

## Related materials

- Before: [04](../04-scripts-and-functions/overview.en.md)
- Next: [06 · Files and data](../06-files-text-and-data/overview.en.md)
