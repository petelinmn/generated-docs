---
title: "Controls and events"
lang: en
track: winforms
kind: module
doc: overview
slug: 02-controls-and-events
part: 1
levels: [1, 2, 3, 4]
tags: [winforms, controls, events, event-handler, designer]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Controls and events

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A form is assembled from controls, and user actions are handled by event handlers. Visual Studio does this with a designer that writes ordinary C#.

## Key ideas

- `+=` subscribes a handler.
- `sender` and `e`.
- Change events arrive for code changes too.
- `Designer.cs` belongs to the designer.
- Custom events hide how a block is built.
- Removed controls are disposed by hand.

## Minimal example

```csharp
var save = new Button { Text = "Save" };
save.Click += (_, _) => MessageBox.Show("Saved");
```

## When to use and when not

- ✅ The designer for ordinary forms, code for dynamic ones.
- ❌ Hundreds of controls instead of a table.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | basic controls, events, the designer and `Designer.cs` |
| [2. Advanced](advanced.en.md) | shared handlers, custom events, keyboard, disposal |
| [3. Expert](expert.en.md) | event internals, order, pitfalls, questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn winforms 02-controls-and-events level 5` |
| 6. Tests | not generated yet — `/learn winforms 02-controls-and-events level 6` |

## Related materials

- Prerequisites: [01 · First app](../01-first-app/overview.en.md)
- Next: [03 · Layout](../03-layout/overview.en.md)
