---
title: "Application architecture"
lang: en
track: winforms
kind: module
doc: overview
slug: 14-application-architecture
part: 3
levels: [1, 2, 3, 4]
tags: [winforms, mvp, mvvm, dependency-injection, generic-host]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Application architecture

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

When all logic sits in form handlers it cannot be tested without a window and is hard to change. Separate the form (what to show) from a class with the rules: a presenter (MVP) or a view model (MVVM). A DI container wires dependencies.

## Key ideas

- The form only shows and reports actions.
- MVP: a presenter drives the form through an interface.
- MVVM: the form is bound to a view model.
- The `Generic Host` gives DI, configuration and logging.

## Minimal example

```csharp
public interface IOrderView
{
    string Customer { get; }
    event EventHandler? SaveRequested;
}
```

## When to use and when not

- ✅ An application that will grow and be tested.
- ❌ A one-form utility.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | why separate, MVP |
| [2. Advanced](advanced.en.md) | MVVM with commands, DI and the Generic Host |
| [3. Expert](expert.en.md) | choosing an approach, pitfalls, questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn winforms 14-application-architecture level 5` |
| 6. Tests | not generated yet — `/learn winforms 14-application-architecture level 6` |

## Related materials

- Prerequisites: [06 · Data binding](../06-data-binding/overview.en.md), [09 · Menus and toolbars](../09-menus-and-toolbars/overview.en.md)
- Next: [15 · Testing](../15-testing/overview.en.md)
- [Software design](../../../software-design/overview.en.md)
