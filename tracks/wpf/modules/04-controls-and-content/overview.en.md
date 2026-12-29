---
title: "Controls and content"
lang: en
track: wpf
kind: module
doc: overview
slug: 04-controls-and-content
part: 1
levels: [1, 2, 3, 4]
tags: [wpf, controls, content-model]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Controls and content

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Controls — buttons, fields, lists — are built on two models: one object in `Content` or a collection in `Items`. So almost anything can be put inside almost any control.

## Key ideas

- `ContentControl` holds one object, `ItemsControl` a set.
- An object without a template is shown through `ToString()`.
- A `TextBlock` consists of inlines.
- The choice is read through `SelectedItem`, `SelectedValue`, `IsChecked`.
- `SelectionChanged` bubbles up from nested lists.
- `MaxLength` applies to user input only.

## Minimal example

```xml
<Button>
    <StackPanel Orientation="Horizontal">
        <Ellipse Width="10" Height="10" Fill="Green" />
        <TextBlock Text="Ship" />
    </StackPanel>
</Button>
```

## When to use and when not

- ✅ Standard controls for forms and grids, a custom look through templates.
- ❌ Writing your own control just for a different look.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | content model, the main input and selection controls, reading values |
| [2. Advanced](advanced.en.md) | selection in lists, bubbling selection events, DataGrid, input limits |
| [3. Expert](expert.en.md) | class hierarchy, control reference, pitfalls, questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn wpf 04-controls-and-content level 5` |
| 6. Tests | not generated yet — `/learn wpf 04-controls-and-content level 6` |

## Related materials

- Prerequisites: [03 · Layout](../03-layout/overview.en.md)
- Next: [05 · Data binding](../05-data-binding/overview.en.md)
