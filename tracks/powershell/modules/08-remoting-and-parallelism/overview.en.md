---
title: "Remoting and parallelism"
lang: en
track: powershell
kind: module
doc: overview
slug: 08-remoting-and-parallelism
part: 3
levels: [1, 2, 3, 4]
tags: [powershell, remoting, parallel, jobs, ssh]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Remoting and parallelism

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

`ForEach-Object -Parallel` and jobs cut waiting; `Invoke-Command` runs code on other machines.

## Key ideas

- Parallelism pays off when waiting.
- Outer variables pass through `$using:`.
- Shared state needs thread-safe collections.
- A remote result is a copy of an object.

## Minimal example

```powershell
$servers | ForEach-Object -Parallel { Test-Connection $_ -Count 1 } -ThrottleLimit 10
```

## When you need it

- ✅ Polling many servers, downloads.
- ❌ Tiny fast operations: overhead costs more.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | Parallel, threads, $using:, jobs, splatting |
| [2. Advanced](advanced.en.md) | sessions and SSH |
| [3. Expert](expert.en.md) | serialisation, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn powershell 08-remoting-and-parallelism level 5` |
| 6. Tests | not generated yet — `/learn powershell 08-remoting-and-parallelism level 6` |

## Related materials

- Before: [04](../04-scripts-and-functions/overview.en.md)
- Next: [09 · Security](../09-security/overview.en.md)
- [Linux](../../../linux/overview.en.md)
