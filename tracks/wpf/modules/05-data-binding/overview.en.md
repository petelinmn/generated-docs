---
title: "Data binding"
lang: en
track: wpf
kind: module
doc: overview
slug: 05-data-binding
part: 1
levels: [1, 2, 3, 4]
tags: [wpf, data-binding, inotifypropertychanged, value-converter]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Data binding

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Data binding connects object properties with element properties and keeps them in step. The interface is described by markup while the state lives in ordinary C# objects.

## Key ideas

- `DataContext` is inherited down the tree.
- `INotifyPropertyChanged` and `ObservableCollection<T>` deliver changes.
- `Mode` sets direction, `UpdateSourceTrigger` the moment of writing.
- A path error throws nothing.
- Converters and `StringFormat` prepare a value for display.
- Assigning to a property may remove the binding.

## Minimal example

```xml
<TextBox Text="{Binding Customer, UpdateSourceTrigger=PropertyChanged}" />
<TextBlock Text="{Binding Summary}" />
```

## When to use and when not

- ✅ Everything that reflects data state.
- ❌ Behaviour of the UI itself: focus, scrolling, animation.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | Binding, DataContext, modes, INotifyPropertyChanged, ObservableCollection |
| [2. Advanced](advanced.en.md) | converters, FallbackValue, binding errors, culture, sources, MultiBinding |
| [3. Expert](expert.en.md) | internals, property reference, pitfalls, questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn wpf 05-data-binding level 5` |
| 6. Tests | not generated yet — `/learn wpf 05-data-binding level 6` |

## Related materials

- Prerequisites: [04 · Controls and content](../04-controls-and-content/overview.en.md)
- Next: [06 · MVVM and commands](../06-mvvm-and-commands/overview.en.md)
