---
title: "Graphics and animation"
lang: en
track: wpf
kind: module
doc: overview
slug: 16-graphics-and-animation
part: 3
levels: [1, 2, 3, 4]
tags: [wpf, graphics, geometry, animation, storyboard]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Graphics and animation

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

WPF draws vector graphics with shapes or `OnRender` instructions, and animations change dependency properties over time.

## Key ideas

- Shapes are elements.
- Geometry defines an outline.
- An animation overrides a value.
- Transforms are cheaper than layout.
- `OnRender` for mass graphics.
- Freezing makes it cheaper.

## Minimal example

```csharp
Box.BeginAnimation(WidthProperty, new DoubleAnimation(200, TimeSpan.FromMilliseconds(200)));
```

## When to use and when not

- ✅ Icons, charts, transitions.
- ❌ Complex charts from scratch — take a library.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | shapes, geometry, animations |
| [2. Advanced](advanced.en.md) | OnRender, bitmaps, easing, transforms |
| [3. Expert](expert.en.md) | rendering pipeline, reference, pitfalls, questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn wpf 16-graphics-and-animation level 5` |
| 6. Tests | not generated yet — `/learn wpf 16-graphics-and-animation level 6` |

## Related materials

- Prerequisites: [03 · Layout](../03-layout/overview.en.md)
- Next: [17 · Performance](../17-performance/overview.en.md)
