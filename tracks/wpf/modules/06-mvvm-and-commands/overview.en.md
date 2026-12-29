---
title: "MVVM and commands"
lang: en
track: wpf
kind: module
doc: overview
slug: 06-mvvm-and-commands
part: 1
levels: [1, 2, 3, 4]
tags: [wpf, mvvm, icommand, view-model, command]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# MVVM and commands

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

MVVM separates screen logic from markup: state and actions live in a view model, and markup connects to them with bindings and commands.

## Key ideas

- A view model knows nothing about elements.
- A command = action + availability.
- A change of availability is announced by an event.
- Routed commands are executed by a `CommandBinding`.
- An asynchronous command protects itself from re-entry.
- Screen logic is checked without a window.

## Minimal example

```xml
<Button Content="Add order" Command="{Binding AddCommand}" />
```

## When to use and when not

- ✅ Applications with state, rules and tests.
- ❌ Tiny utilities.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | model, view, view model, ICommand and CanExecute |
| [2. Advanced](advanced.en.md) | routed commands, hotkeys, parameters, CanExecute notification |
| [3. Expert](expert.en.md) | MVVM boundaries, asynchronous commands, pitfalls, questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn wpf 06-mvvm-and-commands level 5` |
| 6. Tests | not generated yet — `/learn wpf 06-mvvm-and-commands level 6` |

## Related materials

- Prerequisites: [05 · Data binding](../05-data-binding/overview.en.md)
- Next: [07 · Dependency properties](../07-dependency-properties/overview.en.md)
- The same idea in other tracks: [architectural patterns](../../../software-design/modules/10-architectural-patterns/overview.en.md)
