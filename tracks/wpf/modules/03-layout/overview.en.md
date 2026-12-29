---
title: "Layout"
lang: en
track: wpf
kind: module
doc: overview
slug: 03-layout
part: 1
levels: [1, 2, 3, 4]
tags: [wpf, layout, panels, grid, measure-arrange]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Layout

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

WPF elements are positioned by panels. Layout runs in two passes: Measure collects desired sizes, Arrange assigns rectangles. That is why a window resizes and scales correctly without manual coordinate math.

## Key ideas

- Sizes are measured in units of 1/96 inch.
- `Width` is a request, `ActualWidth` the result.
- `Grid` splits room into fixed, `Auto` and `*`.
- `DockPanel` takes edges in declaration order.
- `StackPanel` gives infinite room along its direction: scrolling and virtualization do not work in it.
- `Collapsed` releases room, `Hidden` does not.

## Minimal example

```xml
<Grid ColumnDefinitions="Auto,*">
    <TextBlock Text="Customer" Margin="8" />
    <TextBox Grid.Column="1" Margin="8" />
</Grid>
```

## When to use and when not

- ✅ Panels for any window that changes size.
- ❌ Absolute coordinates (`Canvas`) only for drawing and diagrams.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | two passes, alignment, Grid, DockPanel, StackPanel, choosing a panel |
| [2. Advanced](advanced.en.md) | Visibility, transforms, shared sizes, scrolling, virtualization |
| [3. Expert](expert.en.md) | custom panel, property reference, pitfalls, code review, questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn wpf 03-layout level 5` |
| 6. Tests | not generated yet — `/learn wpf 03-layout level 6` |

## Related materials

- Prerequisites: [02 · XAML](../02-xaml/overview.en.md)
- Next: [04 · Controls and content](../04-controls-and-content/overview.en.md)
- The same idea in other tracks: [UI in Unity](../../../unity/modules/06-ui/overview.en.md)

