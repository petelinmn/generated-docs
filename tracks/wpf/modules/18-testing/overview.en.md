---
title: "Testing"
lang: en
track: wpf
kind: module
doc: overview
slug: 18-testing
part: 3
levels: [1, 2, 3, 4]
tags: [wpf, unit-testing, xunit, sta, ui-automation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Testing

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Most of a WPF application is tested through view models with ordinary tests, elements on an STA thread, and end-to-end scenarios through UI Automation.

## Key ideas

- MVVM makes logic testable.
- Elements need STA.
- The dispatcher queue must be drained.
- Binding errors belong in a test.
- `FindName` instead of internal fields.
- Few UI tests.

## Minimal example

```csharp
var model = new OrderViewModel { Quantity = 3 };
Assert.Equal(300m, model.Total);
```

## When to use and when not

- ✅ Logic and bindings.
- ❌ Pixel checks of the whole interface.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | view model tests, element tests in STA |
| [2. Advanced](advanced.en.md) | binding errors, dispatcher queue, UI Automation |
| [3. Expert](expert.en.md) | test pyramid, reference, pitfalls, questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn wpf 18-testing level 5` |
| 6. Tests | not generated yet — `/learn wpf 18-testing level 6` |

## Related materials

- Prerequisites: [06 · MVVM and commands](../06-mvvm-and-commands/overview.en.md)
- Next: [19 · Application architecture](../19-application-architecture/overview.en.md)
