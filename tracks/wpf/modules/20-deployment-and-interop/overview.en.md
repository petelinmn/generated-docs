---
title: "Deployment and interop"
lang: en
track: wpf
kind: module
doc: overview
slug: 20-deployment-and-interop
part: 3
levels: [1, 2, 3, 4]
tags: [wpf, deployment, publish, interop, win32, winforms]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Deployment and interop

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

An application is published either depending on an installed .NET or self-contained, optionally as one file. `HWND` and `WindowsFormsHost` connect it to the rest of Windows.

## Key ideas

- Framework-dependent or self-contained.
- Single file and native libraries.
- Trimming is unsupported.
- `WindowInteropHelper` and hooks.
- `WindowsFormsHost` and airspace.
- MSIX, ClickOnce, installers.

## Minimal example

```powershell
dotnet publish -c Release -r win-x64 --self-contained
```

## When to use and when not

- ✅ Interop when WPF lacks the feature.
- ❌ A 140 MB single file where .NET is already installed.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | publishing, runtime dependency, single file |
| [2. Advanced](advanced.en.md) | Win32 and Windows Forms inside WPF |
| [3. Expert](expert.en.md) | installation and updates, migration, pitfalls, questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn wpf 20-deployment-and-interop level 5` |
| 6. Tests | not generated yet — `/learn wpf 20-deployment-and-interop level 6` |

## Related materials

- Prerequisites: [01 · First app](../01-first-app/overview.en.md)
- Next: [track overview](../../overview.en.md)
