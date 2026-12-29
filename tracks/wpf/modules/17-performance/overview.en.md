---
title: "Performance"
lang: en
track: wpf
kind: module
doc: overview
slug: 17-performance
part: 3
levels: [1, 2, 3, 4]
tags: [wpf, performance, memory-leak, virtualization, freezable]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Performance

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

WPF performance means a free UI thread, a moderate number of elements and no forgotten references.

## Key ideas

- A leak is a forgotten reference.
- Unsubscribe or use weak events.
- Binding sources notify.
- Virtualization.
- Freezing.
- Measure first.

## Minimal example

```csharp
var brush = new SolidColorBrush(Colors.Red);
brush.Freeze();
```

## When to use and when not

- ✅ Free habits — always.
- ❌ Complex optimizations without measuring.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | responsiveness, memory leaks |
| [2. Advanced](advanced.en.md) | freezing, layout, lists, measuring |
| [3. Expert](expert.en.md) | render tiers, tools, pitfalls, questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn wpf 17-performance level 5` |
| 6. Tests | not generated yet — `/learn wpf 17-performance level 6` |

## Related materials

- Prerequisites: [13 · Threading and async](../13-threading-and-async/overview.en.md)
- Next: [18 · Testing](../18-testing/overview.en.md)
