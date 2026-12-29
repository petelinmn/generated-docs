---
title: "DPI and theming"
lang: en
track: winforms
kind: module
doc: overview
slug: 13-dpi-and-theming
part: 2
levels: [1, 2, 3, 4]
tags: [winforms, high-dpi, autoscale, dark-mode, theming]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# DPI and theming

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Screens differ in pixel density and users in their chosen theme. WinForms can scale a form by DPI and, since .NET 9, turn on dark mode. For this to work sizes and colors must not be hard-coded.

## Key ideas

- Sizes are written for 96 DPI, `AutoScaleMode.Dpi` recalculates them.
- The application DPI mode is set before windows are created.
- `LogicalToDeviceUnits` converts logical pixels to physical ones.
- `Application.SetColorMode` turns on dark mode.
- Take colors from `SystemColors`.

## Minimal example

```csharp
ApplicationConfiguration.Initialize();
Application.SetColorMode(SystemColorMode.System);
Application.Run(new MainForm());
```

## When to use and when not

- ✅ Any application seen on someone else's monitor.
- ❌ Dark mode without checking your own colors and images.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | screen scaling, `AutoScaleMode`, dark mode |
| [2. Advanced](advanced.en.md) | DPI modes, `DpiChanged`, custom colors and drawing |
| [3. Expert](expert.en.md) | reference, pitfalls, questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn winforms 13-dpi-and-theming level 5` |
| 6. Tests | not generated yet — `/learn winforms 13-dpi-and-theming level 6` |

## Related materials

- Prerequisites: [03 · Layout](../03-layout/overview.en.md), [12 · GDI+ drawing](../12-drawing/overview.en.md)
- Next: [14 · Application architecture](../14-application-architecture/overview.en.md)
