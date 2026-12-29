---
title: "Custom controls"
lang: en
track: winforms
kind: module
doc: overview
slug: 11-custom-controls
part: 2
levels: [1, 2, 3, 4]
tags: [winforms, usercontrol, custom-control, designer, component]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Custom controls

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A repeated piece of UI becomes your own control: composite (`UserControl`), a subclass of an existing control, or one painted entirely by you. It exposes properties and events.

## Key ideas

- A `UserControl` is a small form inside a form.
- A subclass changes the behavior of one control.
- `OnXxx` methods raise events.
- Attributes describe properties to the designer.

## Minimal example

```csharp
public class DigitsBox : TextBox
{
    protected override void OnKeyPress(KeyPressEventArgs e)
    {
        e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        base.OnKeyPress(e);
    }
}
```

## When to use and when not

- ✅ A block repeats or has its own logic.
- ❌ Grouping fields once — a `Panel` is enough.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | `UserControl`, properties and events, the designer |
| [2. Advanced](advanced.en.md) | inheriting controls, `On` methods, `WFO1000` |
| [3. Expert](expert.en.md) | three kinds of controls, pitfalls, questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn winforms 11-custom-controls level 5` |
| 6. Tests | not generated yet — `/learn winforms 11-custom-controls level 6` |

## Related materials

- Prerequisites: [02 · Controls and events](../02-controls-and-events/overview.en.md), [03 · Layout](../03-layout/overview.en.md)
- Next: [12 · GDI+ drawing](../12-drawing/overview.en.md)
