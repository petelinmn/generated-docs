---
title: "PowerShell basics"
lang: en
track: powershell
kind: module
doc: overview
slug: 01-powershell-basics
part: 1
levels: [1, 2, 3, 4]
tags: [powershell, cmdlet, help, provider, execution-policy]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# PowerShell basics

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

PowerShell is a shell whose commands are named "Verb-Noun" and return objects.

## Key ideas

- A command name tells the action.
- Help and `Get-Command` are the main tools.
- `ls` and `cat` are only aliases.
- Environment and variables appear as drives.

## Minimal example

```powershell
Get-ChildItem -Recurse -Filter *.log
```

## When you need it

- ✅ Administration and automation, especially Windows, Azure and .NET.
- ❌ A large application: C# is better.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | cmdlets, help, aliases, providers, 5.1 differences |
| [2. Advanced](advanced.en.md) | profiles, modules, execution policy |
| [3. Expert](expert.en.md) | command parsing, encodings, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn powershell 01-powershell-basics level 5` |
| 6. Tests | not generated yet — `/learn powershell 01-powershell-basics level 6` |

## Related materials

- Next: [02 · Pipeline and objects](../02-pipeline-and-objects/overview.en.md)
- [Linux](../../../linux/overview.en.md)
