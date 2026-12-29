---
title: "Layout"
lang: en
track: winforms
kind: module
doc: overview
slug: 03-layout
part: 1
levels: [1, 2, 3, 4]
tags: [winforms, layout, anchor, dock, high-dpi]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Layout

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

To keep a form in shape, controls are anchored, docked to edges or handed to panels that compute positions.

## Key ideas

- `Anchor` — distances to edges.
- `Dock` — an edge or the remainder.
- The docking order is reversed.
- Table and flow panels.
- DPI scaling.
- `SuspendLayout` for bulk filling.

## Minimal example

```csharp
Controls.Add(new ListBox { Dock = DockStyle.Fill });
Controls.Add(new Panel { Dock = DockStyle.Top, Height = 30 });
```

## When to use and when not

- ✅ Any resizable form.
- ❌ Recomputing coordinates by hand in `Resize`.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | `Anchor`, `Dock`, panels, screen scaling |
| [2. Advanced](advanced.en.md) | docking order, `SplitContainer`, `AutoScaleMode`, layout speed |
| [3. Expert](expert.en.md) | the layout engine, reference, pitfalls, questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn winforms 03-layout level 5` |
| 6. Tests | not generated yet — `/learn winforms 03-layout level 6` |

## Related materials

- Prerequisites: [02 · Controls and events](../02-controls-and-events/overview.en.md)
- [WPF: layout](../../../wpf/modules/03-layout/overview.en.md)
