---
title: "GDI+ drawing"
lang: en
track: winforms
kind: module
doc: overview
slug: 12-drawing
part: 2
levels: [1, 2, 3, 4]
tags: [winforms, gdi-plus, painting, double-buffering, graphics]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# GDI+ drawing

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Whatever is missing among ready controls is drawn with GDI+: a `Graphics` object in `OnPaint`. A window is repainted when the system asks, so the picture is rebuilt from data every time and changes are announced with `Invalidate`.

## Key ideas

- Drawing happens only in `OnPaint` (or the `Paint` event).
- `Invalidate` asks for a repaint, `Update` paints at once.
- Dispose `Pen`, `Brush`, `Bitmap`.
- Double buffering removes flicker.

## Minimal example

```csharp
panel.Paint += (_, e) =>
{
    using var brush = new SolidBrush(Color.SteelBlue);
    e.Graphics.FillRectangle(brush, 10, 10, 50, 100);
};
```

## When to use and when not

- ✅ Charts, gauges, special visuals.
- ❌ What ready controls and their properties already do.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | `OnPaint`, `Graphics`, `Invalidate`, pens and brushes |
| [2. Advanced](advanced.en.md) | transforms, text, double buffering, GDI objects |
| [3. Expert](expert.en.md) | paint messages, pitfalls, questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn winforms 12-drawing level 5` |
| 6. Tests | not generated yet — `/learn winforms 12-drawing level 6` |

## Related materials

- Prerequisites: [11 · Custom controls](../11-custom-controls/overview.en.md)
- Next: [13 · DPI and theming](../13-dpi-and-theming/overview.en.md)
