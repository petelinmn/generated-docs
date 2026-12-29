---
title: "Performance and resources"
lang: en
track: winforms
kind: module
doc: overview
slug: 16-performance-and-resources
part: 3
levels: [1, 2, 3, 4]
tags: [winforms, performance, memory-leak, idisposable, gdi-objects]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Performance and resources

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A desktop application runs for hours, so small leaks add up. The main sources are subscriptions to long-lived objects and undisposed controls. Slowness usually comes from extra layout passes, repaints and work on the UI thread.

## Key ideas

- A long-lived object's event keeps the subscriber alive.
- A removed control must be disposed.
- `SuspendLayout` and `BeginUpdate` for bulk changes.
- A process has a limited number of USER and GDI objects.
- Measure first, optimize second.

## Minimal example

```csharp
Prices.Changed += OnPricesChanged;
FormClosed += (_, _) => Prices.Changed -= OnPricesChanged;
```

## When to use and when not

- ✅ Applications open all day.
- ❌ Micro-optimizations without measurements.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | leaks through events, disposing controls |
| [2. Advanced](advanced.en.md) | layout, bulk updates, USER and GDI objects |
| [3. Expert](expert.en.md) | diagnostics, pitfalls, questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn winforms 16-performance-and-resources level 5` |
| 6. Tests | not generated yet — `/learn winforms 16-performance-and-resources level 6` |

## Related materials

- Prerequisites: [10 · Threading and async](../10-threading-and-async/overview.en.md), [12 · GDI+ drawing](../12-drawing/overview.en.md)
- Next: [17 · Settings and deployment](../17-settings-and-deployment/overview.en.md)
