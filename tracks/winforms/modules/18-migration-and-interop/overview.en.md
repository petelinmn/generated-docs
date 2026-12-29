---
title: "Migration and interop"
lang: en
track: winforms
kind: module
doc: overview
slug: 18-migration-and-interop
part: 3
levels: [1, 2, 3, 4]
tags: [winforms, migration, pinvoke, wndproc, elementhost]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Migration and interop

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

WinForms sits on top of Win32, so you can call Windows functions and handle window messages. Old applications move from .NET Framework to modern .NET, and new parts of the UI can be written in WPF and hosted in a form.

## Key ideas

- P/Invoke calls functions of system DLLs.
- `WndProc` sees every window message.
- `ElementHost` holds WPF inside WinForms.
- Migration starts with the project format and dependencies.
- `BinaryFormatter` is gone.

## Minimal example

```csharp
protected override void WndProc(ref Message m)
{
    base.WndProc(ref m);
}
```

## When to use and when not

- ✅ Windows features WinForms lacks.
- ❌ P/Invoke where a managed property exists.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | Win32 through P/Invoke and `WndProc` |
| [2. Advanced](advanced.en.md) | WPF inside WinForms, moving from .NET Framework, the clipboard |
| [3. Expert](expert.en.md) | reference, pitfalls, questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn winforms 18-migration-and-interop level 5` |
| 6. Tests | not generated yet — `/learn winforms 18-migration-and-interop level 6` |

## Related materials

- Prerequisites: [01 · First app](../01-first-app/overview.en.md), [17 · Settings and deployment](../17-settings-and-deployment/overview.en.md)
- [WPF](../../../wpf/overview.en.md)
